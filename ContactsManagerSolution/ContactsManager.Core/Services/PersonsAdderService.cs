using System;
using Entities;
using ServiceContracts.DTO;
using ServiceContracts;
using System.ComponentModel.DataAnnotations;
using Services.Helpers;
using ServiceContracts.Enums;
using CsvHelper;
using System.Globalization;
using CsvHelper.Configuration;
using OfficeOpenXml;
using RespositoryContracts;
using Microsoft.Extensions.Logging;
using Serilog;
using SerilogTimings;
using Exceptions;
namespace Services
{
    public class PersonsAdderService : IPersonsAdderService
    {

        //private list
        private readonly IPersonsRepository _personsRepository;
        private readonly ILogger<PersonsDeleterService> _logger;
        private readonly IDiagnosticContext _diagnosticContext;

        //constructor
        public PersonsAdderService(IPersonsRepository personsRepository, ILogger<PersonsDeleterService> logger, IDiagnosticContext diagnosticContext)
        {
            _personsRepository = personsRepository;
            _logger = logger;
            _diagnosticContext = diagnosticContext;
        }
   
        public async Task<PersonResponse> AddPerson(PersonAddRequest? PersonAddRequest)
        {
            //check if personAddRequest is null
            if (PersonAddRequest == null)
            {
                throw new ArgumentNullException(nameof(PersonAddRequest), "PersonAddRequest cannot be null");
            }


            //Model Validation
            ValidationHelper.ModelValidation(PersonAddRequest);

            //convert PersonAddRequest to Person type
            Person person = PersonAddRequest.ToPerson();

            //generate new Guid for PersonID
            person.PersonID = Guid.NewGuid();

            //add person with geenrated person id to the private list
            await _personsRepository.AddPerson(person);
            // _db.sp_InsertPerson(person);
            //convert the person object to PersonResponse type
           return person.ToPersonResponse();
        }

  
    }
}
