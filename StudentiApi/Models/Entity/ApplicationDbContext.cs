using Microsoft.EntityFrameworkCore;

namespace StudentiApi.Models.Entity
{
    public class ApplicationDbContext:DbContext
    {
    public DbSet<Student> Student { get; set; }
    public DbSet<StudentProfile> StudentProfile { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
    }
}
