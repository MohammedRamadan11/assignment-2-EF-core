using EFCoreDemo.Configurations;
using EFCoreDemo.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace EFCoreDemo;
public class ITIDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=.;Database=EFCoreDemo; Trusted_Connection = true; TrustServerCertificate = true");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.ApplyConfiguration(new InstructorCourseConfig());

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Instructor> instructors { get; set; }
    public DbSet<Department> departments { get; set; }
    public DbSet<Course> courses { get; set; }
    public DbSet<Student> students { get; set; }
    public DbSet<Topic> Topics { get; set; }
     
}
