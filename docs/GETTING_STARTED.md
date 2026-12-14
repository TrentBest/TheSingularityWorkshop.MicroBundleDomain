# Getting Started

This guide answers the practical question:

> **How do I turn one of my capabilities into a MicroBundle that another composition host can use without taking a dependency on that host?**

## If you are completely new

Start with **[What Is a MicroBundle?](WHAT_IS_A_MICROBUNDLE.md)**.

Then follow the **[MicroBundle Adventures](ADVENTURES.md)**.

The adventures intentionally teach one idea at a time:

~~~text
What is it?
    |
    v
Build one
    |
    v
Add a dependency
    |
    v
Put it in a repository
    |
    v
Make it configurable
    |
    v
Build your own ecosystem
    |
    v
Understand arbitration
~~~

You do not need to understand the entire framework before writing your first capability.

## 1. Add the package

The corrected package is staged as:

~~~xml
<PackageReference Include="TheSingularityWorkshop.MicroBundleDomain"
                  Version="1.0.1" />
~~~

The published NuGet package `1.0.1` targets .NET 8. The current `development` source targets .NET 10; use a project reference when building that source, and do not assume the published package and current development target frameworks are identical. Neither source nor package has a dependency on FSM_COS, MicroBundleRepository, REST, storage, GUI, or a host application.

## 2. Define your capability

Start with `IMicroBundle`.

A minimal capability looks like this:

~~~csharp
using TheSingularityWorkshop.MicroBundleDomain;

public sealed class GreetingMicroBundle : IMicroBundle
{
    public MicroBundleDescriptor Descriptor { get; } =
        new(
            id: 1001,
            version: "1.0.0",
            providers:
            [
                new MicroBundleProvider("greeting")
            ]);

    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
        [];

    public void Load(IMicroBundleLoadContext context)
    {
        // Initialize the capability for this runtime.
    }

    public bool Arbitrate(
        IMicroBundleArbitrationContext context,
        int roundIndex)
    {
        // Return true when this capability changed the composition
        // and another arbitration round is required.
        return false;
    }
}
~~~

You now have a capability with a domain-owned identity and lifecycle.

## 3. Give it dependencies

Suppose the greeting capability needs a localization capability:

~~~csharp
public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
[
    MicroBundleDependencyRequest.Unconfigured(2001, "1.0.0")
];
~~~

Or provide configuration bytes with the request:

~~~csharp
public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
[
    MicroBundleDependencyRequest.Pinned(
        bundleId: 2001,
        version: "1.0.0",
        configuration: configurationBytes)
];
~~~

The important distinction is that your bundle **declares the dependency**. Prefer the version-pinned overload for deterministic artifact selection. The one-argument overload is retained only for legacy in-process compatibility and is obsolete for new code.

It does not reach into the host and load it itself.

## 4. Read host-supplied configuration

The host supplies an `IMicroBundleLoadContext`.

Your bundle can request its configuration:

~~~csharp
public void Load(IMicroBundleLoadContext context)
{
    if (!context.TryGetConfiguration(
        Descriptor.Id,
        out var configuration))
    {
        return;
    }

    // Interpret configuration according to your domain/protocol.
}
~~~

MicroBundleDomain deliberately treats the configuration as opaque bytes.

That keeps serialization and protocol choices outside the domain contract.

## 5. Prepare optional typed capabilities before loading

A bundle that needs a host-provided capability before its own `Load` method can opt into
`IMicroBundlePreparable`. This is additive: the original `IMicroBundle` contract remains
unchanged, and bundles that do not implement the optional interface continue to work.

```csharp
public sealed class GreetingMicroBundle : IMicroBundle, IMicroBundlePreparable
{
    // Descriptor, Dependencies, Load, and Arbitrate remain as above.

    public void Prepare(IMicroBundlePreparationContext context)
    {
        // Inspect context.Providers for exact, version-pinned declarations.
        // Request a typed handle with TryGetProvider<TProvider>(reference, out provider).
        // Retain the handle for the later Load/host handoff when resolution succeeds.
    }
}
```

The host—not the bundle—owns the preparation schedule. It first resolves and validates the
complete dependency closure, then calls each eligible bundle once in deterministic bundle-ID
order, before calling any bundle's `Load`. Preparation is for validation and acquiring
host-provided handles; do not perform irreversible external side effects there.

