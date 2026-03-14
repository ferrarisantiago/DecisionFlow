using DecisionFlow.Api.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Meeting> Meetings => Set<Meeting>();
    public DbSet<Decision> Decisions => Set<Decision>();
    public DbSet<ActionTaskItem> ActionTasks => Set<ActionTaskItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Meeting>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(200);
            entity.Property(x => x.Agenda).HasMaxLength(2000);
            entity.Property(x => x.Location).HasMaxLength(200);

            entity.HasOne(x => x.CreatedBy)
                .WithMany(x => x.MeetingsCreated)
                .HasForeignKey(x => x.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Decision>(entity =>
        {
            entity.Property(x => x.Summary).HasMaxLength(2000);
            entity.Property(x => x.Status).HasMaxLength(80);

            entity.HasOne(x => x.Meeting)
                .WithMany(x => x.Decisions)
                .HasForeignKey(x => x.MeetingId);

            entity.HasOne(x => x.Owner)
                .WithMany(x => x.DecisionsOwned)
                .HasForeignKey(x => x.OwnerId)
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
    }
}
