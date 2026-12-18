using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forest.Minimal.Common.ConfigContext;

public abstract class EntityEnableConfiguration<T> : EntityTypeConfiguration<T>
    where T : class, IEnable, IEntity<EntityId>
{
    public override void Configure(EntityTypeBuilder<T> builder)
    {
        base.Configure(builder);

        builder.HasQueryFilter(static x => x.IsEnable);

        builder.Property(x => x.IsEnable).HasColumnName("enable");
    }
}