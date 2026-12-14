namespace TheSingularityWorkshop.MicroBundleDomain;

/// <summary>
/// Optional lifecycle contract for bundles that need typed capabilities during preparation.
/// </summary>
/// <remarks>
/// The host invokes <see cref="Prepare"/> after resolving and validating the complete dependency
/// closure, in deterministic bundle-ID order, and before invoking any bundle's <c>Load</c>.
/// When consumer-specific provider grants are required, the host supplies a distinct
/// <see cref="IConsumerScopedMicroBundlePreparationContext"/> for each bundle, deriving its
/// requester identity from that bundle's materialized descriptor. Preparation should validate
/// and retain host-provided handles only; it must not perform irreversible external side effects.
/// </remarks>
public interface IMicroBundlePreparable
{
    /// <summary>Prepares this bundle against the resolved composition and host capability handles.</summary>
    void Prepare(IMicroBundlePreparationContext context);
}
