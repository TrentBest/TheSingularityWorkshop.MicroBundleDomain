namespace TheSingularityWorkshop.MicroBundleDomain;

/// <summary>
/// Host-neutral, read-only capability access supplied during composition preparation.
/// Preparation runs after the dependency closure is resolved and before any bundle is loaded.
/// </summary>
/// <remarks>
/// When provider access is consumer-scoped, the host supplies an
/// <see cref="IConsumerScopedMicroBundlePreparationContext"/> whose requester identity is
/// derived from the actual materialized bundle. The base context remains available for
/// compatibility with hosts that do not apply consumer-specific provider grants.
/// </remarks>
public interface IMicroBundlePreparationContext
{
    /// <summary>Gets the runtime identity being assembled.</summary>
    ulong RuntimeId { get; }

    /// <summary>
    /// Gets the immutable, deterministic snapshot of version-pinned provider declarations
    /// across the resolved dependency closure. Legacy unversioned declarations are omitted.
    /// </summary>
    IReadOnlyList<MicroBundleProviderReference> Providers { get; }

    /// <summary>
    /// Attempts to resolve a typed handle for an exact provider declared by a participating bundle.
    /// Returns false when the provider is not declared, its version does not match, or the host
    /// has no applicable resolver.
    /// </summary>
    bool TryGetProvider<TProvider>(
        MicroBundleProviderReference reference,
        out TProvider? provider)
        where TProvider : class;
}
