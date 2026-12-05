using Application.Order;
using Domain.Order;

namespace Persistence.Order;

public class DapperMarketplaceOrderRepository : IMarketplaceOrderRepository
{
    public Task Add(MarketplaceOrder order, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<MarketplaceOrder?> GetById(Guid orderId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<MarketplaceOrder?> GetOrderWithEvents(Guid orderId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsExist(Guid orderId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsExist(string marketplaceOrderId, Guid shippingContractId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<List<MarketplaceOrder>> GetReadyToShippingOrders(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task Update(MarketplaceOrder order, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
