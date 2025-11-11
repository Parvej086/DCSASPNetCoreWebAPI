using Microsoft.EntityFrameworkCore;
using ExamManagementAPI.Models;

namespace ExamManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Form> Forms { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Submissions -> Users
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.User)
                .WithMany(u => u.Submissions)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Submissions -> Forms
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.Form)
                .WithMany() // ignore Form.Submissions for FK
                .HasForeignKey(s => s.FormId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payments -> Submissions
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Submission)
                .WithMany(s => s.Payments)
                .HasForeignKey(p => p.SubmissionId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
