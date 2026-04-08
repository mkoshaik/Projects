using ServiceContracts.DTO;
using ServiceContracts.Enums;
using System;


namespace ServiceContracts
{
    /// <summary>
    /// repersents business logic for manipulating person entity
    /// </summary>
    public interface IPersonsGetterService
    {



        Task<List<PersonResponse>> GetAllPersons();

        Task<PersonResponse?> GetPersonByID(Guid? PersonID);

        /// <summary>
        /// returns all persons object based on search string and search id
        /// </summary>
        /// <param name="searchBy">search field to search</param>
        /// <param name="searchString">search string to search</param>
        /// <returns>Returns all matching persons based on given search</returns>
        Task<List<PersonResponse>> GetFilteredPerson(string? searchBy, string? searchString);

        public Task<MemoryStream> GetPersonsCSV();

        /// <summary>
        /// returns persons as excel
        /// </summary>
        /// <returns>Memory stream with excel data as persons</returns>
        public Task<MemoryStream> GetPersonsExcel();

    }
}
