using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Project>(e =>
        {
            e.HasIndex(p => p.Name).IsUnique();
            e.Property(p => p.Name).HasMaxLength(100).IsRequired();
            e.Property(p => p.Description).HasMaxLength(300);
        });

        mb.Entity<TaskItem>(e =>
        {
            e.Property(t => t.Title).HasMaxLength(150).IsRequired();
            e.Property(t => t.Description).HasMaxLength(1000);
            e.Property(t => t.Priority).HasConversion<string>();
            e.Property(t => t.Status).HasConversion<string>();
            e.HasOne(t => t.Project)
             .WithMany(p => p.Tasks)
             .HasForeignKey(t => t.ProjectId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<Comment>(e =>
        {
            e.Property(c => c.Author).HasMaxLength(50).IsRequired();
            e.Property(c => c.Body).HasMaxLength(500).IsRequired();
            e.HasOne(c => c.Task)
             .WithMany(t => t.Comments)
             .HasForeignKey(c => c.TaskId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity is Project p) p.CreatedAt = now;
                if (entry.Entity is TaskItem t) { t.CreatedAt = now; t.UpdatedAt = now; }
                if (entry.Entity is Comment c) c.CreatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                if (entry.Entity is TaskItem t) t.UpdatedAt = now;
            }
        }
        return await base.SaveChangesAsync(ct);
    }
}
