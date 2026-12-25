# Ontology Layer Trace: Horse, Gallop, and Experience Arbitration

**Status:** source-backed discovery example. This document proposes no public API and does not claim that inherited layer composition is implemented.

## Why this trace exists

A creator should be able to describe what makes a horse distinct without copying every applicable default into every horse definition. An experience should then be able to constrain one capability—such as removing gallop—without erasing unrelated movement capabilities. The resulting composition should explain both what is effective and why.

The example is deliberately semantic. It does not introduce a horse package, behavior implementation, game taxonomy, or scheduler.

## What exists in source today

| Concern | Existing contract | What it actually guarantees |
|---|---|---|
| Portable address | `PortableMicroBundleReference` | Canonical ontology string, exact artifact version, optional SHA-256 |
| Materialized identity | `MicroBundleDescriptor.Id` / `IMicroBundle.Id` | Numeric runtime identity; explicitly not portable ontology identity |
| Required composition | `PortableMicroBundleDependency`, `IPortableMicroBundle` | Exact portable dependency declarations and opaque request configuration |
| Provider declaration | `MicroBundleDescriptor.Providers`, provider references | Named/versioned provider lookup seams; not inherited behavior or semantic compatibility |
| Composition participation | `IMicroBundle.Arbitrate`, `IMicroBundleArbitrationContext` | Host-driven arbitration over participating bundles |
| Configuration description | `MicroBundleDefinition`, `MicroBundleField` | Inspectable editor fields; not layer semantics |
| Resolved configuration | `IMicroBundleResolvedConfiguration` | Bundle-owned deterministic configuration export after arbitration |

The composition host owns dependency closure, loading, arbitration rounds, and the RuntimeAssembly. Existing contracts do not identify layer contributions, effective capabilities, experience removals/replacements, or contribution provenance. A dependency edge is not an inheritance edge. A provider declaration is not proof that a capability is effective.

## Trace A — ordinary horse

The following names are illustrative ontology identities and capability labels, not existing repository artifacts.

```text
Entity address: creatures/horse @ 1.0.0
Candidate semantic layers:
  living-system
  animal
  horse

Candidate contributions:
  living-system -> eat
  animal        -> perceive, locomote
  horse         -> stand, step, trot, run, gallop

Desired effective set:
  eat, perceive, locomote, stand, step, trot, run, gallop
```

A future model must say how those candidate contributions are declared and composed. It must not infer them from string prefixes, CLR inheritance, bundle dependency order, or the fact that bundles happen to be loaded together.

## Trace B — city-bound horse

The experience applies an explicit constraint:

```text
Experience: city-bound
  remove: gallop

Effective movement:
  stand, step, trot, run

Still effective:
  eat, perceive, locomote
```

This is not a mutation of the horse's source definition. The effective result needs to preserve the source contribution and the experience decision that excluded it. It also needs a validation rule for dependent capabilities: if another effective capability requires gallop, the composition must report a conflict or a defined cascade—not silently leave a broken graph.

Whether constraints are deny rules, replacements, scoped overrides, or another formalism remains an open design decision.

## Trace C — artificial life

An artificial entity may participate in selected living-system semantics without claiming biological implementation.

```text
Entity address: synthetic/companion @ 1.0.0
Selected semantic contributions:
  living-system -> needs-attention, recover
  synthetic     -> recharge, diagnostic
Not implied:
  biological anatomy, metabolism, reproduction
```

This argues against treating ontology as a simplistic parent-class chain. Reusable semantics may be selected independently of biological implementation. The eventual model must distinguish shared semantics from assumptions that are merely common in one biological domain.

## Trace D — representations stay separate

One entity may expose independently selectable representations:

```text
Domain entity: horse-17
  representation: skin / external
  representation: organs / anatomical
  representation: ghosted / diagnostic

Selecting organs or ghosted anatomy changes presentation.
It does not change the entity's portable identity or effective domain capabilities.
```

Representation selection belongs to presentation unless an explicit domain contract says otherwise.

## Required explanation/provenance

A host/editor should eventually be able to answer, for each effective or excluded capability:

- Which declared layer or capability contributed it?
- Which exact portable artifact revision supplied that declaration?
- Which experience decision included, removed, constrained, or replaced it?
- Which other effective capabilities depend on it?
- What would become invalid if it were removed?
- Is the result a source fact, a host arbitration decision, or a presentation choice?

The explanation must be reproducible from version-pinned inputs. Display names and load order are not provenance.

## Boundary handoff

1. **MicroBundleDomain**: define neutral identity, contribution, constraint, provenance, and validation vocabulary only after examples establish the minimum stable contract.
2. **FSM_COS**: resolve and arbitrate the declarations; preserve effective contributions and provenance in the assembly result.
3. **FSM_Execution**: consume declared execution demand only after effective composition is known. Scheduling, cadence, fidelity, and work shedding are not ontology.
4. **Editor and hosts**: present the explanation and let authors make explicit experience decisions without silently rewriting source definitions.
5. **Renderer/presentation**: choose representations independently from domain identity.

## Open decisions before API design

- Are layers composable semantic modules, ontology coordinates, or both through separate contracts?
- How are contribution identifiers scoped and versioned?
- What is the conflict model for duplicate, incompatible, replaceable, and mutually exclusive contributions?
- Are removal constraints local to one experience, inherited by nested experiences, or explicitly scoped?
- How are required dependencies and optional enhancements distinguished?
- What is the minimum provenance record that survives portable manifest publication?
- How can a non-biological entity reuse selected living semantics without inheriting biological assumptions?

## Decision

Do not add public layer or contribution types yet. First prove the trace against actual domain packages and FSM_COS manifests. The current contracts provide identity, dependency, provider, configuration, and arbitration seams—but not the semantic contribution graph required to make this example truthful.

Related coordination: [MicroBundleDomain #20](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/20), [FSM_COS #48](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/48), [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23).
