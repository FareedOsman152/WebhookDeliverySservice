using System.Collections.Concurrent;

namespace Application.Shippers;

public class ShipperLoaderService(IShipperRepository shipperRepo)
{
    public static ConcurrentDictionary<Guid, ShipperInMemoryDto> Shippers = new();
    public async Task Load(CancellationToken ct = default)
    {
        var shippers = await shipperRepo.GetActiveShippers(ct);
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