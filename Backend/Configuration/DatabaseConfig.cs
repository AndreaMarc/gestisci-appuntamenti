using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Configuration;

/// <summary>
/// Configurazione del database MySQL con supporto OVH remoto
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets - Tabelle del database
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<Service> Services { get; set; } = null!;
    public DbSet<Appointment> Appointments { get; set; } = null!;
    public DbSet<AppointmentTimeSlot> AppointmentTimeSlots { get; set; } = null!;
    public DbSet<Availability> Availabilities { get; set; } = null!;
    public DbSet<Setting> Settings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurazione User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).HasMaxLength(255).IsRequired();
            entity.Property(e => e.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Role).HasMaxLength(50).HasDefaultValue("User");
        });

        // Configurazione Client
        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Clients");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email);
            entity.HasIndex(e => e.Phone);
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
        });

        // Configurazione Service
        modelBuilder.Entity<Service>(entity =>
        {
            entity.ToTable("Services");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Price).HasPrecision(10, 2);
            entity.Property(e => e.DurationMinutes).IsRequired();
            entity.Property(e => e.Color).HasMaxLength(7); // #RRGGBB
        });

        // Configurazione Appointment
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.ToTable("Appointments");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.StartDateTime);
            entity.HasIndex(e => e.Status);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.Status).HasMaxLength(50).HasDefaultValue("Scheduled");

            // Relazioni
            entity.HasOne(e => e.Client)
                .WithMany()
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Service)
                .WithMany()
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.ProposedTimeSlots)
                .WithOne(ts => ts.Appointment)
                .HasForeignKey(ts => ts.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configurazione AppointmentTimeSlot
        modelBuilder.Entity<AppointmentTimeSlot>(entity =>
        {
            entity.ToTable("AppointmentTimeSlots");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.AppointmentId);
            entity.Property(e => e.ProposedDate).IsRequired();
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
            entity.Property(e => e.Priority).HasDefaultValue(0);
            entity.Property(e => e.IsSelected).HasDefaultValue(false);
        });

        // Configurazione Availability
        modelBuilder.Entity<Availability>(entity =>
        {
            entity.ToTable("Availabilities");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DayOfWeek).IsRequired(); // 0=Domenica, 6=Sabato
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
        });

        // Configurazione Settings
        modelBuilder.Entity<Setting>(entity =>
        {
            entity.ToTable("Settings");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Key).IsUnique();
            entity.Property(e => e.Key).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Value).HasMaxLength(1000);
        });
    }
}
