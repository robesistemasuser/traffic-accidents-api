using Microsoft.EntityFrameworkCore;
using TrafficAccidents.Infrastructure.Persistence.Entities;

namespace TrafficAccidents.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  public DbSet<AccidentEntity> Accidents => Set<AccidentEntity>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    base.OnModelCreating(modelBuilder);
  }
}
