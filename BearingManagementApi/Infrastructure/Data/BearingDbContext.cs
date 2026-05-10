using BearingManagementApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BearingManagementApi.Infrastructure.Data;

public class BearingDbContext(DbContextOptions<BearingDbContext> options) : DbContext(options)
{
    public DbSet<Bearing> Bearings => Set<Bearing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bearing>(entity =>
        {
            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.Type)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.Manufacturer)
                .HasMaxLength(100);

            entity.Property(x => x.Size)
                .HasMaxLength(50);
        });
    }
}