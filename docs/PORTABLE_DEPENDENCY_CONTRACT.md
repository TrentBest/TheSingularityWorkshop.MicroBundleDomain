# Portable dependency contract

## Purpose

The Domain contract has an additive representation for portable MicroBundle identity and dependency declarations. It does not replace the existing numeric runtime API.

A portable reference is:

```text
(canonical ontology string, exact version, optional SHA-256)
```

For example:

```csharp
var renderer = new PortableMicroBundleReference(
    "TheSingularityWorkshop.Renderer",
    "1.2.0",
    "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef");
```

The ontology string identifies the capability across repositories and machines. Version selects the immutable revision. SHA-256, when present, pins exact bytes. A digest verifies bytes; it does not authenticate a publisher.

## Portable dependencies

An `IPortableMicroBundle` adds two declarations to an existing `IMicroBundle`:

- `PortableIdentity`: the portable identity/revision represented by this materialized object.
- `PortableDependencies`: the authoritative portable dependency declarations for the portable composition path. Each entry identifies an exact revision and carries optional request configuration.

Configuration is carried beside the reference, not inside it. It does not affect artifact identity.

### Configuration memory ownership

The Domain exposes configuration as `ReadOnlyMemory<byte>`. This is a read-only API view, not an immutable snapshot: the original caller may still own and mutate the backing array or memory. The Domain value types do not clone, freeze, serialize, or take ownership of those bytes.

Callers must keep supplied configuration stable for as long as downstream consumers rely on it. A host that needs a stable validation, hashing, caching, or materialization boundary must copy the bytes into host-owned storage before relying on them. The same rule applies to `MicroBundleDependencyRequest.Configuration` and to the bytes returned by `IMicroBundleResolvedConfiguration.ExportResolvedConfiguration()`. An implementation of the resolved-configuration contract must keep its exported bytes stable while consumers rely on them; a host requiring an immutable snapshot must make its own copy.

This distinction is intentional: MicroBundleDomain defines the shape and read-only access contract, while lifetime and snapshot ownership belong to the component that establishes the relevant trust boundary.

## Required projection and parity

The portable dependency collection and the existing numeric dependency collections serve different stages; they are not interchangeable identifiers.

1. The host resolves the complete portable root and transitive dependency closure by ontology + exact version, requiring and verifying a digest whenever the publication/runtime policy requires byte pinning.
2. The platform assigns or resolves a platform-local slot for each ontology; this slot is not a Domain ID or Repository storage handle.
3. The materializer constructs the Domain descriptor and executable object with its Domain numeric identity. An explicit platform-to-Domain binding reconciles the slot, portable reference, Domain ID, materialized object, exact version, and verified digest.
4. Before any `Load` callback, FSM_COS verifies that `MicroBundleDescriptor.Dependencies` and `IMicroBundle.Dependencies` each represent exactly the same mapped dependency set as `PortableDependencies`. The runtime requests must preserve the portable version pins and corresponding configuration bytes. No missing, extra, duplicate, conflicting, or unpinned mapped dependency is accepted on the portable path.

The Domain exposes these declarations but does not execute the mapping or enforce cross-collection parity. That is a host/FSM_COS materialization invariant and must be tested there. A host must fail closed on any disagreement; it must not silently choose one collection or infer parity from matching list order.

## Numeric compatibility remains

The existing `IMicroBundle.Id`, `MicroBundleDescriptor.Id`, `MicroBundleDependency`, and `MicroBundleDependencyRequest` contracts remain unchanged. Existing implementations and numeric manifests continue to work through the legacy numeric composition path.

For the portable path, the host/FSM_COS materializer must explicitly bind the portable reference to a platform-local runtime identity and materialize an object whose numeric identity is reconciled with that binding. The Domain contract does not allocate slots, persist mappings, retrieve bytes, verify a repository response, or compose a dependency graph.

Never use a repository storage handle as a runtime ID. Never hash an ontology string into an invented global ID. Never serialize a platform-local slot into an Experience manifest.

## Validation boundaries

The value object rejects empty/non-canonical ontology strings, unsafe path/query characters, non-normalized Unicode, missing/unsafe versions, and malformed SHA-256 values. SHA-256 is normalized to lowercase.

A missing digest remains representable because some upstream contracts may resolve an immutable version before a digest is available. A publication or runtime policy that requires byte pinning must additionally require `IsContentPinned` and verify the bytes before materialization/activation.

## Ownership

- Creator: chooses the canonical ontology and publishes immutable versions.
- Repository: maps portable revisions to private storage and returns verified bytes.
- Platform cache/FSM_COS: maps ontology to local runtime identities and composes portable dependencies.
- Domain: defines portable identity/dependency value shapes and preserves the existing numeric runtime contract.
- Experience author: approves creator updates and publishes a new manifest version; existing manifests remain pinned.

## Current downstream consumer path

The source-integration vertical slice now demonstrates how these Domain declarations are consumed without moving Repository or composition ownership into this package:

1. `RestPortableMicroBundleCatalog.PreloadClosureAsync` resolves the portable root and transitive dependency declarations, retrieves and verifies immutable artifact bytes, materializes Domain objects, reserves the complete platform-slot set, and returns the explicit `PlatformMicroBundleDomainBindingSet`.
2. `PortableRuntimeManifest` carries portable roots into `IPortableFsmCos.ExecutePortable` together with that binding set. FSM_COS maps each root ontology to its materialized Domain ID internally, then validates the full portable dependency projection before loading.
3. The existing public `IFsmCos` numeric compatibility surface remains unchanged. The portable entry point is compiled only in repository-source integration mode; it is not part of the currently published MicroBundleDomain 1.0.1 package.

Evidence:
- [FSM_COS portable runtime manifest guide](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/docs/PORTABLE_RUNTIME_MANIFEST.md)
- [FSM_COS portable interface](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/src/FSM_COS/IPortableFsmCos.cs)
- [Repository portable catalog](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/blob/development/src/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS/RestPortableMicroBundleCatalog.cs)
- [Repository end-to-end integration test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/blob/development/tests/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests/RestPortableMicroBundleCatalogTests.cs)
- [Exact-head Repository source integration and tests #848](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49212616582) passed on `65a39717335c8237a980dd6102c1f5a902fc2638`.
- FSM_COS source integration restored the development source graph, built, and passed all 181 tests in [run #1850](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49213583986). Its separate published-package verifier failed because `CONSUMING_MICROBUNDLES.md` links to `PORTABLE_RUNTIME_MANIFEST.md`, which the package does not include; its Markdown-branding gate also failed on `PORTABLE_RUNTIME_MANIFEST.md` and `FsmCos.PortableUML.md`. These are FSM_COS-owned packaging/documentation defects, not failures of the Domain portable contract. End-to-end host activation/playability is not established by the passing source-integration tests.

This is still a contract primitive, not end-to-end proof of host activation, lifecycle execution, or playability.
