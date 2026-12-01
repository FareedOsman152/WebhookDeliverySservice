using Domain;
using Domain.Order;
using Domain.Order.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Order.Configurations;

internal class MarketplaceOrderEventConfiguration: IEntityTypeConfiguration<MarketplaceOrder>
{
    public void Configure(EntityTypeBuilder<MarketplaceOrder> b)
    {
        b.ToTable("marketplaceOrders", t => t.HasCheckConstraint(
            "CK_marketplaceOrders_ShippingAttempts",
            $"[ShippingAttempts] BETWEEN 0 AND {MarketplaceOrder.MaxShippingAttempts}"));
        b.Property(e => e.Id).ValueGeneratedNever();
        
        b.Property(e => e.Status).HasConversion(toDb => toDb.Value, fromDb => OrderStatus.FromValue(fromDb)).HasMaxLength(50);
        b.Property(e => e.RowVersion).IsRowVersion();
        b.Property(e => e.ShippingAttempts).HasDefaultValue(0);
        
        b.HasIndex(e => new{ e.MarketplaceOrderId, e.ShippingContractId }).IsUnique();
        
        b.Property(e => e.MarketplaceOrderId).HasMaxLength(50);
        b.HasOne(e => e.ShippingContract).WithMany(e => e.Orders).HasForeignKey(e => new { e.ShippingContractId, e.ShipperId }).HasPrincipalKey(c => new { c.Id, c.ShipperId }).IsRequired().OnDelete(DeleteBehavior.Restrict);
        b.HasOne(e => e.Shipper).WithMany().HasForeignKey(e => e.ShipperId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        b.HasMany(e => e.Events).WithOne(e => e.Order).HasForeignKey(e => e.OrderId).IsRequired().OnDelete(DeleteBehavior.Restrict);
    }
}