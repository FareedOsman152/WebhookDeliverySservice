using Domain.Shippers;
using Shared;

namespace Application.Shippers;

public interface IShippingService
{
    public Task<Result> ShipAsync(Guid shippingContractId, IEnumerable<OrderToShippingDto> orders, CancellationToken ct);
}

public record OrderToShippingDto(string OrderDetails, string ShippingDetails);