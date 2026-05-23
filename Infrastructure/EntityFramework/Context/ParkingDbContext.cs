using AppCore.Identity;
using AppCore.Models;
using AppCore.Models.Enums;
using Infrastructure.EntityFramework.Entities;
using Infrastructure.Security;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Context;

public class ParkingDbContext : IdentityDbContext<AppUser, AppRole, string>
{
    public DbSet<ParkingGate> Gates => Set<ParkingGate>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<ParkingSession> Sessions => Set<ParkingSession>();
    public DbSet<ParkingTariff> Tariffs => Set<ParkingTariff>();
    public DbSet<CameraCapture> CameraCaptures => Set<CameraCapture>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public ParkingDbContext() { }

    public ParkingDbContext(DbContextOptions<ParkingDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=parking.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Identity
        builder.Entity<AppUser>(entity =>
        {
            entity.Property(u => u.FirstName).HasMaxLength(100);
            entity.Property(u => u.LastName).HasMaxLength(100);
            entity.Property(u => u.FullName).HasMaxLength(200);
            entity.Property(u => u.Department).HasMaxLength(100);
            entity.Property(u => u.Status).HasConversion<string>();
            entity.HasIndex(u => u.Email).IsUnique();
        });

        builder.Entity<AppRole>(entity =>
        {
            entity.Property(r => r.Name).HasMaxLength(50);
            entity.Property(r => r.Description).HasMaxLength(200);
        });

        // Vehicle
        builder.Entity<Vehicle>(entity =>
        {
            entity.Property(v => v.LicensePlate).HasMaxLength(10).IsRequired();
            entity.Property(v => v.Brand).HasMaxLength(50).IsRequired();
            entity.Property(v => v.Color).HasMaxLength(30).IsRequired();
            entity.HasIndex(v => v.LicensePlate).IsUnique();
        });

        // ParkingGate
        builder.Entity<ParkingGate>(entity =>
        {
            entity.Property(g => g.Name).HasMaxLength(20).IsRequired();
            entity.Property(g => g.Location).HasMaxLength(50).IsRequired();
            entity.Property(g => g.Type).HasConversion<string>().HasMaxLength(10);
            entity.HasIndex(g => g.Name).IsUnique();
            entity.HasMany(g => g.CameraCaptures)
                .WithOne()
                .HasForeignKey(c => c.ParkingGateId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // CameraCapture
        builder.Entity<CameraCapture>(entity =>
        {
            entity.Property(c => c.LicensePlate).HasMaxLength(10).IsRequired();
            entity.Property(c => c.DetectedBrand).HasMaxLength(50).IsRequired();
            entity.Property(c => c.DetectedColor).HasMaxLength(30).IsRequired();
            entity.Property(c => c.GateName).HasMaxLength(20).IsRequired();
            entity.Property(c => c.ImagePath).HasMaxLength(500);
            entity.Property(c => c.Type).HasConversion<string>().HasMaxLength(10);
        });

        // ParkingSession
        builder.Entity<ParkingSession>(entity =>
        {
            entity.Property(s => s.GateName).HasMaxLength(20).IsRequired();
            entity.Property(s => s.ParkingFee).HasColumnType("decimal(10,2)");
            entity.HasOne(s => s.Vehicle)
                .WithMany(v => v.ParkingSessions)
                .HasForeignKey(s => s.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ParkingTariff
        builder.Entity<ParkingTariff>(entity =>
        {
            entity.Property(t => t.Name).HasMaxLength(50).IsRequired();
            entity.Property(t => t.HourlyRate).HasColumnType("decimal(10,2)");
            entity.Property(t => t.DailyMaxRate).HasColumnType("decimal(10,2)");
        });

        // RefreshToken
        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Token).HasMaxLength(200).IsRequired();
            entity.Property(t => t.UserId).IsRequired();
            entity.HasIndex(t => t.Token);
            entity.HasIndex(t => t.UserId);
        });

        // Seed data — fixed GUIDs (lab 3 + lab 6 wytyczne)
        var entryGateId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var exitGateId  = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var tariffId    = Guid.Parse("33333333-3333-3333-3333-333333333333");

        builder.Entity<ParkingGate>().HasData(
            new
            {
                Id = entryGateId,
                Name = "Entry Gate",
                Type = GateType.Entry,
                Location = "Main Gate",
                IsOperational = true,
                CreatedByUserId = (string?)null
            },
            new
            {
                Id = exitGateId,
                Name = "Exit Gate",
                Type = GateType.Exit,
                Location = "Main Gate",
                IsOperational = true,
                CreatedByUserId = (string?)null
            }
        );

        builder.Entity<ParkingTariff>().HasData(
            new
            {
                Id = tariffId,
                Name = "Standardowa",
                FreeParkingDuration = TimeSpan.FromMinutes(15),
                HourlyRate = 5.00m,
                DailyMaxRate = 50.00m,
                IsActive = true
            }
        );
    }
}
