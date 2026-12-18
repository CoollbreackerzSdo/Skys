using Forest.Minimal.Common.ConfigContext;
using Forest.Minimal.Payment.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forest.Minimal.Payment.ConfigContext;

public sealed class PurchaseConfiguration : EntityEnableConfiguration<Purchase>
{
    public override void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("purchases");

        base.Configure(builder);

        builder.Property(static x => x.UserId)
            .HasConversion(static x => x.Value, static x => x)
            .HasColumnName("user_id");
        builder.Property(static x => x.Register).HasColumnName("register");
        builder.Property(static x => x.TotalPrice).HasColumnName("total_price").HasPrecision(18, 2);
        builder.Property(static x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(static x => x.Status).HasColumnName("status");
        builder.Property(static x => x.Email).HasColumnName("email").HasMaxLength(320);
        builder.Property(static x => x.ProviderSessionId).HasColumnName("provider_session_id").HasMaxLength(255);
        builder.Property(static x => x.ProviderPaymentId).HasColumnName("provider_payment_id").HasMaxLength(255);
        builder.Property(static x => x.ProviderCustomerId).HasColumnName("provider_customer_id").HasMaxLength(255);
        builder.Property(static x => x.PaidAt).HasColumnName("paid_at");

        builder.HasIndex(static x => x.UserId);
        builder.HasIndex(static x => x.Register);
        builder.HasIndex(static x => x.ProviderSessionId).IsUnique();
        builder.HasIndex(static x => x.ProviderPaymentId).IsUnique();
        builder.HasIndex(static x => x.ProviderCustomerId);

        builder.HasMany(static x => x.Products)
            .WithOne()
            .HasForeignKey(static x => x.PurchaseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
