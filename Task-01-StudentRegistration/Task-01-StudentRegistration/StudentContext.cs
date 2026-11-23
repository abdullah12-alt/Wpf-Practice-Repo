using Microsoft.EntityFrameworkCore;
namespace Task_01_StudentRegistration
{
    public class StudentContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=students.db");
        }
    }
}