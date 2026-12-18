using Forest.Minimal.Account.ConfigContext;
using Forest.Minimal.Account.Models;
using Forest.Minimal.Movies.ConfigContext;
using Forest.Minimal.Movies.Models;
using Forest.Minimal.Payment.ConfigContext;
using Forest.Minimal.Payment.Models;

namespace Forest.Minimal;

public sealed class ForestContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new TokenConfiguration());
        modelBuilder.ApplyConfiguration(new MovieConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentsConfiguration());
        modelBuilder.ApplyConfiguration(new ProductsPurchaseConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentEventConfiguration());
    }
    public DbSet<UserModel> Users { get; init; }
    public DbSet<TokenModel> Tokens { get; init; }
    public DbSet<MovieModel> Movies { get; init; }
    public DbSet<Product> Products { get; init; }
    public DbSet<Payments> Payments { get; init; }
    public DbSet<Purchase> Purchases { get; init; }
    public DbSet<PaymentEvent> PaymentEvents { get; init; }
}
