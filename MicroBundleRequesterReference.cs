namespace TheSingularityWorkshop.MicroBundleDomain;

/// <summary>
/// Identifies the MicroBundle that the host is currently preparing and that is requesting
/// a typed provider capability.
/// </summary>
/// <remarks>
/// The host derives this identity from the actual materialized bundle descriptor. It is not
/// supplied by the requesting bundle and is not a portable artifact identity, experience ID,
/// repository storage handle, or provider-owner identity.
/// </remarks>
public readonly record struct MicroBundleRequesterReference(
    ulong BundleId,
    string BundleVersion)
{
    /// <summary>Gets whether the host-supplied requester identity is complete.</summary>
    public bool IsValid =>
        BundleId != 0 &&
        !string.IsNullOrWhiteSpace(BundleVersion);
}
