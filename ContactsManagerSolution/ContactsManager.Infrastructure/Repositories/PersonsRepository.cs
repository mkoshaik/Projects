using Entities;
using RespositoryContracts;
using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.Extensions.Logging;
namespace Repositories
{
    public class PersonsRepository : IPersonsRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<PersonsRepository> _logger;

        public PersonsRepository(ApplicationDbContext db, ILogger<PersonsRepository> logger)
        {
            _logger = logger;
            _db = db;
        }
        public async Task<Person> AddPerson(Person person)
        {
           _db.Persons.Add(person);
             await _db.SaveChangesAsync();
            return person;
        }

        public async Task<bool> DeletePersonById(Guid personId)
        {
            _db.Persons.RemoveRange(_db.Persons.Where(temp => temp.PersonID == personId));
            int deletedRows = await _db.SaveChangesAsync();
            return deletedRows > 0;

        }

        public async Task<List<Person>> GetAllPersons()
        {
            _logger.LogInformation("Get all persons with perosons repository");
            return await _db.Persons.Include(p =>p.Country).ToListAsync();
        }

      

        public async Task<List<Person>> GetFilteredPersons(Expression<Func<Person, bool>> predicate)
        {
            _logger.LogInformation("Get filtered persons with perosons repository");

            return await _db.Persons.Include("Country")
                .Where(predicate)
                .ToListAsync();
        }

        public async Task<Person?> GetPersonById(Guid personId)
        {
            return await _db.Persons.Include("Country")
                           .FirstOrDefaultAsync(temp => temp.PersonID == personId);
                           
        }

        public async Task<Person?> UpdatePerson(Person person)
        {
            Person? matchingPerson = _db.Persons.FirstOrDefault(temp => temp.PersonID == person.PersonID);

            if (matchingPerson == null) return person;

            matchingPerson.PersonName = person.PersonName;
            matchingPerson.Email = person.Email;
            matchingPerson.DateOfBirth = person.DateOfBirth;
            matchingPerson.Address = person.Address;
            matchingPerson.Country = person.Country;
            matchingPerson.Gender = person.Gender;
            matchingPerson.ReceivedNewsLetter = person.ReceivedNewsLetter;
            matchingPerson.PersonID = person.PersonID;

            int updatedRows =await _db.SaveChangesAsync();
            return matchingPerson;
        }
    }
}
