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
    public class PersonsGetterService : IPersonsGetterService
    {

        //private list
        private readonly IPersonsRepository _personsRepository;
        private readonly ILogger<PersonsDeleterService> _logger;
        private readonly IDiagnosticContext _diagnosticContext;

        //constructor
        public PersonsGetterService(IPersonsRepository personsRepository, ILogger<PersonsDeleterService> logger, IDiagnosticContext diagnosticContext)
        {
            _personsRepository = personsRepository;
            _logger = logger;
            _diagnosticContext = diagnosticContext;
        }


 




        

        public virtual async Task<List<PersonResponse>> GetAllPersons()
        {
            _logger.LogInformation("GetAll Persons of the personsService");
            //Country here is name of property and not model class name
            var persons = await _personsRepository.GetAllPersons();  

            return persons
              
               .Select(person => person.ToPersonResponse()).ToList();
            //return _db.sp_GetAllPersons()
              
            //    .Select(person => ConvertPersonToPersonResponse(person)).ToList();
        }

        public virtual async Task<PersonResponse?> GetPersonByID(Guid? PersonID)
        {
            if (PersonID == null) return null;

       Person? person = await _personsRepository.GetPersonById(PersonID.Value);
        
            if(person == null) return null;

            return person.ToPersonResponse();

        }

        public virtual async Task<List<PersonResponse>> GetFilteredPerson(string? searchBy, string? searchString)
        {
            _logger.LogInformation("GetFilteredPerson of the PersonsService");
            List<Person> persons;
            using (Operation.Time("Time For filtered Persons from database"))
            {
                persons = searchBy switch

                {
                    nameof(PersonResponse.PersonName) =>
                       await _personsRepository.GetFilteredPersons(temp =>
                        temp.PersonName.Contains(searchString)),

                    nameof(PersonResponse.Email) =>
                  await _personsRepository.GetFilteredPersons(temp =>
                    temp.Email.Contains(searchString)),

                    nameof(PersonResponse.DateOfBirth) =>
                        await _personsRepository.GetFilteredPersons(temp =>
                          temp.DateOfBirth.Value.ToString("dd MMM yyyy").Contains(searchString)),

                    nameof(PersonResponse.Gender) =>
                     await _personsRepository.GetFilteredPersons(temp =>
                        temp.Gender.Contains(searchString)),
                    nameof(PersonResponse.CountryID) =>
                      await _personsRepository.GetFilteredPersons(temp =>
                         temp.Country.CountryName.Contains(searchString, StringComparison.OrdinalIgnoreCase)),

                    nameof(PersonResponse.Address) =>
                        await _personsRepository.GetFilteredPersons(temp =>
                          temp.Address.Contains(searchString)),

                    //default case
                    _ => await _personsRepository.GetAllPersons()

                };
            } //end of using block of serilog timings
            
            _diagnosticContext.Set("Persons", persons);
            return persons.Select(temp => temp.ToPersonResponse()).ToList();
        }


   

        public virtual async Task<MemoryStream> GetPersonsCSV()
        {
            MemoryStream memoryStream = new MemoryStream();
            StreamWriter streamWriter = new StreamWriter(memoryStream);
            //represents csv configuration settings that are needed by writer
            CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture);
            CsvWriter csvWriter = new CsvWriter(streamWriter, csvConfiguration);
            csvWriter.WriteField(nameof(PersonResponse.PersonName));  
            csvWriter.WriteField(nameof(PersonResponse.DateOfBirth));  
            csvWriter.WriteField(nameof(PersonResponse.Age));  
            csvWriter.WriteField(nameof(PersonResponse.Gender));  
            csvWriter.WriteField(nameof(PersonResponse.Email));  
            csvWriter.WriteField(nameof(PersonResponse.ReceivedNewsLetter));  
            csvWriter.WriteField(nameof(PersonResponse.Address));  
            csvWriter.WriteField(nameof(PersonResponse.CountryID));  
            csvWriter.WriteField(nameof(PersonResponse.Country));  
            csvWriter.NextRecord();
            //calling GetAllPersons of the current PersonsService itself
            List<PersonResponse> persons = await GetAllPersons();
            await csvWriter.WriteRecordsAsync(persons);
            foreach(PersonResponse person in persons)
            {
                csvWriter.WriteField(person.PersonName);
                if (person.DateOfBirth.HasValue)
                     csvWriter.WriteField(person.DateOfBirth.Value.ToString("mm/dd/yyyy"));
                 else 
                 csvWriter.WriteField("");
                 csvWriter.WriteField(person.Age);
                csvWriter.WriteField(person.Gender);
                csvWriter.WriteField(person.Email);
                csvWriter.WriteField(person.ReceivedNewsLetter);
                csvWriter.WriteField(person.Address);
                csvWriter.WriteField(person.CountryID);
                csvWriter.WriteField(person.Country);
                csvWriter.NextRecord();
                csvWriter.Flush();
            }
            memoryStream.Position = 0;  //converting the cursor to new line
            return memoryStream;
        }

        public virtual async Task<MemoryStream> GetPersonsExcel()
        {
            //memory stream can keep any type of data 
            MemoryStream memoryStream = new MemoryStream();
            using (ExcelPackage excelPackage = new ExcelPackage(memoryStream))
             {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets
                    .Add("Persons_Sheet");
                worksheet.Cells["A1"].Value = "Person Name";
                worksheet.Cells["B1"].Value = "Date Of Birth";
                worksheet.Cells["C1"].Value = "Age";
                worksheet.Cells["D1"].Value = "Gender";
                worksheet.Cells["E1"].Value = "Email";
                worksheet.Cells["F1"].Value = "Received News Letter";
                worksheet.Cells["G1"].Value = "Address";
                worksheet.Cells["H1"].Value = "CountryId";
                worksheet.Cells["I1"].Value = "Country";

                using(ExcelRange headerCells = worksheet.Cells["A1:I1"])
                {
                    headerCells.Style.Fill.PatternType = 
                        OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerCells.Style.Fill.BackgroundColor.SetColor
                        (System.Drawing.Color.LightCyan);
                    headerCells.Style.Font.Bold = true;
                }

                int row = 2;
                List<PersonResponse> persons = await GetAllPersons();    
                foreach (PersonResponse person in persons)
                {
                    worksheet.Cells[row, 1].Value = person.PersonName;
                    if(person.DateOfBirth.HasValue)
                    worksheet.Cells[row, 2].Value = person.DateOfBirth?.ToString("yyyy-MM-dd");
                        worksheet.Cells[row, 3].Value = person.Age;
                    worksheet.Cells[row, 4].Value = person.Gender;
                    worksheet.Cells[row, 5].Value = person.Email;
                    worksheet.Cells[row, 6].Value = person.ReceivedNewsLetter;
                    worksheet.Cells[row, 7].Value = person.Address;
                    worksheet.Cells[row, 8].Value = person.CountryID;
                    worksheet.Cells[row, 9].Value = person.Country;
                    row++;
                }

                worksheet.Cells[$"A1:I{row}"].AutoFitColumns();
                await excelPackage.SaveAsync();
            }

            memoryStream.Position = 0;
            return memoryStream;
        }
    }
}
