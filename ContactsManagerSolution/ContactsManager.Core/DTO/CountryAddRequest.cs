using System;
using System.Collections.Generic;
using Entities;
namespace ServiceContracts.DTO
{

    /// <summary>
    /// DTO for adding a new country
    /// </summary>
    public class CountryAddRequest
    {
        //name of country searched by user
        public string? CountryName { get; set; }
    //converting the addCountryRequest object into a country class type
    
        public Country ToCountry()
        {
            return new Country() { CountryName = CountryName };
        }

    }


}
