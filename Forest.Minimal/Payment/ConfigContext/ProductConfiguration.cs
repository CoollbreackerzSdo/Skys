using Forest.Minimal.Common.ConfigContext;
using Forest.Minimal.Payment.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forest.Minimal.Payment.ConfigContext;

public sealed class ProductConfiguration : EntityEnableConfiguration<Product>
{
    public override void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        base.Configure(builder);

        builder.Property(static x => x.Price)
            .HasColumnName("price")
            .HasPrecision(18, 2);

        builder.Property(static x => x.ElementId)
            .HasConversion(x => x.Value, x => x)
            .HasColumnName("element_id");

        builder.Property(static x => x.State)
            .HasColumnName("state");

        builder.Property(static x => x.Currency)
            .HasColumnName("currency")
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(static x => x.ProviderProductId)
            .HasColumnName("provider_product_id")
            .HasMaxLength(255);

        builder.Property(static x => x.ProviderPriceId)
            .HasColumnName("provider_price_id")
            .HasMaxLength(255);

        builder.Property(static x => x.Register)
            .HasColumnName("register");

        builder.HasIndex(static x => x.ElementId);
        builder.HasIndex(static x => x.Register);
        builder.HasIndex(static x => x.ProviderProductId).IsUnique();
        builder.HasIndex(static x => x.ProviderPriceId).IsUnique();
    }
}
