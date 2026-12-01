using Domain.Order.Enums;
using Domain.Shippers;
using Domain.ShippingContracts;
using Shared;

namespace Domain.Order;

public sealed class MarketplaceOrder: AuditableEntity
{
    private MarketplaceOrder() {}// EF Core

    private MarketplaceOrder(
        string marketplaceOrderId,
        string orderDetails,
        string shippingDetails,
        Guid shippingContractId,
        Guid shipperId)
    {
        MarketplaceOrderId = marketplaceOrderId;
        OrderDetails = orderDetails;
        ShippingDetails = shippingDetails;
        ShippingContractId = shippingContractId;
        ShipperId = shipperId;
        Status = OrderStatus.ReadyToShipping;
        ShippingAttempts = 0;
        _events = [];
    }
    
    public static MarketplaceOrder CreateNewOrder(string marketplaceOrderId, string orderDetails, string shippingDetails, Guid shippingContractId,  Guid shipperId)
    {
        BlankCheckExtensions.ThrowIfAnyBlank(marketplaceOrderId, orderDetails, shippingDetails);
        var newOrder =  new MarketplaceOrder(marketplaceOrderId, orderDetails, shippingDetails, shippingContractId, shipperId);
        newOrder._events.Add(new OrderEvent(newOrder.Id, OrderEventType.MarketplaceSentNewOrder, null, OrderStatus.ReadyToShipping));
        
        return newOrder;
    }
    
    // methods for update the order with the several events, will be done after ef configuration.

    public void AttemptToShipOrder()
    {
        if (Status != OrderStatus.ReadyToShipping)
            throw new InvalidOperationException($"Order {Id} is not ready to ship, current status is {Status.Value}");

        ShippingAttempts++;
        _events.Add(new OrderEvent(Id, OrderEventType.ShippingAttemptStarted, Status, Status));
    }
    
    public string MarketplaceOrderId { get; private set; }
    public OrderStatus Status { get; private set; }
    
    // OrderDetails and ShippingDetails are some details we don't care about in our system now, it must be documented based on a real marketplaces and shippers, so it's skipped
    public string OrderDetails { get; private set; }
    public string ShippingDetails { get; private set; }

    // in the contract we have the marketplace and shipper ids
    public Guid ShippingContractId { get; private set; } // within which shipping contract?
    public ShippingContract ShippingContract { get; private set; }
    
    public Guid ShipperId { get; private set; } 
    public Shipper Shipper { get; private set; }

    public const int MaxShippingAttempts = 10;
    public int ShippingAttempts { get; private set; }


    // SQL Server changes it on every update of the row; EF checks it on save so that if two workers update the same order, the second save fails.
    public byte[] RowVersion { get; private set; }
    
    public IEnumerable<OrderEvent> Events => _events;
    private List<OrderEvent> _events;
}

