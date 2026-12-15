# MicroBundleDomain Contract Reference

This reference records the public contract as implemented on `development`. It separates API facts from responsibilities that remain with a composition host.

## Runtime capability

### `IMicroBundle`

A concrete capability supplies:

- `Descriptor`: its domain-owned descriptor;
- `Dependencies`: dependency requests, including optional opaque configuration bytes;
- `Load(context)`: installation into a host-provided runtime context;
- `Arbitrate(context, roundIndex)`: participation in host-driven composition arbitration.

The default `Id` implementation returns `Descriptor.Id`. The current runtime identifier is a non-zero `ulong`; it is not a portable artifact identity or a repository-local handle.

A MicroBundle does not create its own runtime, fetch its own dependencies, choose the global load order, or own the arbitration loop. Those are composition-host responsibilities.

## Descriptor and declarations

### `MicroBundleDescriptor`

The descriptor captures:

- non-zero numeric `Id`;
- non-empty `Version` string;
- optional dependency declarations;
- optional provider declarations.

The constructor snapshots dependency and provider enumerables into read-only collections. It rejects zero dependency IDs, duplicate dependency IDs, blank provider IDs, and duplicate provider IDs using ordinal comparison.

The Domain currently requires a non-empty version string; it does not parse or enforce Semantic Versioning.

### `MicroBundleDependency`

A descriptor dependency identifies another numeric bundle ID and may include an exact version. `Pinned(bundleId, version)` validates both values. The unpinned form is retained for compatibility, but it does not identify an immutable revision.

### `MicroBundleDependencyRequest`

A runtime request carries:

- numeric `BundleId`;
- opaque `ReadOnlyMemory<byte>` configuration;
- optional exact `Version`.

Use `Pinned(bundleId, version, configuration)` or `Unconfigured(bundleId, version)` for deterministic exact-version requests. The legacy one-argument `Unconfigured(bundleId)` overload is obsolete and does not pin an artifact version.

The Domain does not decode the configuration bytes. Their schema and serialization belong to the capability and its integration contract.

Descriptor dependencies and runtime dependency requests are related declarations, but they are different types: the descriptor records dependency identity/version metadata, while the runtime request can also carry configuration. The Domain does not currently enforce parity between those two collections. Hosts and bundle authors must not assume that parity is automatically validated.

## Portable identity and dependency declarations

### `PortableMicroBundleReference`

Identifies a portable capability revision by canonical ontology string and exact version, with an optional SHA-256 digest. It contains no repository storage handle or platform-local runtime slot. `IsContentPinned` is true only when the reference is valid and includes a digest; publication/runtime policies requiring byte pinning must enforce that condition and verify the retrieved bytes.

### `PortableMicroBundleDependency`

Pairs a valid portable reference with optional opaque request configuration. Configuration is preserved for composition but is not part of artifact identity.

### `IPortableMicroBundle`

An additive interface for capabilities participating in portable composition. `PortableIdentity` identifies the materialized artifact, and `PortableDependencies` is authoritative for the portable dependency closure.

The Domain does not map ontology identities to local slots, retrieve artifacts, verify digests, or enforce parity. The host/materializer must map the complete portable closure to platform-local numeric runtime identities and verify before staging that both `MicroBundleDescriptor.Dependencies` and `IMicroBundle.Dependencies` are exact projections of the portable declarations, including exact version pins and corresponding configuration bytes. Missing, extra, duplicate, conflicting, or unpinned projections fail closed.

The legacy numeric contract remains supported and is not silently reinterpreted as portable identity. See [Portable Dependency Contract](PORTABLE_DEPENDENCY_CONTRACT.md) and [Identity Model](IDENTITY_MODEL.md).

## Host contexts

### `IMicroBundleLoadContext`

Exposes the runtime ID and a lookup for configuration associated with a bundle ID. It does not prescribe a serializer or expose storage/transport APIs.

### `IMicroBundleArbitrationContext`

Exposes the runtime ID, the bundles participating in the current composition, and an optional opaque `ExperienceContext`. A concrete host may provide a richer implementation, but host-specific types do not belong in this package.

The host controls arbitration rounds, termination/convergence policy, and failure handling. A MicroBundle returns whether its own arbitration step changed composition according to the host's documented convention.

### Optional pre-load preparation

