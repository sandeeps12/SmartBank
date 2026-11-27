
using Microsoft.EntityFrameworkCore;
using SmartBank.API.Models;

namespace SmartBank.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // Database Tables
    public DbSet<Customer> Customers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            // Primary Key
            entity.HasKey(x => x.Id);

            // Unique Indexes
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.MobileNumber).IsUnique();

            // Required Fields
            entity.Property(x => x.FullName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.MobileNumber)
                .HasMaxLength(15)
                .IsRequired();

            // Optional Fields
            entity.Property(x => x.Address)
                .HasMaxLength(250);

            entity.Property(x => x.City)
                .HasMaxLength(100);

            entity.Property(x => x.State)
                .HasMaxLength(100);
        });
    }
}
