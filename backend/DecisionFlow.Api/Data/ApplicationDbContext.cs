using DecisionFlow.Api.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Meeting> Meetings => Set<Meeting>();
    public DbSet<MeetingParticipant> MeetingParticipants => Set<MeetingParticipant>();
    public DbSet<Decision> Decisions => Set<Decision>();
    public DbSet<DecisionComment> DecisionComments => Set<DecisionComment>();
    public DbSet<DecisionHistory> DecisionHistory => Set<DecisionHistory>();
    public DbSet<NotificationItem> Notifications => Set<NotificationItem>();
    public DbSet<ActionTaskItem> ActionTasks => Set<ActionTaskItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FullName).HasMaxLength(160);
            entity.Property(x => x.IsActive).HasDefaultValue(true);
        });

        builder.Entity<Meeting>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(200);
            entity.Property(x => x.Description).HasMaxLength(2000);

            entity.HasOne(x => x.Organizer)
                .WithMany(x => x.MeetingsOrganized)
                .HasForeignKey(x => x.OrganizerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<MeetingParticipant>(entity =>
        {
            entity.HasIndex(x => new { x.MeetingId, x.UserId }).IsUnique();

            entity.HasOne(x => x.Meeting)
                .WithMany(x => x.Participants)
                .HasForeignKey(x => x.MeetingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.User)
                .WithMany(x => x.MeetingParticipations)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Decision>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(200);
            entity.Property(x => x.Description).HasMaxLength(2000);
            entity.Property(x => x.Priority).HasConversion<string>().HasMaxLength(40);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
            entity.Property(x => x.ImpactLevel).HasConversion<string>().HasMaxLength(40);

            entity.HasOne(x => x.Meeting)
                .WithMany(x => x.Decisions)
                .HasForeignKey(x => x.MeetingId);

            entity.HasOne(x => x.Owner)
                .WithMany(x => x.DecisionsOwned)
                .HasForeignKey(x => x.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DecisionComment>(entity =>
        {
            entity.Property(x => x.Comment).HasMaxLength(4000);

            entity.HasOne(x => x.Decision)
                .WithMany(x => x.Comments)
                .HasForeignKey(x => x.DecisionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DecisionHistory>(entity =>
        {
            entity.Property(x => x.FieldChanged).HasMaxLength(120);
            entity.Property(x => x.OldValue).HasMaxLength(500);
            entity.Property(x => x.NewValue).HasMaxLength(500);

            entity.HasOne(x => x.Decision)
                .WithMany(x => x.HistoryEntries)
                .HasForeignKey(x => x.DecisionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.ChangedByUser)
                .WithMany()
                .HasForeignKey(x => x.ChangedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ActionTaskItem>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(300);
            entity.Property(x => x.Status).HasMaxLength(80);

            entity.HasOne(x => x.Decision)
                .WithMany(x => x.Tasks)
                .HasForeignKey(x => x.DecisionId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.AssignedTo)
                .WithMany(x => x.AssignedTasks)
                .HasForeignKey(x => x.AssignedToId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<NotificationItem>(entity =>
        {
            entity.Property(x => x.Type).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Title).HasMaxLength(200);
            entity.Property(x => x.Message).HasMaxLength(1000);

            entity.HasOne(x => x.User)
                .WithMany(x => x.Notifications)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Decision)
                .WithMany(x => x.Notifications)
                .HasForeignKey(x => x.DecisionId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
