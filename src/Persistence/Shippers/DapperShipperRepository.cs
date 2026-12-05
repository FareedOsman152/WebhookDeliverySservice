using Application.Shippers;
using Domain.Shippers;

namespace Persistence.Shippers;

public class DapperShipperRepository : IShipperRepository
{
    public Task Add(Shipper shipper, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Shipper?> GetByTradeLicense(string tradeLicense, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<List<ShipperInMemoryDto>> GetActiveShippers(CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
