namespace TheSingularityWorkshop.MicroBundleDomain;

/// <summary>
/// Compatibility resolver for typed provider lookup without requester identity.
/// Implementations belong to the host; the domain contract does not prescribe a service container.
/// </summary>
/// <remarks>
/// This interface cannot express consumer-specific grants. Hosts that require least-privilege
/// consumer policy must use <see cref="IConsumerScopedMicroBundleProviderResolver"/> and must
/// not silently fall back to this unscoped resolver.
/// </remarks>
public interface IMicroBundleProviderResolver
{
    /// <summary>
    /// Attempts to resolve the requested provider as the requested capability type.
    /// The reference pins the owning bundle identity/version and provider contract version.
    /// </summary>
    bool TryResolve<TProvider>(
        MicroBundleProviderReference reference,
        out TProvider? provider)
        where TProvider : class;
}
