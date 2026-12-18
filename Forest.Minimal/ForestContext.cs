using Forest.Minimal.Account.ConfigContext;
using Forest.Minimal.Account.Models;
using Forest.Minimal.Movies.ConfigContext;
using Forest.Minimal.Movies.Models;

namespace Forest.Minimal;

public sealed class ForestContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new TokenConfiguration());
        modelBuilder.ApplyConfiguration(new MovieConfiguration());
    }
    public DbSet<UserModel> Users { get; init; }
    public DbSet<TokenModel> Tokens { get; init; }
    public DbSet<MovieModel> Movies { get; init; }
}
