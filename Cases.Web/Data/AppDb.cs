using Cases.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Cases.Web.Data;

public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<Case> Cases => Set<Case>();

    public DbSet<Detective> Detectives => Set<Detective>();

    public DbSet<Suspect> Suspects => Set<Suspect>();

    public DbSet<Evidence> Evidence => Set<Evidence>();

    public DbSet<Witness> Witnesses => Set<Witness>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Case>()
            .HasOne(c => c.Detective)
            .WithMany(d => d.Cases)
            .HasForeignKey(c => c.DetectiveId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<Case>().Property(c => c.Status).HasConversion<string>();
    }
}
