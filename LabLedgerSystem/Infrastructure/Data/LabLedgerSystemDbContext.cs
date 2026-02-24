using LabLedgerSystem.Domain.Entities;
using LabLedgerSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabLedgerSystem.Infrastructure.Data;

public class LabLedgerSystemDbContext : DbContext
{
    public LabLedgerSystemDbContext(DbContextOptions<LabLedgerSystemDbContext> options)
        : base(options)
    {
    }

    public DbSet<Sample> Samples => Set<Sample>();
    public DbSet<StorageLocation> StorageLocations => Set<StorageLocation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Sample>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.QuantityAvailable)
                  .HasPrecision(18, 4);

            entity.HasOne(x => x.StorageLocation)
                  .WithMany(x => x.Samples)
                  .HasForeignKey(x => x.StorageLocationId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.Property(x => x.RowVersion)
                  .IsRowVersion();
        });

        modelBuilder.Entity<StorageLocation>(entity =>
        {
            entity.HasKey(x => x.Id);
        });
    }
}