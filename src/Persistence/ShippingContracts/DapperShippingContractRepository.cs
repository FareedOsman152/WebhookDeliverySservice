using Application.ShippingContracts;
using Domain.ShippingContracts;

namespace Persistence.ShippingContracts;

public class DapperShippingContractRepository : IShippingContractRepository
{
    public Task Add(ShippingContract contract, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ShippingContract?> GetActiveContract(Guid contractId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ShippingContract?> GetActiveContract(string marketplaceTradeLicense, string shipperTradeLicense, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsActiveContractExist(string marketplaceTradeLicense, string shipperTradeLicense, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
