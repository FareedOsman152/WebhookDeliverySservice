using Application.Marketplaces;
using Domain.Marketplaces;

namespace Persistence.Marketplaces;

public class DapperMarketplaceRepository : IMarketplaceRepository
{
    public Task Add(Marketplace marketplace, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Marketplace?> GetByTradeLicense(string tradeLicense, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
