using System.Collections.Concurrent;

namespace Application.Shippers;

public class ShipperLoaderService(IShipperRepository shipperRepo)
{
    public async Task Load(CancellationToken ct = default)
    {
        var shippers = await shipperRepo.GetActiveShippers(ct);
        ShippersInMemoryStore.AddShippers(shippers);
    }
}

public static class ShippersInMemoryStore
{
    private static readonly ConcurrentDictionary<Guid, ShipperInMemoryDto> Shippers = new();
    private static readonly IReadOnlyDictionary<Guid, ShipperInMemoryDto> ShippersDictionary = Shippers;
    public static IReadOnlyDictionary<Guid, ShipperInMemoryDto>  GetShippers() => ShippersDictionary;

    public static bool IsDown(Guid id)
    {
        if (!ShippersInMemoryStore.GetShippers().TryGetValue(id, out var shipper))
            return false;
        
        return shipper.ReadyOn <= DateTime.UtcNow;
    }

    public static void AddShippers(List<ShipperInMemoryDto> shippers)
    {
        if (!Shippers.IsEmpty)
            Shippers.Clear();
        
        foreach(var shipper in shippers)
        {
            Shippers.TryAdd(shipper.ShipperId, shipper);
        }
    }
}
public record ShipperInMemoryDto(Guid ShipperId, string EndpointUrl)
{
    public void UpdateReadyOn(DateTime readyOn)
    {
        if (readyOn == default || readyOn <= DateTime.UtcNow)
            throw new ArgumentException("ReadyOn must not be default or in the past.", nameof(readyOn));

        ReadyOn = readyOn;
    }
    public DateTime ReadyOn { get; private set; } = DateTime.UtcNow;
}