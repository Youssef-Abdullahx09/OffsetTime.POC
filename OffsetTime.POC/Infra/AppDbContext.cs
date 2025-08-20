using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace OffsetTime.POC.Infra;

public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options) :  DbContext(options)
{
    public DbSet<Domain.A> As => Set<Domain.A>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.HasDefaultSchema("Default");
    }
}