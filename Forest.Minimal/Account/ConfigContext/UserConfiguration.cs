using Forest.Minimal.Account.Models;
using Forest.Minimal.Common.ConfigContext;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forest.Minimal.Account.ConfigContext;

public sealed class UserConfiguration : EntityTypeConfiguration<UserModel>
{
    public override void Configure(EntityTypeBuilder<UserModel> builder)
    {
        builder.ToTable("users");

        builder.HasQueryFilter(static x => x.IsEnable);

        base.Configure(builder);

        builder.HasIndex(static x => x.UserName)
            .IsUnique();

        builder.Property(static user => user.UserName)
            .HasColumnName("user_name")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(static x => x.Register);

        builder.Property(static user => user.Register)
            .HasColumnName("register");

        builder.Property(static user => user.IsEnable)
            .HasColumnName("is_enable");

        builder.OwnsOne(static user => user.Details, static details =>
        {
            details.ToTable("user_details");

            details.Property(static x => x.BannerId)
                .HasColumnName("banner_id");

            details.Property(static x => x.PhotoId)
            .HasColumnName("photo_id");

            details.Property(static x => x.FirstName)
            .HasColumnName("first_name");

            details.Property(static x => x.LastName)
            .HasColumnName("last_name");
        });

        builder.OwnsOne(static user => user.Security, static security =>
        {
            security.HasIndex(static x => x.Email)
                .IsUnique();

            security.Property(static value => value.Email)
                .HasColumnName("email");

            security.Property(static value => value.Password)
                .HasColumnName("password");

            security.Property(static x => x.Role)
                .HasColumnName("role");
        });

        builder.HasMany(static x => x.Tokens)
            .WithOne()
            .HasForeignKey(static x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(static x => x.Purchases)
            .WithOne()
            .HasForeignKey(static x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(static x => x.Payments)
            .WithOne()
            .HasForeignKey(static x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}