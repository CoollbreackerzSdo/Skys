using Forest.Minimal.Common.ConfigContext;
using Forest.Minimal.Movies.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forest.Minimal.Movies.ConfigContext;

public sealed class MovieConfiguration : EntityEnableConfiguration<MovieModel>
{
    public override void Configure(EntityTypeBuilder<MovieModel> builder)
    {
        builder.ToTable("movies");

        base.Configure(builder);

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.State)
            .HasColumnName("state");

        builder.Property(x => x.Register)
            .HasColumnName("register");

        builder.HasIndex(x => x.Register);

        builder.OwnsOne(x => x.Detail, op =>
        {
            op.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);
            op.Property(x => x.Photo).HasColumnName("photo");
        });
    }
}