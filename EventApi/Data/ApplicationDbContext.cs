using Microsoft.EntityFrameworkCore;
using Shared.Entities;

namespace EventApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Event> Events { get; set; } = null!;
    public DbSet<Participant> Participants { get; set; } = null!;
    public DbSet<Registration> Registrations { get; set; } = null!;
    public DbSet<CheckIn> CheckIns { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Event
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Events_EndTimeAfterStartTime", "\"EndTime\" > \"StartTime\"");
                t.HasCheckConstraint("CK_Events_CapacityPositive", "\"Capacity\" > 0");
            });
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Description).HasMaxLength(1024);
            entity.Property(e => e.Location).IsRequired().HasMaxLength(256);
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
            entity.Property(e => e.Capacity).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.HasIndex(e => e.StartTime).HasDatabaseName("IX_Events_StartTime");
        });

        // Participant
        modelBuilder.Entity<Participant>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Participants_Email",
                "\"Email\" ~* '^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$'"));
            entity.Property(p => p.FullName).IsRequired().HasMaxLength(256);
            entity.Property(p => p.Email).IsRequired().HasMaxLength(256);
            entity.Property(p => p.Phone).HasMaxLength(64);
            entity.Property(p => p.CreatedAt).IsRequired();
            entity.HasIndex(p => p.Email).IsUnique().HasDatabaseName("IX_Participants_Email_Unique");
        });

        // Registration
        modelBuilder.Entity<Registration>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.RegistrationCode).IsRequired().HasMaxLength(64);
            entity.Property(r => r.RegisteredAt).IsRequired();
            entity.Property(r => r.Status).IsRequired().HasConversion<string>();

            entity.HasIndex(r => r.RegistrationCode).IsUnique().HasDatabaseName("IX_Registrations_RegistrationCode_Unique");
            entity.HasIndex(r => new { r.EventId, r.ParticipantId }).IsUnique().HasDatabaseName("IX_Registrations_EventParticipant_Unique");
            entity.HasIndex(r => r.EventId).HasDatabaseName("IX_Registrations_EventId");
            entity.HasIndex(r => r.ParticipantId).HasDatabaseName("IX_Registrations_ParticipantId");

            entity.HasOne(r => r.Event)
                .WithMany(e => e.Registrations)
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.Participant)
                .WithMany(p => p.Registrations)
                .HasForeignKey(r => r.ParticipantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.CheckIn)
                .WithOne(c => c.Registration)
                .HasForeignKey<CheckIn>(c => c.RegistrationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // CheckIn
        modelBuilder.Entity<CheckIn>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.CheckInTime).IsRequired();
            entity.Property(c => c.CheckInStatus).IsRequired().HasConversion<string>();
            entity.HasIndex(c => c.RegistrationId).IsUnique().HasDatabaseName("IX_CheckIns_RegistrationId_Unique");
            entity.HasIndex(c => c.CheckInTime).HasDatabaseName("IX_CheckIns_CheckInTime");
        });

        // AuditLog
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.EventType).IsRequired().HasMaxLength(128);
            entity.Property(a => a.Payload).IsRequired();
            entity.Property(a => a.CreatedAt).IsRequired();
            entity.HasIndex(a => a.EventId).HasDatabaseName("IX_AuditLogs_EventId");
            entity.HasIndex(a => a.EventType).HasDatabaseName("IX_AuditLogs_EventType");
            entity.HasIndex(a => a.CreatedAt).HasDatabaseName("IX_AuditLogs_CreatedAt");
        });
    }
}