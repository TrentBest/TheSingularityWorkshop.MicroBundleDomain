**Open-PR and branch reconciliation checkpoint (2026-12-14 UTC):** the exact-head validation for the previous handoff `c7b8feb` completed: [Pack/Test #49221105276](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49221105276) passed with NuGet publish skipped; [CiAi Evidence #49221105280](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49221105280) passed. Sith policy [#49221105007](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49221105007) correctly failed closed with 12 branches (the two canonical branches plus ten noncanonical work branches).

PR inventory review:
- [PR #30](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/pull/30) proposes the portable dependency contract now present on `development`; it is duplicate/reconciliation work, not a missing implementation. No merge/close action taken.
- [PR #29](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/pull/29) contains an older rewrite of `docs/IDENTITY_MODEL.md`; reconcile against current identity ownership and local numeric projection language rather than replacing the current model wholesale.
- [PR #25](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/pull/25) contains the recursive CiAi submodule checkout and evidence markdown escaping fixes; both are already present in the current `.github/workflows/ciai-evidence.yml`, so the PR's functional changes are incorporated.
- [PR #16](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/pull/16) remains materially unique: it adds a deterministic Soccer fixture and a shared Arena/concert scheduling and audience-reaction fixture (18 files, +1,377/-2). Those files are not present on `development`. The contribution is intentionally scoped as examples/domain fixtures, not new generic MicroBundle contract APIs. Its head is old and has no matching push workflow runs; it needs rebasing/review and a fresh full-solution test before any integration decision. Preserve this work; it is not stale.
- [PR #10](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/pull/10) contains an older README quick-start and package guidance. Current README already has a 60-second walkthrough, current onboarding structure, and published 1.0.1 install guidance; compare individual prose improvements only.
- [PR #9](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/pull/9) proposes older CI workflow restructuring; current build, CiAi evidence, Pages, and publication-gate workflows have since evolved. Treat as superseded pending any uniquely useful workflow diff.

All six PRs remain open. No PR has been merged or closed. Branch inventory is exactly 12: `development`, `master`, and ten noncanonical branches (including the six PR head branches). No branches were deleted. Do not represent the Soccer/Arena fixture as current Domain implementation or as a live/playable experience until its unique PR work is integrated and tested. The current Capability Hangar candidate remains the validated Pages artifact from source `3fcfc81`; it does not yet include these example fixtures.

**Contract-reference accuracy follow-up (2026-12-14 UTC):** after the Pages source was validated, two additional documentation gaps were corrected on `development`. [`48aa282`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/commit/48aa2826da8aef07852f054f083811ea1e0809c6) replaces the stale statement that FSM_COS validation was still queued with the actual result: source integration and all 181 tests passed, while FSM_COS's package-manifest and Markdown-branding gates failed on FSM_COS-owned docs. [`7517f45`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/commit/7517f452a0fe43642a2a920fa91e02b8fe3487f2) completes `docs/CONTRACT_REFERENCE.md` with the optional `IMicroBundlePreparable` / `IMicroBundlePreparationContext` contract, deterministic pre-load ordering, and the distinction between base and consumer-scoped provider preparation. Exact-head package/evidence validation for these documentation commits is tracked in runs #49220865591/#49220865561 and #49221011359/#49221011267 respectively; results for the latest commit are pending at the time of this note. These docs-only changes do not alter the already validated Pages artifact at `3fcfc81`.

**Latest Capability Hangar source and build checkpoint (2026-12-14 UTC):** the current site source is `3fcfc8193ff4dbd4b88c6ba9630a906bb73e3f61`. Its Pages artifact was validated and packaged by [CiAi Pages run #49220471126](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49220471126); artifact `github-pages`, 8,793 bytes, SHA-256 `82e73049f8b1f1df793689b75b31e649efde1b877822e9c47b3752bce8d1a9ba` ([artifact download](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49220471126/artifacts/16719589536)). The experience now presents the optional `Prepare(context)` stage in the runtime lifecycle and explains the host-owned ordering: resolve/validate closure, prepare eligible bundles deterministically, then load; the host still owns arbitration and composition. The exact-head package/test job passed in [run #49220470408](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49220470408), NuGet publication was skipped, and exact-head CiAi evidence passed in [run #49220470432](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49220470432). Sith policy failed closed because the ten noncanonical branches remain. This is a validated artifact, **not a deployment or public-route verification**; branch gate, Pages configuration, and deploy were skipped on the push event.

**Current handoff checkpoint (2026-12-14 UTC; supersedes older pending-artifact notes below):** the latest packaged Capability Hangar candidate remains source `6114c84e91daaab2e8a844b4b39fbce95f6a91eb`, validated by [CiAi Pages run #49215418766](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49215418766), artifact SHA-256 `d0bd48aa4241265d082dbcc16119bd9e43e509681bc8965aa92e88509a3198c5`. It is a validated build artifact, not a deployed site or public-route verification. Since then, Domain documentation has advanced: [`docs/ARCHITECTURE.md`](../ARCHITECTURE.md) now reflects the actual optional Prepare stage, portable declarations, and requester-scoped provider preparation at development commit `38e87d4bfa4e023fc4f827b07be71083e4da181d`. Exact-head Pack/Test, CiAi evidence, and Sith policy runs for that docs update are queued at time of writing; no result is claimed yet. Domain portable contracts and provider-preparation seams remain additive development-source APIs; NuGet 1.0.1 is unchanged and no publication is authorized. FSM_COS source integration and its 181 tests passed in run #49213583986, while its separate package-manifest and Markdown-branding gates failed on FSM_COS-owned documentation. Sith policy still requires owner review of ten noncanonical branches; none have been deleted. No Pages deployment, release, package publication, merge, or branch cleanup has occurred.

# MicroBundleDomain — StoryBuilder Pages Experience Brief

**Capability Hangar handoff-station update (2026-12-14 UTC):** the Portable Identity station now shows the real Repository → FSM_COS hand-off: verified closure bindings enter `PortableRuntimeManifest` / `IPortableFsmCos.ExecutePortable`, and FSM_COS performs the numeric compatibility projection internally. It links directly to the FSM_COS runtime-manifest guide, the Repository end-to-end hand-off test, and the passing Repository source-integration run #848. The Pages workflow now checks those station anchors and parses the inline experience script with Node before packaging. Exact Pages artifact validation for site source `15229763996f97c57ca6baed9faa48beb7ae1726` / workflow update `9cfa39994629058dc25ce39a7027b86287beacd0` is pending; no new artifact or deployment is claimed yet.

**Cross-repository portable-composition update (2026-12-14 UTC):** the Domain-owned portable identity/dependency contract and its documentation index are validated at development head `d529735e66d3254c6fa173865341fa905c5dfb92`; exact-head Pack/Test/Coverage [#49210716559](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49210716559) and CiAi Development Evidence [#49210716568](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49210716568) passed. The Repository consumer now passes its actual materialized binding set directly to `IPortableFsmCos.ExecutePortable` without caller-side numeric-root translation; exact-head Repository source integration and tests [#49212616582](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49212616582), package verification [#49212616595](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49212616595), and CiAi observation [#49212616624](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49212616624) passed at `65a39717335c8237a980dd6102c1f5a902fc2638`; publication was skipped. FSM_COS has added the source-only `PortableRuntimeManifest` / `IPortableFsmCos` API and focused tests, but its exact-head Pack/Test/source-integration workflow [#49213583986](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49213583986) is still queued, so that final owner-side validation is not yet claimed. The Capability Hangar Pages artifact remains the previously inspected, exact-source artifact for `6db03073ed24deef7c8cf7df5d9333927ca71477`; these downstream code/docs changes did not change the Domain site source. Pages deployment remains explicitly gated and has not occurred. StoryBuilder's cross-repository narrative request is recorded in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7687680194); the Domain experience remains the guided Capability Hangar rather than an FPS scene, as its domain brief specifies.


**Implementation alignment update (2026-12-14 UTC):** the Domain README now enumerates the additive `IPortableMicroBundle` / portable dependency surface and explains the host-owned closure, digest policy, local-ID projection, and pre-activation parity boundary. It also documents requester-scoped provider resolution. The public `MicroBundleDependency` XML summary was cleaned up, and `PortableMicroBundleContractTests.cs` now proves that a third-party-style portable implementation retains the legacy numeric runtime contract while exposing distinct portable identity/dependency declarations and configuration. Exact-head Pack/Test/Coverage [#49204783087](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49204783087) and CiAi Development Evidence [#49204783080](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49204783080) both passed for [`0ca1efcf97b8942808877dbe1e4080255c6e8d86`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/commit/0ca1efcf97b8942808877dbe1e4080255c6e8d86). Sith Policy [#49204782979](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49204782979) remains blocked by the pre-existing noncanonical branch inventory; no branches were deleted. These source/test changes do not alter package metadata or the Pages artifact, which remains tied to its own recorded source SHA below.


**Evidence checkpoint (2026-12-14 UTC):** latest fully validated Pages candidate source is [`7737296170ce4f4ff68bd7426074dae6731f3877`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/commit/7737296170ce4f4ff68bd7426074dae6731f3877). Exact-head Pack/Test/Coverage/Pack [#49188867054](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49188867054), CiAi Development Evidence [#49188867093](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49188867093), and Pages validation/package [#49188867352](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49188867352) all passed. NuGet publication and Pages deployment were skipped. The Pages artifact was downloaded and inspected: [artifact 16707094214](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49188867352/artifacts/16707094214), 8,301 bytes, SHA-256 `f8caea852d867e773c60f098fac4a0a647988fa10d3f8e02e5528c16c14b5177`. Its `evidence.json` identifies exact source `7737296...`, `refs/heads/development`, run `49188867352`, attempt 1, and build timestamp. The packaged hangar links all four stations to focused source/documentation/tests, explains host-derived requester identity and consumer-scoped provider grants, and the Pages workflow validates local docs/tests references before packaging. Sith Policy [#49188867084](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49188867084) fails closed because 10 noncanonical branches remain alongside `development` and `master`; none were deleted. The development branch subsequently advanced through documentation-only owner-brief updates; those commits do not change the already-inspected site artifact, which remains attributed to its own exact source SHA. The requester-scoped provider API is present on development only; the currently published NuGet 1.0.1 package does not contain it. The exact-source package review artifact [16706504025](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49188867054/artifacts/16706504025), 4,104,353 bytes, SHA-256 `360803a69ff520a13623d352f4adfcd03faa83ecc7ccd72f58fac9dea37e5c63`, was inspected and its embedded XML API docs contain the new requester/context/resolver types. Its nuspec still says `1.0.1`; because that version is already published without these APIs, this artifact must not be published as an overwrite. Any separately authorized future publication must use a version greater than 1.0.1. No package version was bumped or package published, and no deployment or independent public-route verification is claimed.
**Repository owner:** MicroBundleDomain  
**Narrative/design coordinator:** StoryBuilder  
**Technical truth and evidence owner:** MicroBundleDomain  
**Shared contract:** [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md)  
**Coordination issue:** [StoryBuilder #26](https://github.com/TrentBest/StoryBuilder/issues/26)

## Identity

- **Purpose:** Define the neutral contracts independently authored capabilities implement to identify themselves, declare requirements, accept configuration, enter a runtime, and participate in composition.
- **Visitor:** Capability author, toolmaker, architect, editor builder, or curious Workshop visitor.
- **Visitor takeaway:** A capability owns its meaning; MicroBundleDomain defines the neutral seam; MicroBundleRepository delivers immutable artifacts; FSM_COS owns dependency closure and composition; FSM_Execution owns runtime execution.
- **Primary interaction mode:** Domain-specific capability instrument / guided learning hangar. FPS movement would add spectacle without clarifying the contract.
- **Truth boundary:** The hangar is a browser-side teaching experience, not a MicroBundle runtime, repository client, editor, or composition host.

## Narrative motif

**“Give every capability a name. Give every dependency a promise. Give every host a common language.”**

The experience should feel like entering a capability fabrication hangar: independent capabilities arrive as opaque capsules, expose their public contract, declare what they require, and are handed to separate artifact and composition systems. The visitor should understand the ownership boundary before seeing API details.

## Opening sequence

Target the shared 20–45 second StoryBuilder opening, with immediate Skip / Explore and Replay controls.

| Beat | Visitor sees | Meaning | Evidence classification |
|---|---|---|---|
| Arrival | A quiet capability hangar; an unlabelled capsule resolves into a MicroBundle | Establish the domain as the neutral capability contract | Fictional framing + conceptual illustration |
| Purpose | Identity, version, dependencies, providers, configuration and lifecycle appear as contract projections | Explain the problem the domain solves | Implemented contract |
| Composition | The capsule is handed to Repository, then FSM_COS, then FSM_Execution; each station has a distinct owner | Explain What / Where / How without leaking responsibilities | Architecture |
| Proof | Visitor inspects runtime and description contracts, portable identity and provider preparation | Connect the explanation to real public types and tests | Implemented; verification tied to exact workflow revision |
| Handoff | Visitor chooses an authoring path: first MicroBundle, portable dependency, editor description, or provider preparation | Move from cinematic into useful learning | Implemented links / documented contracts |

## Exploration instrument

The post-opening hangar should expose four inspectable stations:

1. **Runtime contract:** `IMicroBundle`, descriptor, dependency requests, load context and arbitration context.
2. **Description contract:** `MicroBundleDefinition` and recursive `MicroBundleField` schema for tools/editors that inspect configuration without executing the capability.
3. **Portable identity:** ontology + exact version + optional SHA-256; configuration remains separate; no repository-local or platform-local numeric handle is serialized.
4. **Provider preparation:** provider declarations, version constraints, host-derived requester identity, consumer-scoped grants and preparation before load; no GUI awareness or service locator in the Domain.

Every station links to its source file, contract documentation and focused tests. The Pages workflow checks that those local documentation/test references exist. A concept animation must be labelled illustrative; it must not imply that a browser scene is executing the C# lifecycle.

## Ownership boundaries

- **MicroBundleDomain:** neutral domain contracts, portable identity/dependency value shapes, description schema, lifecycle participation and provider declarations.
- **MicroBundleRepository:** immutable artifact identity, private storage mapping, retrieval, integrity verification and delivery.
- **FSM_COS:** dependency closure, platform-local slot mapping, materialization projection/parity checks, composition and arbitration.
- **FSM_Execution:** execution boundaries.
- **StoryBuilder:** shared narrative grammar, visitor journey, continuity and handoff semantics.
- **CiAi:** build/test/policy evidence and Pages artifact/deployment workflow.
- **Renderer / Visualize:** optional future rendering/visualization backends; do not imply integration from static art.

## Technical truth and proof

| Visitor-facing claim | Classification | Proof boundary |
|---|---|---|
| `IMicroBundle` is the neutral executable capability contract | Implemented | Domain source and contract tests |
| `MicroBundleDefinition` / `MicroBundleField` describe inspectable configuration | Implemented | Domain source and description-contract tests |
| Portable references separate ontology/version/digest from request configuration | Implemented on development candidate | Portable dependency contract and focused tests; not yet a released package surface |
| Numeric runtime IDs are not portable ontology IDs or Repository storage handles | Contract / ownership invariant | Domain and Repository identity documentation; FSM_COS materializer owns reconciliation |
| Provider preparation is host-resolved and precedes load | Implemented contract | Provider preparation documentation and tests |
| Consumer-scoped provider lookup binds the requester to the actual materialized bundle; host grants are checked before returning a typed handle | Additive development contract | `MicroBundleRequesterReference`, `IConsumerScopedMicroBundlePreparationContext`, `IConsumerScopedMicroBundleProviderResolver`, and allow/deny contract tests; host policy remains outside Domain |
| A browser hangar runs a real MicroBundle or composes a runtime | Not implemented | Must not be claimed |

The source revision, workflow run and validation result must be shown separately. A green build is not a deployment; a deployed Pages site is not proof of runtime composition.

## Accessibility and controls

- Skip / Explore now and Replay.
- Keyboard-operable station selection and visible focus.
- Reduced-motion mode; no essential information conveyed only by animation or color.
- Responsive desktop and narrow-screen layouts.
- No autoplay audio, pointer lock, forced full-screen, or server-side dependency.
- All technical explanations remain available silently and without motion.

## Pages delivery boundary

The site is repository-owned static content. Pushes and pull requests may build and package a Pages artifact but must not deploy. The current development workflow defines deployment behind an explicit manual dispatch on `development` with `deploy=true`; the canonical `development` + `master` branch pair must be the complete branch inventory. GitHub only exposes `workflow_dispatch` for a workflow file present on the repository's default branch; this file is currently development-only, and no promotion to `master` is authorized here.

The latest exact-revision Pages artifact was validated and packaged from source `6114c84e91daaab2e8a844b4b39fbce95f6a91eb` by [CiAi Pages run #49215418766](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49215418766). The `github-pages` artifact is 8,714 bytes with SHA-256 `d0bd48aa4241265d082dbcc16119bd9e43e509681bc8965aa92e88509a3198c5`; it is build evidence, not a public-route check, and was not deployed. [CiAi Development Evidence run #49215418477](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/49215418477) also passed and uploaded the exact-revision evidence artifact (3,700 bytes; SHA-256 `f17490a1ed77426aa6323dbb86899f4628098a7ff5280458afd6617332956493`). The Domain package/test workflow #49215418479 passed its package job; NuGet publication was skipped. Sith Policy #49215418516 correctly failed closed because the branch inventory still contains ten noncanonical branches. The Pages configure/deploy jobs were skipped on the push, as designed. The latest Sith run fails closed because the current inventory is `architecture/ontology-first-manifest-runtime-index`, `architecture/portable-dependency-contract`, `chore/standardize-ci-microbundle-domain`, `design/game-domain-boundaries`, `development`, `docs/readme-standard`, `feature/stable-parameter-identity`, `master`, `release-prep/microbundle-ecosystem-foundation`, `work/ciai-evidence-adoption`, `work/ciai-evidence-submodule-checkout`, and `work/soccer-domain-microbundle`. These 10 noncanonical branches are reported for owner review only; none were deleted or altered. The current Pages workflow correctly skips deployment on push and pull-request events.

No package publication, release, merge, branch deletion, credential change, or Pages deployment is authorized by this brief.


## Cross-repository validation boundary

The matching FSM_COS receiving-side workflow [#49213583986](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49213583986) completed its source-integration job successfully: the complete development source graph restored, built, and passed its tests. The FSM_COS test suite passed all 181 tests. Its independent package and documentation gates did not pass: package verification found that `docs/CONSUMING_MICROBUNDLES.md` links to `docs/PORTABLE_RUNTIME_MANIFEST.md`, which is not included in the NuGet package; the Markdown branding gate found missing moniker/footer conventions in `docs/PORTABLE_RUNTIME_MANIFEST.md` and `docs/UML/src/FSM_COS/FsmCos.PortableUML.md`. These are FSM_COS-owned packaging/documentation fixes, not MicroBundleDomain contract defects. No FSM_COS source or package changes were made from this Domain workstream.

## Acceptance

- [ ] StoryBuilder reviews the narrative, shared handoff grammar and return-to-Workshop navigation.
- [ ] Domain owner reviews every technical claim and source reference.
- [x] Each interactive station links to source, documentation and tests; the Pages workflow validates local docs/test paths.
- [ ] Illustrative content is labelled; no live runtime is implied.
- [ ] Skip, Replay, keyboard access, reduced motion and responsive layout are verified.
- [x] Exact-revision build and Pages artifact validation pass for source `6114c84e91daaab2e8a844b4b39fbce95f6a91eb` (run #49215418766); artifact packaging and generated provenance succeeded. Artifact SHA-256: `d0bd48aa4241265d082dbcc16119bd9e43e509681bc8965aa92e88509a3198c5`.
- [ ] Deployment is separately authorized; public route and runtime behavior are independently observed.
