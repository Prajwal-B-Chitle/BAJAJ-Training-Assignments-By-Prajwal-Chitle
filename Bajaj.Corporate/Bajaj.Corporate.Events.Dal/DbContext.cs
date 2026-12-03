using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Dal;

public class DbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public DbContext()
    {
    }

    public DbContext(DbContextOptions<DbContext> options)
        : base(options)
    {
    }

    // Existing Tables
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }

    // New Tables
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<EventCategory> EventCategories { get; set; }
    public DbSet<Venue> Venues { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<EventSession> EventSessions { get; set; }
    public DbSet<EventRegistration> EventRegistrations { get; set; }
    public DbSet<EventFeedback> EventFeedbacks { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server = PRAJWALASUS\\SQLEXPRESS;Database = EventsDbContext;Integrated Security = true;Encrypt = true; Trust Server Certificate=True");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Existing Role and User Relationship
        modelBuilder.Entity<Role>()
            .HasMany(r => r.Users)
            .WithOne(u => u.Role)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);


        // Organization - Department (One-to-Many)
        modelBuilder.Entity<Organization>()
            .HasMany(o => o.Departments)
            .WithOne(d => d.Organization)
            .HasForeignKey(d => d.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Organization - Employee (One-to-Many)
        modelBuilder.Entity<Organization>()
            .HasMany(o => o.Employees)
            .WithOne(e => e.Organization)
            .HasForeignKey(e => e.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Department - Employee (One-to-Many)
        modelBuilder.Entity<Department>()
            .HasMany(d => d.Employees)
            .WithOne(e => e.Department)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Organization - EventCategory (One-to-Many)
        modelBuilder.Entity<Organization>()
            .HasMany(o => o.EventCategories)
            .WithOne(c => c.Organization)
            .HasForeignKey(c => c.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Organization - Venue (One-to-Many)
        modelBuilder.Entity<Organization>()
            .HasMany(o => o.Venues)
            .WithOne(v => v.Organization)
            .HasForeignKey(v => v.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Organization - Event (One-to-Many)
        modelBuilder.Entity<Organization>()
            .HasMany(o => o.Events)
            .WithOne(e => e.Organization)
            .HasForeignKey(e => e.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        // EventCategory - Event (One-to-Many)
        modelBuilder.Entity<EventCategory>()
            .HasMany(c => c.Events)
            .WithOne(e => e.Category)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Venue - Event (One-to-Many)
        modelBuilder.Entity<Venue>()
            .HasMany(v => v.Events)
            .WithOne(e => e.Venue)
            .HasForeignKey(e => e.VenueId)
            .OnDelete(DeleteBehavior.Restrict);

        // Employee - Event (Organizer) (One-to-Many)
        modelBuilder.Entity<Employee>()
            .HasMany(e => e.OrganizedEvents)
            .WithOne(e => e.Organizer)
            .HasForeignKey(e => e.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Event - EventSession (One-to-Many)
        modelBuilder.Entity<Event>()
            .HasMany(e => e.EventSessions)
            .WithOne(s => s.Event)
            .HasForeignKey(s => s.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Event - EventRegistration (One-to-Many)
        modelBuilder.Entity<Event>()
            .HasMany(e => e.EventRegistrations)
            .WithOne(r => r.Event)
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Employee - EventRegistration (One-to-Many)
        modelBuilder.Entity<Employee>()
            .HasMany(e => e.EventRegistrations)
            .WithOne(r => r.Employee)
            .HasForeignKey(r => r.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Event - EventFeedback (One-to-Many)
        modelBuilder.Entity<Event>()
            .HasMany(e => e.EventFeedbacks)
            .WithOne(f => f.Event)
            .HasForeignKey(f => f.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Employee - EventFeedback (One-to-Many)
        modelBuilder.Entity<Employee>()
            .HasMany(e => e.EventFeedbacks)
            .WithOne(f => f.Employee)
            .HasForeignKey(f => f.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // User - Employee (One-to-One)
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.User)
            .WithOne(u => u.Employee)
            .HasForeignKey<Employee>(e => e.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Organization - Unique Domain
        modelBuilder.Entity<Organization>()
            .HasIndex(o => o.Domain)
            .IsUnique();

        // Employee - Unique Employee Code
        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.EmployeeCode)
            .IsUnique();

        // Employee - Unique Email
        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Email)
            .IsUnique();

        // EventRegistration - Unique QR Code Token
        modelBuilder.Entity<EventRegistration>()
            .HasIndex(r => r.QrCodeToken)
            .IsUnique();
    }
}