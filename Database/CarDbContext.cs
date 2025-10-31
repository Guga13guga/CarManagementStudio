using CarManagementStudio.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagementStudio.Database;

public class CarDbContext:DbContext
{

    public CarDbContext():base()
    {
        
    }

    public DbSet<CarModel> Cars { get; set; }

    public DbSet<ContactInfo> ContactInfos { get; set; }

    public DbSet<Person> Persons { get; set; }

    public DbSet<IdCard> IdCards { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
       optionsBuilder.UseSqlServer("Server=DESKTOP-2DB9EPL\\SQLEXPRESS;Database=CarManagementDb;Trusted_Connection=True;TrustServerCertificate=true");
    }
}
