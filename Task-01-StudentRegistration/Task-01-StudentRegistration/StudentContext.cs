using Microsoft.EntityFrameworkCore;
namespace Task_01_StudentRegistration
{
    public class StudentContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        private const string DataSource = @"Server=localhost\SQLEXPRESS;Database=StudentRegistrationDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(DataSource);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasIndex(s => s.Email).IsUnique();
        }
    }
}