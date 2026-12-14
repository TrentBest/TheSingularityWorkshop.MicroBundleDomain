namespace TheSingularityWorkshop.MicroBundleDomain;

/// <summary>
/// Preparation context that identifies the actual MicroBundle being prepared, allowing
/// provider requests to be evaluated under consumer-scoped host policy.
/// </summary>
/// <remarks>
/// The host creates one context for each preparable bundle and derives <see cref="Requester"/>
/// from that bundle's materialized descriptor. Implementations must not accept a requester
/// identity supplied by bundle code. The inherited <see cref="IMicroBundlePreparationContext.TryGetProvider{TProvider}"/>
/// operation is bound to this requester identity.
/// </remarks>
public interface IConsumerScopedMicroBundlePreparationContext : IMicroBundlePreparationContext
{
    /// <summary>
    /// Gets the host-derived identity of the MicroBundle currently receiving preparation.
    /// This is the materialized Domain bundle ID and exact bundle version.
    /// </summary>
    MicroBundleRequesterReference Requester { get; }
}
