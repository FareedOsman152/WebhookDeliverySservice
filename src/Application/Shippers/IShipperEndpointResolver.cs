namespace Application.Shippers;

public interface IShipperEndpointResolver
{
    Task<Uri> ResolveAsync(Guid contractId, CancellationToken ct = default);
}
