using Microsoft.EntityFrameworkCore;
using RentalMoto.Models;

namespace RentalMoto.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<RentalRequest> RentalRequests => Set<RentalRequest>();
    public DbSet<RentalContract> RentalContracts => Set<RentalContract>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<Vehicle>()
            .HasIndex(v => v.LicensePlate)
            .IsUnique();

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.IdCardNo)
            .IsUnique();

        modelBuilder.Entity<RentalRequest>()
            .HasOne(r => r.Customer)
            .WithMany()
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RentalRequest>()
            .HasOne(r => r.Vehicle)
            .WithMany()
            .HasForeignKey(r => r.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RentalContract>()
            .HasOne(c => c.Request)
            .WithMany()
            .HasForeignKey(c => c.RequestId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RentalContract>()
            .HasOne(c => c.Customer)
            .WithMany()
            .HasForeignKey(c => c.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RentalContract>()
            .HasOne(c => c.Vehicle)
            .WithMany()
            .HasForeignKey(c => c.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RentalContract>()
            .HasOne(c => c.Staff)
            .WithMany()
            .HasForeignKey(c => c.StaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Contract)
            .WithMany()
            .HasForeignKey(p => p.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Feedback>()
            .HasOne(f => f.Contract)
            .WithMany()
            .HasForeignKey(f => f.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        // Luu enum duoi dang chuoi de de doc trong CSDL (thay vi so nguyen)
        modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<Vehicle>().Property(v => v.Status).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<RentalRequest>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<RentalRequest>().Property(r => r.RentalType).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<RentalContract>().Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<RentalContract>().Property(c => c.RentalType).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<RentalContract>().Property(c => c.PostReturnVehicleStatus).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<Payment>().Property(p => p.PaymentType).HasConversion<string>().HasMaxLength(20);
    }
}
