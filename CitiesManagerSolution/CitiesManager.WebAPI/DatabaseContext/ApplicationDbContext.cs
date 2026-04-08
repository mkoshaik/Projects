using CitiesManager.WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CitiesManager.WebAPI.DatabaseContext
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public ApplicationDbContext()
        {
        }

        public virtual DbSet<City> Cities { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<City>().HasData(new City { CiytId = Guid.Parse("631C31BE-1BD9-41D6-9423-D84F59D717DB"), CityName = "Cairo" });
            modelBuilder.Entity<City>().HasData(new City { CiytId = Guid.Parse("7BFA5EB5-FFCF-43FA-84B8-2EAFE379FD67"), CityName = "Giza" });
        }
    }
}
