using Application.Shippers;
using Moq;

namespace UnitTests.Shippers;

public class ShipperLoaderServiceTests
{
    private static readonly Mock<IShipperRepository> MockShipperRepository = new Mock<IShipperRepository>();

    private static readonly  ShipperLoaderService Loader = new ShipperLoaderService(MockShipperRepository.Object);
    private static void ClearShippersDic() => ShippersInMemoryStore.AddShippers([]);

    [Fact]
    public async Task LoadShippers_100Shippers_SameInDictionary()
    {
        var shippers = Enumerable.Range(0, 100)
            .Select(i => new ShipperInMemoryDto(Guid.NewGuid(), $"https://shipper{i}.test/webhook"))
            .ToList();

        MockShipperRepository.Setup(r => r.GetActiveShippers(CancellationToken.None)).ReturnsAsync(shippers);
        await Loader.Load(CancellationToken.None);

        var loadedShippers = ShippersInMemoryStore.GetShippers();

        Assert.Equal(loadedShippers.Count, shippers.Count);

        foreach (var shipperInMemoryDto in loadedShippers)
        {
            Assert.Equal(shipperInMemoryDto.Key, shippers.First(s => s.ShipperId == shipperInMemoryDto.Key).ShipperId);
            Assert.Equal(shipperInMemoryDto.Value.EndpointUrl, shippers.First(s => s.ShipperId == shipperInMemoryDto.Key).EndpointUrl);
        }

        ClearShippersDic();
    }

    [Fact]
    public async Task LoadShippers_DictionaryAlreadyHasData_OldDataReplacedByNewData()
    {
        var oldShippers = Enumerable.Range(0, 10)
            .Select(i => new ShipperInMemoryDto(Guid.NewGuid(), $"https://old-shipper{i}.test/webhook"))
            .ToList();

        var newShippers = Enumerable.Range(0, 5)
            .Select(i => new ShipperInMemoryDto(Guid.NewGuid(), $"https://new-shipper{i}.test/webhook"))
            .ToList();

        MockShipperRepository.Setup(r => r.GetActiveShippers(CancellationToken.None)).ReturnsAsync(oldShippers);
        await Loader.Load(CancellationToken.None);

        MockShipperRepository.Setup(r => r.GetActiveShippers(CancellationToken.None)).ReturnsAsync(newShippers);
        await Loader.Load(CancellationToken.None);

        var loadedShippers = ShippersInMemoryStore.GetShippers();

        Assert.Equal(newShippers.Count, loadedShippers.Count);

        foreach (var oldShipper in oldShippers)
        {
            Assert.False(loadedShippers.ContainsKey(oldShipper.ShipperId));
        }

        foreach (var newShipper in newShippers)
        {
            Assert.True(loadedShippers.ContainsKey(newShipper.ShipperId));
            Assert.Equal(newShipper.EndpointUrl, loadedShippers[newShipper.ShipperId].EndpointUrl);
        }

        ClearShippersDic();
    }
}
