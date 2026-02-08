using AITaskManager.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace AITaskManager.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
	public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(2000);

            entity.Property(e => e.AssignedTo)
                .HasMaxLength(100);

            entity.Property(e => e.Category)
                .HasMaxLength(50);

            entity.Property(e => e.RawInput)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.IsCompleted)
                .HasDefaultValue(false);
        });
    }
}