When provider access requires least-privilege grants, the host supplies an
`IConsumerScopedMicroBundlePreparationContext` whose requester identity is derived from the
materialized bundle. The bundle cannot choose that identity. Provider discovery metadata is
not permission, and a host requiring consumer-scoped policy must not fall back to unscoped
resolution.

These preparation contracts are present on the `development` source line; they are not in
the published NuGet 1.0.1 package. See [Provider Preparation](PROVIDER_PREPARATION.md) for
the full contract and compatibility boundary.

## 6. Participate in arbitration

Loading establishes the capability in the runtime.

Arbitration lets the capability respond to the **composition around it**.

~~~csharp
public bool Arbitrate(
    IMicroBundleArbitrationContext context,
    int roundIndex)
{
    foreach (var bundle in context.Bundles)
    {
        // Inspect participating capabilities.
    }

    return false;
}
~~~

Return true only when your bundle actually changed something that requires another composition round.

The host owns the arbitration loop. The MicroBundle owns its response to the composition.

## 7. Add an editor definition when your capability is configurable

If your capability has data that tooling should be able to inspect, define a `MicroBundleDefinition`. Give each configurable field an explicit stable ID using `MicroBundleFieldBuilder`:

~~~csharp
var definition = new MicroBundleDefinition(
    name: "Greeting",
    descriptor: bundle.Descriptor,
    fields:
    [
        new MicroBundleFieldBuilder("message", MicroBundleFieldKind.String)
            .WithId("com.example.greeting.message")
            .WithDefaultValue("Hello")
            .Build(),

        new MicroBundleFieldBuilder("repeat", MicroBundleFieldKind.Integer)
            .WithId("com.example.greeting.repeat")
            .WithDefaultValue(1)
            .WithRange(1, 10)
            .Build()
    ]);

if (!definition.HasStableParameterIds)
{
    throw new InvalidOperationException("Every configurable field needs a stable parameter ID.");
}
~~~

The parameter IDs belong to the capability's schema. Keep them unchanged when renaming or moving fields; do not derive them from labels or nested paths. See [Stable Parameter Identity](STABLE_PARAMETER_IDS.md) for the contract and evolution rules.

A tooling or GUI package can inspect this schema without knowing what a Greeting actually does.

## 8. Understand identity before publishing

The current runtime contract uses a non-zero numeric `ulong` identity. Portable artifact identity and repository-local storage handles are separate concepts; do not assume a numeric repository address is globally portable. Read [Identity Model](IDENTITY_MODEL.md) before designing manifests, cross-repository dependencies, or publisher workflows. The portable-to-runtime mapping remains a cross-repository contract under active reconciliation.

## 9. Understand the repository boundary

When you need to discover or materialize capabilities, add a repository layer.

The repository answers:

> **Where can I get this capability?**

The domain package answers:

> **What is this capability?**

Keep those questions separate.

~~~text
MicroBundleDomain
       ^
       |
MicroBundleRepository
       |
       v
artifact / materialization
~~~

The repository can be your own implementation. It does not have to be the Singularity Workshop repository.

Read **[Ecosystem Guide](ECOSYSTEM.md)** for the full model.

## 10. Understand what happens after your package

A typical composition pipeline is:

~~~text
Manifest
   |
   v
Repository / catalog
   |
   v
MicroBundle instances
   |
   v
dependency closure
   |
   v
optional Prepare
   |
   v
Load
   |
   v
Arbitration
   |
   v
RuntimeAssembly
~~~

In the Singularity Workshop ecosystem, FSM_COS performs that orchestration.

Your domain package does not need to know that.

## A useful mental model

Think of a MicroBundle as a **capability that carries its own passport**.

The passport answers:

- Who are you?
- What version are you?
- What capabilities do you require?
- What do you expose?
- How do I install you?
- How do you prepare optional host capabilities before loading?\n- How do you participate when you meet other capabilities?

The repository finds the capability.

The composition host assembles it.

The application manifests the resulting runtime.

## Next steps

- **[What Is a MicroBundle?](WHAT_IS_A_MICROBUNDLE.md)**
- **[Adventures](ADVENTURES.md)**
- **[Ecosystem Guide](ECOSYSTEM.md)**
- **[Architecture](ARCHITECTURE.md)**
- **[Theory](THEORY.md)**
