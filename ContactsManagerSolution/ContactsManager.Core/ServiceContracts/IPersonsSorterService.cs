using ServiceContracts.DTO;
using ServiceContracts.Enums;
using System;


namespace ServiceContracts
{
    /// <summary>
    /// repersents business logic for manipulating person entity
    /// </summary>
    public interface IPersonsSorterService
    {
        

        /// <summary>
        /// Returns sorted list of persons
        /// </summary>
        /// <param name="allPersons">Represents list of persons to be sorted </param>
        /// <param name="sortBy">Name of property (key), based on which persons
        /// should be sorted 
        /// </param>
        /// <param name="sortOrder">ASC or DESC</param>
        /// <returns>Sorted list of person as PersonResponse type</returns>
        Task<List<PersonResponse>> GetSortedPersons(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder);

        
        
    }
}
