
using OfficeOpenXml;
using ServiceContracts;
using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PersonsGetterServiceWithExcelEdited : IPersonsGetterService
    {
        private readonly PersonsGetterService _personsGetterService;
        public PersonsGetterServiceWithExcelEdited(PersonsGetterService personsGetterService)
        {
            _personsGetterService = personsGetterService;
        }
        public async Task<List<PersonResponse>> GetAllPersons()
        {
            return await _personsGetterService.GetAllPersons();

        }

        public async Task<List<PersonResponse>> GetFilteredPerson(string? searchBy, string? searchString)
        {
           return await _personsGetterService.GetFilteredPerson(searchBy, searchString);
        }

        public async Task<PersonResponse?> GetPersonByID(Guid? PersonID)
        {
           return await _personsGetterService.GetPersonByID(PersonID);
        }

        public async Task<MemoryStream> GetPersonsCSV()
        {
           return await _personsGetterService.GetPersonsCSV();
        }

        public async Task<MemoryStream> GetPersonsExcel()
        {
            //memory stream can keep any type of data 
            MemoryStream memoryStream = new MemoryStream();
            using (ExcelPackage excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets
                    .Add("Persons_Sheet");
                worksheet.Cells["A1"].Value = "Person Name";
                
                worksheet.Cells["B1"].Value = "Age";
                worksheet.Cells["C1"].Value = "Gender";
                

                using (ExcelRange headerCells = worksheet.Cells["A1:C1"])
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
                    if (person.DateOfBirth.HasValue)
                       
                    worksheet.Cells[row, 2].Value = person.Age;
                    worksheet.Cells[row, 3].Value = person.Gender;
                    
                    row++;
                }

                worksheet.Cells[$"A1:C{row}"].AutoFitColumns();
                await excelPackage.SaveAsync();
            }

            memoryStream.Position = 0;
            return memoryStream;
        }
    }
}
