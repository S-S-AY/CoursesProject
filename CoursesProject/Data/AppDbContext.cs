
using Microsoft.EntityFrameworkCore;
using CoursesProject.Models;

namespace CoursesProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }



    }
}
