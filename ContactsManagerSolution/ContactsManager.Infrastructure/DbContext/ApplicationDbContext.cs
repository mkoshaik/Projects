using System;
using ContactsManager.Core.Domain.IdentityEntities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Entities
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }
        public virtual DbSet<Person> Persons { get; set; }
        public virtual DbSet<Country> Countries { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //this statement to call the parent class method
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>().ToTable("Countries");
            modelBuilder.Entity<Person>().ToTable("Persons");

            //Seed data to countries

            string countriesJson = System.IO.File.ReadAllText("countries.json");
            List<Country> countries = System.Text.Json.JsonSerializer.Deserialize<List<Country>>(countriesJson);

            foreach (Country country in countries)
            {
                modelBuilder.Entity<Country>().HasData(country);

            }
            //Seed data to persons

            string personsJson = System.IO.File.ReadAllText("persons.json");
            List<Person> persons = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(personsJson);

            foreach (Person person in persons)
            {
                modelBuilder.Entity<Person>().HasData(person);

            }

            //Fluent api
            //using modelbuilder parameter
            modelBuilder.Entity<Person>().Property(temp => temp.TIN)
                .HasColumnName("TaxIdNumber")
                .HasColumnType("varchar(8)")
                .HasDefaultValue("ABC12345");

            modelBuilder.Entity<Person>()
    .ToTable(t => t.HasCheckConstraint("CK_Person_TIN", "len([TaxIdNumber]) = 8"));

            //table relations
            //in general not required
            //modelBuilder.Entity<Person>(entity =>
            //{
            //    entity.HasOne<Country>(c => c.Country)
            //    .WithMany(p => p.Persons)
            //    .HasForeignKey(p => p.CountryID);
            //});
        }

        
        

            //calling the stored procedure

            public List<Person> sp_GetAllPersons()
            {
              return Persons.FromSqlRaw("EXECUTE [dbo].[GetAllPersons]").ToList();
            }

        //returning the number of raws affected 

        public int sp_InsertPerson(Person person)
        {
            //creating an array of sql parameter type
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PersonID", person.PersonID),
                new SqlParameter("@PersonName", person.PersonName),
                new SqlParameter("@DateOfBirth", person.DateOfBirth),
                new SqlParameter("@Gender", person.Gender),
                new SqlParameter("@Email", person.Email),
                new SqlParameter("@ReceivedNewsLetter", person.ReceivedNewsLetter),
                new SqlParameter("@Address", person.Address),
                new SqlParameter("@CountryID", person.CountryID)
            };

            return Database.ExecuteSqlRaw("EXECUTE [dbo].[InsertPerson] " +
                    "@PersonID, @PersonName, @DateOfBirth, @Gender, @Email, @ReceivedNewsLetter, @Address, @CountryID",
                    parameters);
        }

        }
}
