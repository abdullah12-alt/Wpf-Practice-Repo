using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(e =>
            {
                e.Property(c => c.Name).IsRequired().HasMaxLength(100);
                e.Property(c => c.Code).IsRequired().HasMaxLength(10);
                e.HasIndex(c => c.Code).IsUnique();
                e.HasIndex(c => c.Name).IsUnique();
            });
            modelBuilder.Entity<Student>(e =>
            {
                e.Property(s => s.FirstName).IsRequired().HasMaxLength(50);
                e.Property(s => s.LastName).IsRequired().HasMaxLength(50);
                e.Property(s => s.Email).IsRequired().HasMaxLength(100);
                e.Property(s => s.Phone).IsRequired().HasMaxLength(15);
                e.Property(s => s.Gender).IsRequired().HasMaxLength(10);
                e.Property(s => s.Address).IsRequired().HasMaxLength(200);
                e.Property(s => s.EnrollmentDate).IsRequired().HasColumnType("datetime2");
                e.Property(s => s.IsActive).IsRequired();
                e.HasIndex(s => s.Email).IsUnique();
                e.HasOne(s => s.Course)
                    .WithMany(c => c.Students)
                    .HasForeignKey(s => s.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
