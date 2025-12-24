using Microsoft.EntityFrameworkCore;
using MyMvcApp.Models;
namespace MyMvcApp.Models.Data;
public class PortalDbContext:DbContext
{
    public PortalDbContext(DbContextOptions<PortalDbContext> options):base(options)
    {

    }
    public DbSet<StudentInformation> StudentInformation { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<StudentInformation>().Property(s => s.FirstName).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<StudentInformation>().Property(s => s.LastName).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<StudentInformation>().Property(s => s.Age).IsRequired();
        modelBuilder.Entity<StudentInformation>().Property(s => s.Email).IsRequired();
        modelBuilder.Entity<StudentInformation>().Property(s => s.DOB).IsRequired();
        modelBuilder.Entity<StudentInformation>().Property(s => s.CNIC).IsRequired();
        modelBuilder.Entity<StudentInformation>().Property(s => s.Address).IsRequired();
        modelBuilder.Entity<StudentInformation>().Property(s => s.addmissionDate).IsRequired();


    }
}