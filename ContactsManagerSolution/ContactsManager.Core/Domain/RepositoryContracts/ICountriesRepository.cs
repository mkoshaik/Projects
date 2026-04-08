using Entities;
namespace RespositoryContracts
{
    /// <summary>
    /// represents data access logic for country entity
    /// </summary>
    public interface ICountriesRepository
    {
        /// <summary>
        /// add a new country to the data store
        /// </summary>
        /// <param name="country"></param>
        /// <returns></returns>
        Task<Country>AddCountry(Country country);

        Task<List<Country>> GetAllCountries();

        Task<Country?> GetCountryById(Guid CountryId);

        Task<Country?> GetCountryByName(string countryName);
    }
}
