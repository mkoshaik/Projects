using ServiceContracts.DTO;
using ServiceContracts.Enums;
using System;


namespace ServiceContracts
{
    /// <summary>
    /// repersents business logic for manipulating person entity
    /// </summary>
    public interface IPersonsDeleterService
    {



        public Task<bool> DeletePerson(Guid? personId);


        
    }
}
