using Microsoft.EntityFrameworkCore;
using TamaLife.Data.Entities;

namespace TamaLife.Data;

/// <summary>
/// Контекст бази даних — головний клас Entity Framework Core.
/// Використовує SQLite — база зберігається у файлі tamalife.db
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<OwnerEntity> Owners => Set<OwnerEntity>();
    public DbSet<PetEntity> Pets => Set<PetEntity>();
    public DbSet<InventoryItemEntity> InventoryItems => Set<InventoryItemEntity>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OwnerEntity>(entity =>
        {
            entity.HasIndex(o => o.Name);
            entity.HasMany(o => o.Pets)
                  .WithOne(p => p.Owner)
                  .HasForeignKey(p => p.OwnerId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(o => o.InventoryItems)
                  .WithOne(i => i.Owner)
                  .HasForeignKey(i => i.OwnerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PetEntity>(entity =>
        {
            entity.HasIndex(p => p.OwnerId);
            entity.Property(p => p.IsAlive).HasDefaultValue(true);
        });

        modelBuilder.Entity<InventoryItemEntity>(entity =>
        {
            entity.HasIndex(i => i.OwnerId);
            entity.Property(i => i.Count).HasDefaultValue(1);
        });
    }
}
