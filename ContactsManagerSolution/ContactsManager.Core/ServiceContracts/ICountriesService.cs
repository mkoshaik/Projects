using Microsoft.AspNetCore.Http;
using ServiceContracts.DTO;

namespace ServiceContracts
{
    /// <summary>
    /// represents business logic for manipulating countries entity
    /// </summary>
    public interface ICountriesService
    {
        /// <summary>
        /// adds the country object into list of countries 
        /// </summary>
        /// <param name="country">
        /// represents the country object to be added 
        /// </param>
        /// <returns>
        /// returns the country object after adding it 
        /// including newly generated country id 
        /// </returns>
        Task<CountryResponse> AddCountry(CountryAddRequest? country);

        /// <summary>
        /// get all countries from the list 
        /// </summary>
        /// <returns>return all countries in a list of country 
        ///response type
        /// </returns>
        Task<List<CountryResponse>> GetAllCountries();

        /// <summary>
        /// Get the country by country id(guid)
        /// </summary>
        /// <param name="countryId"></param>
        /// <returns>the country based on its id</returns>
        Task<CountryResponse> GetCountryByID(Guid? countryId);


        /// <summary>
        /// Uploads list of countries from excel sheet to database
        /// </summary>
        /// <param name="formFile">list of coutries uploaded from excel sheet </param>
        /// <returns>Returns number of countries added</returns>
        Task<int> UploadCountriesFromExcelFile(IFormFile formFile);

    }
}
