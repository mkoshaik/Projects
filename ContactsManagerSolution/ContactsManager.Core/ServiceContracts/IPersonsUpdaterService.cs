using ServiceContracts.DTO;
using ServiceContracts.Enums;
using System;


namespace ServiceContracts
{
    /// <summary>
    /// repersents business logic for manipulating person entity
    /// </summary>
    public interface IPersonsUpdaterService
    {
        

        /// <summary>
        /// updates existing person details based on person id
        /// </summary>
        /// <param name="personUpdateRequest">person details to update
        /// including person id 
        /// </param>
        /// <returns>returns the person response object after updation</returns>
        Task<PersonResponse?> UpdatePerson(PersonUpdateRequest? personUpdateRequest);


       
        
    }
}
