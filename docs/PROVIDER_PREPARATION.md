<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Typed Provider Contracts and Preparation

> **Package status:** These additive contracts are present in the `development` source only. The currently published NuGet 1.0.1 package does not yet contain them; package publication and dependency advancement remain separate release decisions.

## Purpose

A provider declaration is an opaque statement that a MicroBundle exposes a capability. The domain contract records identity and version without defining the capability's meaning or selecting a dependency-injection container.

A provider declaration can be versioned:

```csharp
new MicroBundleProvider("diegetic-gui", "1.2.0")
```

The one-argument constructor remains valid for legacy opaque declarations. An unversioned declaration cannot be used for exact typed provider resolution.

## Exact provider identity

A `MicroBundleProviderReference` pins four values:

- owning MicroBundle ID;
- owning MicroBundle version;
- provider ID;
- provider contract version.

The preparation context exposes a deterministic, immutable `Providers` snapshot of version-pinned declarations across the resolved dependency closure. Legacy unversioned declarations remain visible in descriptors but are omitted from this exact-resolution catalogue. A reference must match a declaration in the resolved composition; a matching name alone is insufficient.

## Host-owned resolution

The host implements `IMicroBundleProviderResolver` for compatibility with unscoped lookup. It resolves a provider reference into the requested CLR capability type:

```csharp
bool TryResolve<TProvider>(
    MicroBundleProviderReference reference,
    out TProvider? provider)
    where TProvider : class;
```

The domain package does not own a global registry, service locator, GUI framework, or provider implementation.

## Consumer-scoped resolution

When provider access depends on which bundle is requesting it, use the additive consumer-scoped contracts:

- `MicroBundleRequesterReference` identifies the requesting materialized bundle by its exact Domain bundle ID and version.
- `IConsumerScopedMicroBundlePreparationContext` extends the existing preparation context with a host-derived `Requester`.
- `IConsumerScopedMicroBundleProviderResolver` receives both that requester identity and the exact `MicroBundleProviderReference`.

The host creates a distinct context for each preparable bundle and derives `Requester` from the actual materialized bundle descriptor. Bundle code calls the inherited `TryGetProvider<TProvider>` with only the provider reference; it cannot supply or override its requester identity. The host context forwards the host-derived requester and provider reference to the consumer-scoped resolver.

The resolver must reject invalid identities and apply its consumer-to-provider grant policy before returning a typed handle. The `Providers` snapshot is discovery metadata, not permission. A handle lookup is also not invocation authorization: hosts may still need to check revocation, expiry, replay, quotas, cancellation, and current policy when a privileged operation is invoked.

The original `IMicroBundleProviderResolver` remains available for compatibility, but it cannot express consumer-specific grants. A host that requires least-privilege consumer policy must use the consumer-scoped resolver and fail closed; it must not silently fall back to the unscoped resolver.

## Optional preparation lifecycle

A MicroBundle may implement `IMicroBundlePreparable`. It can inspect `context.Providers` to discover available, version-pinned declarations before requesting a typed handle:

```csharp
public void Prepare(IMicroBundlePreparationContext context)
{
    if (context.TryGetProvider<IDiegeticGuiCapability>(
        providerReference,
        out var gui))
    {
        // Retain the typed host capability for the later Load/host handoff.
    }
}
```

The example interface is illustrative and is not supplied by MicroBundleDomain.

The composition host resolves and validates the complete dependency closure first. It then calls each preparable bundle once, in deterministic bundle-ID order, before calling any bundle's `Load`. Preparation is for validation and acquiring typed handles; it must not perform irreversible external side effects.

Bundles that do not implement `IMicroBundlePreparable` remain fully compatible. Hosts without the applicable provider resolver return `false` for typed provider lookups; consumer-scoped policy must not fall back to the unscoped resolver.

## Responsibility boundaries

| Concern | Owner |
|---|---|
| Provider ID and exact contract version | MicroBundleDomain |
| Typed provider implementation and resolution | Host / adapter |
| Dependency closure and preparation order | Composition host |
| GUI tools, stations, rendering, and creator policy | GUI / authoring host |
| Bundle installation and arbitration | MicroBundle lifecycle and composition host |

MicroBundleDomain deliberately does not define `IDiegeticGUI` or any GUI-specific type. A GUI contract belongs in the relevant GUI/authoring integration layer; the domain only provides the neutral, typed seam through which a host can resolve it.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
