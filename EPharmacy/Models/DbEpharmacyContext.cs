using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EPharmacy.Models;

public partial class DbEpharmacyContext : DbContext
{
    public DbEpharmacyContext()
    {
    }

    public DbEpharmacyContext(DbContextOptions<DbEpharmacyContext> options)
        : base(options)
    {
    }
    public virtual DbSet<Physician> Physicians { get; set; }
    public virtual DbSet<Category> Categories { get; set; }
    public virtual DbSet<Company> Companies { get; set; }
    public virtual DbSet<Medicine> Medicines { get; set; }
    public virtual DbSet<Payment> Payments { get; set; }
    public virtual DbSet<Order> Orders { get; set; }
    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<Prescription> Prescriptions { get; set; }
    public virtual DbSet<User>Users { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Physician>(entity =>
        {
            entity.HasKey(e => e.PhysicianId).HasName("PK__Physicia__DFF5D293A2C48AB6");

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.AvailabilitySchedule).HasMaxLength(255);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Qualifications).HasMaxLength(255);
            entity.Property(e => e.Specialization).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
