using CastingStars.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Data;

/// <summary>
/// Application database context. Extends the ASP.NET Core Identity context,
/// which provides the Users, Roles and UserRoles tables.
/// </summary>
public class CastingStarsDbContext : IdentityDbContext<ApplicationUser>
{
    public CastingStarsDbContext(DbContextOptions<CastingStarsDbContext> options) : base(options) { }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Casting> Castings => Set<Casting>();
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<Audition> Auditions => Set<Audition>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity tables must be configured first.
        base.OnModelCreating(modelBuilder);

        // Applies all IEntityTypeConfiguration<T> classes (the Configurations and Seed folders).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CastingStarsDbContext).Assembly);
    }
}
