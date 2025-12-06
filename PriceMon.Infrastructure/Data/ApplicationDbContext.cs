using Microsoft.EntityFrameworkCore;
using PriceMon.Core.Entities;

namespace PriceMon.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Store> Stores { get; set; }
    public DbSet<PriceRecord> PriceRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PriceRecord>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");
    }
}
