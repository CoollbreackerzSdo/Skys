using Forest.Minimal.Common.ConfigContext;
using Forest.Minimal.Payment.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forest.Minimal.Payment.ConfigContext;

public sealed class PaymentEventConfiguration : EntityTypeConfiguration<PaymentEvent>
{
    public override void Configure(EntityTypeBuilder<PaymentEvent> builder)
    {
        builder.ToTable("payment_events");

        base.Configure(builder);

        builder.Property(static x => x.EventId).HasColumnName("event_id").HasMaxLength(255).IsRequired();
        builder.Property(static x => x.Type).HasColumnName("type").HasMaxLength(100).IsRequired();
        builder.Property(static x => x.Register).HasColumnName("register");

        builder.HasIndex(static x => x.EventId).IsUnique();
        builder.HasIndex(static x => x.Register);
    }
}
