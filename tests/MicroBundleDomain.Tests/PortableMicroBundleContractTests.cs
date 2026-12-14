using TheSingularityWorkshop.MicroBundleDomain;
using Xunit;

namespace MicroBundleDomain.Tests;

public sealed class PortableMicroBundleContractTests
{
    [Fact]
    public void Portable_contract_is_additive_to_the_numeric_runtime_contract()
    {
        var bundle = new TestPortableBundle();
        IMicroBundle runtimeBundle = bundle;

        Assert.Equal(900UL, runtimeBundle.Id);
        Assert.Equal(900UL, runtimeBundle.Descriptor.Id);
        Assert.Equal("2.1.0", runtimeBundle.Descriptor.Version);

        Assert.True(bundle.PortableIdentity.IsValid);
        Assert.Equal("com.example.geometry", bundle.PortableIdentity.Ontology);
        Assert.Equal("2.1.0", bundle.PortableIdentity.Version);

        var portableDependency = Assert.Single(bundle.PortableDependencies);
        Assert.Equal("com.example.mesh", portableDependency.Reference.Ontology);
        Assert.Equal("4.0.2", portableDependency.Reference.Version);
        Assert.Equal(new byte[] { 0x10, 0x20 }, portableDependency.Configuration.ToArray());

        // The Domain exposes both declaration surfaces. The composition host is responsible
        // for mapping the portable dependency to this materialized local runtime identity
        // and validating exact descriptor/request parity before activation.
        var descriptorDependency = Assert.Single(runtimeBundle.Descriptor.Dependencies);
        var runtimeRequest = Assert.Single(runtimeBundle.Dependencies);
        Assert.Equal(901UL, descriptorDependency.BundleId);
        Assert.Equal("4.0.2", descriptorDependency.Version);
        Assert.Equal(901UL, runtimeRequest.BundleId);
        Assert.Equal("4.0.2", runtimeRequest.Version);
        Assert.Equal(new byte[] { 0x10, 0x20 }, runtimeRequest.Configuration.ToArray());
    }

    private sealed class TestPortableBundle : IPortableMicroBundle
    {
        private static readonly byte[] Configuration = [0x10, 0x20];

        public MicroBundleDescriptor Descriptor { get; } =
            new(900, "2.1.0", [MicroBundleDependency.Pinned(901, "4.0.2")]);

        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
        [
            MicroBundleDependencyRequest.Pinned(901, "4.0.2", Configuration)
        ];

        public PortableMicroBundleReference PortableIdentity { get; } =
            new("com.example.geometry", "2.1.0");

        public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies { get; } =
        [
            new(
                new PortableMicroBundleReference("com.example.mesh", "4.0.2"),
                Configuration)
        ];

        public void Load(IMicroBundleLoadContext context) { }

        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex) => false;
    }
}
