using Application.ShippingContracts;

namespace Application.Shippers;

public class ShipperEndpointResolver(IShippingContractRepository shippingContractRepo) : IShipperEndpointResolver
{
    public async Task<Uri> ResolveAsync(Guid contractId, CancellationToken ct = default)
    {
        // get shipper id
        var contract = await shippingContractRepo.GetActiveContract(contractId, ct)
            ?? throw new InvalidOperationException($"No active shipping contract found with id '{contractId}'.");

        var shipperId = contract.ShipperId;

        // get endpoint from the dictionary ShippersInMemoryStore
        if (!ShippersInMemoryStore.GetShippers().TryGetValue(shipperId, out var shipper))
            throw new InvalidOperationException($"Shipper '{shipperId}' was not found in the in-memory store.");

        // build uri
        var uri = new Uri(shipper.EndpointUrl);

        // return
        return uri;
    }
}
