using System;
using Entities;
namespace ServiceContracts.DTO
{
    /// <summary>
    /// DTO class that is used as a return type for most of
    /// the CountriesService methods
    /// </summary>
    public class CountryResponse
    {
        public Guid CountryID { get; set; }

        public string? CountryName { get; set; }

        //it compares the current object to another object of 
        //contry response type
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            if (obj.GetType() != typeof(CountryResponse)) return false;

            CountryResponse country_to_compare = (CountryResponse)obj;

          return  CountryName == country_to_compare.CountryName &&
          CountryID == country_to_compare.CountryID;

        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }

    public static class CountryExtensions
    { 
        //Extension method
        public static CountryResponse ToCountryResponse(this Country country)
        {
            return new CountryResponse()
            {
                CountryID = country.CountryID,
                CountryName = country.CountryName,
            };
        }
    }
}
