using Forest.Minimal.Common.ConfigContext;
using Forest.Minimal.Payment.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forest.Minimal.Payment.ConfigContext;

public sealed class PaymentsConfiguration : EntityTypeConfiguration<Payments>
{
    public override void Configure(EntityTypeBuilder<Payments> builder)
    {
        builder.ToTable("payments");

        base.Configure(builder);

        builder.Property(static x => x.UserId)
            .HasConversion(x => x.Value, x => x)
            .HasColumnName("user_id");
        builder.Property(static x => x.ProductId)
            .HasConversion(x => x.Value, x => x)
            .HasColumnName("product_id");
        builder.Property(static x => x.PurchaseId)
            .HasConversion(x => x.Value, x => x)
            .HasColumnName("purchase_id");
        builder.Property(static x => x.Price).HasColumnName("price").HasPrecision(18, 2);
        builder.Property(static x => x.ProviderPaymentId).HasColumnName("provider_payment_id").HasMaxLength(255);
        builder.Property(static x => x.Register).HasColumnName("register");
        builder.Property(static x => x.IsEnable).HasColumnName("enable");

        builder.HasIndex(static x => x.UserId);
        builder.HasIndex(static x => x.ProductId);
        builder.HasIndex(static x => x.PurchaseId);
        builder.HasIndex(static x => x.ProviderPaymentId);
    }
}
