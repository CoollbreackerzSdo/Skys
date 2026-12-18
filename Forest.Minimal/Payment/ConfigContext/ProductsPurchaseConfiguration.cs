using Forest.Minimal.Common.ConfigContext;
using Forest.Minimal.Payment.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forest.Minimal.Payment.ConfigContext;

public sealed class ProductsPurchaseConfiguration : EntityTypeConfiguration<ProductsPurchase>
{
    public override void Configure(EntityTypeBuilder<ProductsPurchase> builder)
    {
        builder.ToTable("products_and_purchase");

        base.Configure(builder);

        builder.Property(static x => x.ProductId)
            .HasConversion(x => x.Value, x => x)
            .HasColumnName("product_id");
        builder.Property(static x => x.PurchaseId)
            .HasConversion(x => x.Value, x => x)
            .HasColumnName("purchase_id");

        builder.HasIndex(static x => x.PurchaseId);
        builder.HasIndex(static x => x.ProductId);
        builder.HasIndex(static x => new { x.PurchaseId, x.ProductId }).IsUnique();
    }
}
