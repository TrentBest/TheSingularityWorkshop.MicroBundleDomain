using TheSingularityWorkshop.MicroBundleDomain;
using Xunit;

namespace MicroBundleDomain.Tests;

public sealed class MicroBundleRequesterProviderTests
{
    [Fact]
    public void Requester_reference_requires_nonzero_bundle_id_and_exact_version()
    {
        Assert.True(new MicroBundleRequesterReference(7, "1.2.3").IsValid);
        Assert.False(new MicroBundleRequesterReference(0, "1.2.3").IsValid);
        Assert.False(new MicroBundleRequesterReference(7, "").IsValid);
        Assert.False(new MicroBundleRequesterReference(7, " ").IsValid);
    }

    [Fact]
    public void Preparation_context_binds_provider_lookup_to_host_supplied_requester()
    {
        var allowedDescriptor = new MicroBundleDescriptor(7, "1.2.3");
        var deniedDescriptor = new MicroBundleDescriptor(8, "1.2.3");
        var allowedRequester = new MicroBundleRequesterReference(allowedDescriptor.Id, allowedDescriptor.Version);
        var deniedRequester = new MicroBundleRequesterReference(deniedDescriptor.Id, deniedDescriptor.Version);
        var providerReference = new MicroBundleProviderReference(
            42,
            "3.0.0",
            "diegetic-gui",
            "1.2.0");
        var resolver = new AllowOneRequesterResolver(allowedRequester);
        var allowedContext = new TestPreparationContext(allowedDescriptor, resolver);
        var deniedContext = new TestPreparationContext(deniedDescriptor, resolver);

        Assert.True(allowedContext.TryGetProvider<ITestCapability>(providerReference, out var allowed));
        Assert.NotNull(allowed);

        Assert.False(deniedContext.TryGetProvider<ITestCapability>(providerReference, out var denied));
        Assert.Null(denied);
        Assert.Equal(deniedRequester, resolver.LastRequester);
        Assert.Equal(providerReference, resolver.LastProviderReference);
    }

    private interface ITestCapability { }

    private sealed class TestCapability : ITestCapability { }

    private sealed class AllowOneRequesterResolver(
        MicroBundleRequesterReference allowedRequester) : IConsumerScopedMicroBundleProviderResolver
    {
        public MicroBundleRequesterReference? LastRequester { get; private set; }
        public MicroBundleProviderReference? LastProviderReference { get; private set; }

        public bool TryResolve<TProvider>(
            MicroBundleRequesterReference requester,
            MicroBundleProviderReference providerReference,
            out TProvider? provider)
            where TProvider : class
        {
            LastRequester = requester;
            LastProviderReference = providerReference;
            provider = requester == allowedRequester ? new TestCapability() as TProvider : null;
            return provider is not null;
        }
    }

    private sealed class TestPreparationContext(
        MicroBundleDescriptor requesterDescriptor,
        IConsumerScopedMicroBundleProviderResolver resolver)
        : IConsumerScopedMicroBundlePreparationContext
    {
        public ulong RuntimeId => 99;
        public MicroBundleRequesterReference Requester { get; } =
            new(requesterDescriptor.Id, requesterDescriptor.Version);
        public IReadOnlyList<MicroBundleProviderReference> Providers { get; } =
        [
            new MicroBundleProviderReference(42, "3.0.0", "diegetic-gui", "1.2.0")
        ];

        public bool TryGetProvider<TProvider>(
            MicroBundleProviderReference reference,
            out TProvider? provider)
            where TProvider : class =>
            resolver.TryResolve<TProvider>(Requester, reference, out provider);
    }
}
