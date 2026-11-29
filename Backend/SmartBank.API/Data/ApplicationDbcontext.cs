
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
    public DbSet<ApplicationUser> ApplicationUsers { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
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
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.Email)
                .IsUnique();

            entity.HasIndex(x => x.UserName)
                .IsUnique();

            entity.HasIndex(x => x.CustomerId)
                .IsUnique()
                .HasFilter("[CustomerId] IS NOT NULL");

            entity.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });


        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.TokenHash)
                .IsUnique();

            entity.HasIndex(x => x.UserId);

            entity.Property(x => x.TokenHash)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

    }
}
