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
    public class PersonsSorterService : IPersonsSorterService
    {

        //private list
        private readonly IPersonsRepository _personsRepository;
        private readonly ILogger<PersonsDeleterService> _logger;
        private readonly IDiagnosticContext _diagnosticContext;

        //constructor
        public PersonsSorterService(IPersonsRepository personsRepository, ILogger<PersonsDeleterService> logger, IDiagnosticContext diagnosticContext)
        {
            _personsRepository = personsRepository;
            _logger = logger;
            _diagnosticContext = diagnosticContext;
        }


        public async Task<List<PersonResponse>> GetSortedPersons(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder)
        {
            _logger.LogInformation("GetSortedPersons of the PersonsService");
            if (string.IsNullOrEmpty(sortBy))
                return allPersons;

            List<PersonResponse> sortedPersons = 
            (sortBy, sortOrder) switch

            {
                (nameof(PersonResponse.PersonName), SortOrderOptions.ASC) =>
                allPersons.OrderBy(temp => temp.PersonName,
                StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.PersonName), SortOrderOptions.DESC) =>
                allPersons.OrderByDescending(temp => temp.PersonName,
                StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.Email), SortOrderOptions.ASC) =>
                allPersons.OrderBy(temp => temp.Email,
                StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.Email), SortOrderOptions.DESC) =>
                allPersons.OrderByDescending(temp => temp.Email,
                StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.DateOfBirth), SortOrderOptions.DESC) =>
             allPersons.OrderByDescending(temp => temp.DateOfBirth).ToList(),


                (nameof(PersonResponse.DateOfBirth), SortOrderOptions.ASC) =>
             allPersons.OrderBy(temp => temp.DateOfBirth).ToList(),

                (nameof(PersonResponse.Age), SortOrderOptions.DESC) =>
             allPersons.OrderByDescending(temp => temp.Age).ToList(),


                (nameof(PersonResponse.Age), SortOrderOptions.ASC) =>
             allPersons.OrderBy(temp => temp.Age).ToList(),

                (nameof(PersonResponse.Gender), SortOrderOptions.DESC) =>
             allPersons.OrderByDescending(temp => temp.Gender,
               StringComparer.OrdinalIgnoreCase).ToList(),


                (nameof(PersonResponse.Gender), SortOrderOptions.ASC) =>
             allPersons.OrderBy(temp => temp.Gender, StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.Country), SortOrderOptions.DESC) =>
             allPersons.OrderByDescending(temp => temp.Country, StringComparer.OrdinalIgnoreCase).ToList(),


                (nameof(PersonResponse.Country), SortOrderOptions.ASC) =>
             allPersons.OrderBy(temp => temp.Country, StringComparer.OrdinalIgnoreCase).ToList(),

                (nameof(PersonResponse.Address), SortOrderOptions.DESC) =>
             allPersons.OrderByDescending(temp => temp.Address).ToList(),


                (nameof(PersonResponse.Address), SortOrderOptions.ASC) =>
             allPersons.OrderBy(temp => temp.Address).ToList(),

                (nameof(PersonResponse.ReceivedNewsLetter), SortOrderOptions.DESC) =>
             allPersons.OrderByDescending(temp => temp.ReceivedNewsLetter).ToList(),


                (nameof(PersonResponse.ReceivedNewsLetter), SortOrderOptions.ASC) =>
             allPersons.OrderBy(temp => temp.ReceivedNewsLetter).ToList(),

                //default case
                _ => allPersons
            };
            return sortedPersons;
        }

    }
}
