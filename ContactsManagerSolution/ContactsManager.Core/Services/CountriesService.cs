using Entities;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using ServiceContracts;
using ServiceContracts.DTO;
using RespositoryContracts;
namespace Services
{
    public class CountriesService : ICountriesService
    {
        private readonly ICountriesRepository _countriesRepository;
      
        public CountriesService(ICountriesRepository countriesRepository)
        {
            _countriesRepository = countriesRepository;
            
        }
        public async Task<CountryResponse> AddCountry(CountryAddRequest? countryAddRequest)
        {
            //validation: if CountryAddRequest is null

            if(countryAddRequest == null)
            {
                throw new ArgumentNullException("Country name cannot be null or empty.", nameof(countryAddRequest));
            }

            //validation: if country name parameter is null

            if(countryAddRequest.CountryName == null)
            {
                throw new ArgumentException("Country name cannot be null or empty.", nameof(countryAddRequest.CountryName));
            }

            //Validation: country name is duplicate

            if (await _countriesRepository.GetCountryByName(countryAddRequest.CountryName)!=null)
            {
                throw new ArgumentException("Given country name already exists");
            }

            //converting object from countryAddRequest type
            //to Country object
            Country country = countryAddRequest.ToCountry();

            country.CountryID = Guid.NewGuid();

            await _countriesRepository.AddCountry(country);


            return country.ToCountryResponse();

        }

        public async Task<List<CountryResponse>> GetAllCountries()
        {
            //returns a list of country response 

            //converting IEnumerable list to list 
            return  (await _countriesRepository.GetAllCountries())
                .Select(country => country.ToCountryResponse()).ToList();
        }

        public async Task<CountryResponse?> GetCountryByID(Guid? countryId)
        {
            if (countryId == null) return null;

          Country? country_from_list =
           await _countriesRepository.GetCountryById(countryId.Value);

            if (country_from_list == null) return null;

            return country_from_list.ToCountryResponse();

        }

        public async Task<int> UploadCountriesFromExcelFile(IFormFile formFile)
        {
           MemoryStream memoryStream = new MemoryStream();
            await formFile.CopyToAsync(memoryStream);
            int countreisInserted = 0;
            using (ExcelPackage excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet workSheet = excelPackage.Workbook.Worksheets["Countries"];
            int rowCount = workSheet.Dimension.Rows;
                for(int row = 2; row <= rowCount; row++ )
                {
                  string? cellValue = Convert.ToString(workSheet.Cells[row, 1].Value);
                    if(!string.IsNullOrEmpty(cellValue))
                    {
                        string? countryname = cellValue;
                        if(await _countriesRepository.GetCountryByName(countryname)==null)
                        {
                          Country country = new Country() { CountryName = countryname };
                               await _countriesRepository.AddCountry(country);

                            countreisInserted++;
                        }
                    }
                }
            }
            return countreisInserted;
        }
    }
}
