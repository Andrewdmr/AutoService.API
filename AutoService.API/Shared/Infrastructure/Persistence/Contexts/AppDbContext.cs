using AutoService.API.CustomerManagement.Domain.Model.Aggregates;
using AutoService.API.CustomerManagement.Domain.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoService.API.Shared.Infrastructure.Persistence.Contexts;

public class AppDbContext : DbContext
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- CONTEXTO: CUSTOMER MANAGEMENT ---
        
        // Mapeo de la tabla Customers
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).ValueGeneratedOnAdd();
            entity.Property(c => c.WorkshopId).IsRequired().HasMaxLength(50);
            entity.Property(c => c.FullName).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Dni).IsRequired().HasMaxLength(8);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Phone).HasMaxLength(20);

            // Relación de 1 Cliente a Muchos Vehículos
            entity.HasMany(c => c.Vehicles)
                  .WithOne()
                  .HasForeignKey(v => v.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade); // Si se elimina el cliente, se borran sus autos
        });

        // Mapeo de la tabla Vehicles
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.ToTable("vehicles");
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Id).ValueGeneratedOnAdd();
            entity.Property(v => v.WorkshopId).IsRequired().HasMaxLength(50);
            entity.Property(v => v.Plate).IsRequired().HasMaxLength(15);
            entity.Property(v => v.Brand).IsRequired().HasMaxLength(50);
            entity.Property(v => v.Model).IsRequired().HasMaxLength(50);
            entity.Property(v => v.Year).HasMaxLength(4);
            entity.Property(v => v.Color).HasMaxLength(30);
            entity.Property(v => v.Status).IsRequired().HasMaxLength(50);
            entity.Property(v => v.Image).HasMaxLength(500);
        });
    }
}