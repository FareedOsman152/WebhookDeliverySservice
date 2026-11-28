using Application.Shippers;
using Application.ShippingContracts;
using Domain.ShippingContracts;
using Moq;

namespace UnitTests.Shippers;

public class ShipperEndpointResolverTests
{
    private static readonly Mock<IShippingContractRepository> MockShippingContractRepository = new Mock<IShippingContractRepository>();

    private static readonly ShipperEndpointResolver Resolver = new ShipperEndpointResolver(MockShippingContractRepository.Object);
    private static void ClearShippersDic() => ShippersInMemoryStore.AddShippers([]);

    [Fact]
    public async Task ResolveAsync_ContractExistAndShipperInDictionary_ReturnsShipperEndpoint()
    {
        var shipperId = Guid.NewGuid();
        var contractId = Guid.NewGuid();
        var contract = new ShippingContract(Guid.NewGuid(), shipperId);
        var shipper = new ShipperInMemoryDto(shipperId, "https://shipper.test/webhook");

        ShippersInMemoryStore.AddShippers([shipper]);
        MockShippingContractRepository.Setup(r => r.GetActiveContract(contractId, CancellationToken.None)).ReturnsAsync(contract);

        var uri = await Resolver.ResolveAsync(contractId, CancellationToken.None);

        Assert.Equal(new Uri(shipper.EndpointUrl), uri);

        ClearShippersDic();
    }

    [Fact]
    public async Task ResolveAsync_NoContract_ThrowsInvalidOperationException()
    {
        var contractId = Guid.NewGuid();

        MockShippingContractRepository.Setup(r => r.GetActiveContract(contractId, CancellationToken.None)).ReturnsAsync((ShippingContract?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => Resolver.ResolveAsync(contractId, CancellationToken.None));

        ClearShippersDic();
    }

    [Fact]
    public async Task ResolveAsync_ShipperNotInDictionary_ThrowsInvalidOperationException()
    {
        var contractId = Guid.NewGuid();
        var contract = new ShippingContract(Guid.NewGuid(), Guid.NewGuid());

        ShippersInMemoryStore.AddShippers([new ShipperInMemoryDto(Guid.NewGuid(), "https://other-shipper.test/webhook")]);
        MockShippingContractRepository.Setup(r => r.GetActiveContract(contractId, CancellationToken.None)).ReturnsAsync(contract);

        await Assert.ThrowsAsync<InvalidOperationException>(() => Resolver.ResolveAsync(contractId, CancellationToken.None));

        ClearShippersDic();
    }
}
