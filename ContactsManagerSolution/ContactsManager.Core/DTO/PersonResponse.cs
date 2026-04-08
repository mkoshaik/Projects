using System;
using Entities;
using ServiceContracts.Enums;

namespace ServiceContracts.DTO
{
    /// <summary>
    /// represents DTO class that is used as a return type for most 
    /// of the methods of Persons Services
    /// </summary>
    public class PersonResponse
    {
        public Guid? PersonID { get; set; }
        public string? PersonName { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public double? Age { get; set; }
        public string? Gender { get; set; }

        public string? Email { get; set; }
        public bool? ReceivedNewsLetter { get; set; }
        public string? Address { get; set; }
        public Guid? CountryID { get; set; }

        public string? Country { get; set; }

        /// <summary>
        /// compares the current object data with the parameter object
        /// </summary>
        /// <param name="obj">the person resposnse object to compare </param>
        /// <returns>true or false, indicating whether all person 
        /// details are matched with the object parameter
        /// </returns>
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            if (obj.GetType() != typeof(PersonResponse)) return false;
            PersonResponse person = (PersonResponse)obj;
            return this.PersonID == person.PersonID && this.PersonName == person.PersonName
                && this.Email == person.Email && this.Gender == person.Gender && this.Address == person.Address
                && this.Address == person.Address && this.Age == person.Age && this.Country == person.Country
                && this.CountryID == person.CountryID && this.DateOfBirth == person.DateOfBirth;

        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        override public string ToString()
        {
            return $"PersonID:{PersonID}, PersonName:{PersonName}, Email:{Email}, Gender: {Gender}, Address: {Address}, CountryID:{CountryID}, Age:{Age}";

        }

        public PersonUpdateRequest ToPersonUpdateRequest()
        {
            return new PersonUpdateRequest()
            { 
                PersonName = PersonName,
                DateOfBirth = DateOfBirth,
                PersonID = PersonID,
                Address = Address,
                CountryID = CountryID,
                Email = Email,
                ReceivedNewsLetter = ReceivedNewsLetter ?? false,
                Gender = (GenderOptions)Enum.Parse(typeof(GenderOptions), Gender, true)
            };

        }
    }

    /// <summary>
    /// An extension method to convert person object
    /// to person response type 
    /// </summary>
    /// <params name="person">the person object to convert</params>
    /// <returns>object of person response class type</returns>
    public static class PersonExtensions
    {
        public static PersonResponse ToPersonResponse(this Person person)
        {
            return new PersonResponse()
            {
                PersonID = person.PersonID,
                PersonName = person.PersonName,
                Email = person.Email,
                Gender = person.Gender,
                Address = person.Address,
                CountryID = person.CountryID,
                DateOfBirth = person.DateOfBirth,
                Age = (person.DateOfBirth != null) ? Math.Round((DateTime.Now - person.DateOfBirth.Value).TotalDays / 365.25) : null,
                Country = person.Country?.CountryName,
                ReceivedNewsLetter = person.ReceivedNewsLetter ?? false,
            };


    }   }
}
