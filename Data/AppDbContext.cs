using PJATK_APBD_Cw7_s33742.Models;

namespace PJATK_APBD_Cw7_s33742.Data;

using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<PC> PCs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PC>().HasKey(e => e.Id);
        modelBuilder.Entity<PC>().Property(e => e.Name).HasMaxLength(50).IsRequired();
        modelBuilder.Entity<PC>().Property(e => e.Weight).HasColumnType("float(5)");
        modelBuilder.Entity<Component>().HasKey(e => e.Code);
        modelBuilder.Entity<Component>().Property(e => e.Code).HasMaxLength(10).IsFixedLength();
        modelBuilder.Entity<Component>().Property(e => e.Name).HasMaxLength(300).IsRequired();
        modelBuilder.Entity<PCComponent>().HasKey(e => new { e.PCId, e.ComponentCode });
        modelBuilder.Entity<PC>().HasData(
            new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = DateTime.Parse("2026-05-08T09:00:00"), Stock = 5 },
            new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = DateTime.Parse("2026-04-15T13:30:00"), Stock = 12 },
            new PC { Id = 3, Name = "Home Media Center", Weight = 6.0f, Warranty = 12, CreatedAt = DateTime.Now, Stock = 8 }
        );
    }
}