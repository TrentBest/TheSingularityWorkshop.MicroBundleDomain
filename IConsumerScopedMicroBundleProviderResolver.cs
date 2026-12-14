namespace TheSingularityWorkshop.MicroBundleDomain;

/// <summary>
/// Host-owned resolver for typed provider capabilities with explicit requester identity.
/// </summary>
/// <remarks>
/// Hosts use this contract when provider access is governed by consumer-to-provider grants.
/// The requester is supplied by the host-bound preparation context, not by bundle code.
/// Implementations must reject invalid requester/provider references and apply their own
/// least-privilege policy before returning a typed handle. The interface does not define
/// provider invocation authorization or semantic compatibility.
/// </remarks>
public interface IConsumerScopedMicroBundleProviderResolver
{
    /// <summary>
    /// Attempts to resolve an exact provider for the host-identified requesting MicroBundle.
    /// </summary>
    /// <param name="requester">The host-derived identity of the bundle being prepared.</param>
    /// <param name="providerReference">The exact provider owner and contract identity.</param>
    /// <param name="provider">The typed provider handle when resolution succeeds.</param>
    /// <returns>
    /// True only when the provider is declared, compatible with the requested type and version,
    /// and permitted for this requester by host policy.
    /// </returns>
    bool TryResolve<TProvider>(
        MicroBundleRequesterReference requester,
        MicroBundleProviderReference providerReference,
        out TProvider? provider)
        where TProvider : class;
}
