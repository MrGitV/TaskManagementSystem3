using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Models;
using ApiTask = TaskManagementAPI.Models.Task;

namespace TaskManagementAPI
{
    // Represents the database context for data operations.
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Project> Projects { get; set; }
        public virtual DbSet<ApiTask> Tasks { get; set; }
        public virtual DbSet<Comment> Comments { get; set; }
        public virtual DbSet<Tag> Tags { get; set; }
        public virtual DbSet<TaskTag> TaskTags { get; set; }

        // Configures the model and relationships between entities.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Prevent cascade delete from User to Task.
            modelBuilder.Entity<ApiTask>()
                 .HasOne(t => t.AssignedToUser)
                 .WithMany(u => u.Tasks)
                 .HasForeignKey(t => t.AssignedToUserId)
                 .OnDelete(DeleteBehavior.SetNull);

            // Enable cascade delete from Project to Task.
            modelBuilder.Entity<ApiTask>()
                 .HasOne(t => t.Project)
                 .WithMany(p => p.Tasks)
                 .HasForeignKey(t => t.ProjectId)
                 .OnDelete(DeleteBehavior.Cascade);

            // Prevent cascade delete from User (Author) to Comment.
            modelBuilder.Entity<Comment>()
                 .HasOne(c => c.Author)
                 .WithMany()
                 .HasForeignKey(c => c.AuthorId)
                 .OnDelete(DeleteBehavior.SetNull);

            // Configure composite key for the TaskTag join table.
            modelBuilder.Entity<TaskTag>()
                .HasKey(tt => new { tt.TaskId, tt.TagId });

            // Configure the many-to-many relationship between Task and Tag.
            modelBuilder.Entity<TaskTag>()
                .HasOne(tt => tt.Task)
                .WithMany(t => t.TaskTags)
                .HasForeignKey(tt => tt.TaskId);

            modelBuilder.Entity<TaskTag>()
                .HasOne(tt => tt.Tag)
                .WithMany(t => t.TaskTags)
                .HasForeignKey(tt => tt.TagId);
        }
    }
}