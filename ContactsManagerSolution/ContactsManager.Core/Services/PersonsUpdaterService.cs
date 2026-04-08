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
    public class PersonsUpdaterService : IPersonsUpdaterService
    {

        //private list
        private readonly IPersonsRepository _personsRepository;
        private readonly ILogger<PersonsDeleterService> _logger;
        private readonly IDiagnosticContext _diagnosticContext;

        //constructor
        public PersonsUpdaterService(IPersonsRepository personsRepository, ILogger<PersonsDeleterService> logger, IDiagnosticContext diagnosticContext)
        {
            _personsRepository = personsRepository;
            _logger = logger;
            _diagnosticContext = diagnosticContext;
        }


        public async Task<PersonResponse?> UpdatePerson(PersonUpdateRequest? personUpdateRequest)
        {
            if (personUpdateRequest == null)
                throw new ArgumentNullException(nameof(Person));

            //Validation
            ValidationHelper.ModelValidation(personUpdateRequest);

            //get matching person based on personID

            Person? matchingperson =
            await  _personsRepository.GetPersonById(personUpdateRequest.PersonID.Value);

            if(matchingperson == null) 
                throw new InvalidPersonIDException("Given PersonID does not exist");

            //update all details
            matchingperson.PersonName = personUpdateRequest.PersonName;
            matchingperson.DateOfBirth = personUpdateRequest.DateOfBirth;
            matchingperson.Gender = personUpdateRequest.Gender.ToString();
            matchingperson.Email = personUpdateRequest.Email;
            matchingperson.ReceivedNewsLetter = personUpdateRequest.ReceivedNewsLetter;
            matchingperson.Address = personUpdateRequest.Address;
            matchingperson.CountryID = personUpdateRequest.CountryID;

            await _personsRepository.UpdatePerson(matchingperson); //UPDATE

            return matchingperson.ToPersonResponse();
        }
   
 
    }
}
