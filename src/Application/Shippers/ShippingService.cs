using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Shared;

namespace Application.Shippers;

public class ShippingService(HttpClient httpClient, IShipperEndpointResolver endpointResolver, ILogger<ShippingService> logger): IShippingService
{
    public async Task<Result> ShipAsync(Guid shippingContractId, IEnumerable<OrderToShippingDto> orders, CancellationToken ct)
    {
        var uri = await endpointResolver.ResolveAsync(shippingContractId, ct);

        var response = await httpClient.PostAsJsonAsync(uri, orders, ct);
        return await HandleResponse(response, ct);
    }

    // private method to handle response
    private async Task<Result> HandleResponse(HttpResponseMessage response, CancellationToken ct)
    {
        // the response will always have a message
        var message = await response.Content.ReadAsStringAsync(ct);
        var statusCode = (int)response.StatusCode;

        // 2** => result success
        if (response.IsSuccessStatusCode)
        {
            logger.LogInformation("Shipper responded with success. StatusCode: {StatusCode}, Message: {Message}", statusCode, message);
            return new Success(message);
        }

        // 400 =>  result failed with response message
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            logger.LogWarning("Shipper rejected the request. StatusCode: {StatusCode}, Message: {Message}", statusCode, message);
            return new Failure([message]);
        }

        // 500 => unknown with message
        if (statusCode >= 500)
        {
            logger.LogError("Shipper failed with server error. StatusCode: {StatusCode}, Message: {Message}", statusCode, message);
            return new UnKnown([$"Unknown error: {message}"]);
        }

        logger.LogWarning("Shipper responded with unexpected status code. StatusCode: {StatusCode}, Message: {Message}", statusCode, message);
        return new UnKnown([$"Unexpected status code {statusCode}: {message}"]);
    }
}