- `IMicroBundlePreparable` is an opt-in lifecycle interface; it does not add a method to `IMicroBundle` and does not change the legacy load/arbitration contract.
- `IMicroBundlePreparationContext` exposes the runtime ID, a deterministic immutable snapshot of version-pinned provider declarations across the resolved closure, and typed provider lookup.
- The host invokes `Prepare(context)` only after resolving and validating the complete dependency closure, in deterministic bundle-ID order, and before invoking any bundle's `Load`.
- Preparation is for validating and retaining host-provided handles. It should not perform irreversible external side effects. The Domain defines the seam; the host owns scheduling, resolver implementation, authorization, and failure policy.
- Hosts without consumer-specific grants may use the base preparation context for compatibility. When least-privilege requester policy is required, use the consumer-scoped context below and do not fall back to unscoped resolution.

### Consumer-scoped provider preparation

- `MicroBundleRequesterReference` identifies the requesting materialized bundle by non-zero Domain bundle ID and exact bundle version.
- `IConsumerScopedMicroBundlePreparationContext` extends the preparation context with the host-derived requester identity. The host creates one context per preparable bundle; bundle code cannot supply or override this identity.
- `IConsumerScopedMicroBundleProviderResolver` receives the requester identity and exact `MicroBundleProviderReference`, allowing the host to apply consumer-to-provider grants before returning a typed handle.

The unscoped `IMicroBundleProviderResolver` remains a compatibility seam but cannot express consumer-specific grants. A host requiring least-privilege access must use the consumer-scoped resolver and fail closed rather than fall back. Provider discovery does not imply permission, and handle resolution does not replace invocation-time authorization.

## Editor and authoring description

### `MicroBundleDefinition`

A definition provides a human-readable name, a descriptor, and a recursively inspectable field collection. It is a schema/authoring surface, not executable behavior and not a GUI model.

Top-level field names must be non-empty and unique using ordinal comparison. Null field entries are rejected. Explicit parameter IDs, when present, must be unique across the complete nested definition.

`HasStableParameterIds` is true only when every field in the definition has a non-null parameter ID. An empty field collection is therefore complete by definition.

### `MicroBundleField` and `MicroBundleFieldKind`

The semantic field kinds are:

- `String`
- `Integer`
- `Float`
- `Boolean`
- `Object`

The field constructor rejects undefined enum values, child fields on non-Object kinds, numeric bounds on non-numeric kinds, incomplete numeric bound pairs, non-finite numeric bounds, and ranges whose minimum exceeds their maximum. Nested child entries must be non-null and uniquely named within their parent object. These invariants apply whether a field is created directly or through the builder.

Fields can carry an optional default value, inclusive numeric bounds, nested children, and an optional explicit parameter ID. The Domain does not impose a wire format or validate arbitrary `object?` default values against an application-specific serialization schema; tooling/serialization layers must validate and encode values according to their own explicit schema.

### `MicroBundleFieldBuilder`

The fluent builder supports:

- `WithId`: assign an author-owned stable parameter ID;
- `WithDefaultValue`: supply a default;
- `WithRange`: set finite inclusive bounds for Integer/Float fields;
- `AddChild`: add a uniquely named child to an Object field;
- `Build`: create the field schema.

The builder rejects undefined field kinds and invalid ranges at authoring time; the `MicroBundleField` constructor independently enforces the same schema invariants for callers that construct fields directly. Stable IDs must not be derived from names, paths, array positions, random load-time values, or artifact hashes. See [Stable Parameter Identity](STABLE_PARAMETER_IDS.md).

## Explicitly outside this contract

MicroBundleDomain does not implement:

- portable ontology-to-runtime identity mapping;
- repository-local artifact addresses or storage;
- artifact hashing, signatures, publisher authentication, or trust policy;
- dependency graph traversal, ordering, or version conflict resolution;
- a provider registry, provider lookup implementation, or typed invocation;
- serialization, schema migration, or configuration override resolution;
- arbitration convergence, scheduling, execution, or RuntimeAssembly construction;
- Experience publication or host activation.

Those boundaries must be implemented by their owning layers and tested at integration seams. See [Identity Model](IDENTITY_MODEL.md), [Provider Resolution Contract](PROVIDER_RESOLUTION_CONTRACT.md), and [the Repository domain map](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/blob/development/docs/DOMAIN_MAP.md).

## API evolution rule

Before adding a public type or member, identify the consumer and the invariant it enables. Prefer an additive contract with tests over host-specific convenience APIs. Do not move repository, composition, serialization, scheduling, GUI, or application policy into the neutral Domain package merely because those systems consume MicroBundles.
