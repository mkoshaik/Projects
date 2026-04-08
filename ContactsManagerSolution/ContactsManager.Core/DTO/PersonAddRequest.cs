using System;
using ServiceContracts.Enums;
using Entities;
using System.ComponentModel.DataAnnotations;
namespace ServiceContracts.DTO
{
    /// <summary>
    /// Acts as DTO for inserting new person
    /// </summary>
    public class PersonAddRequest
    {
        [Required(ErrorMessage = "Person name is required")]
        public string? PersonName { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
        public GenderOptions? Gender { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]

        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }
        public bool ReceivedNewsLetter { get; set; }

        [Required(ErrorMessage ="Please Type Your Address")]
        public string? Address { get; set; }

        [Required(ErrorMessage="Please Select a country")]
        public Guid? CountryID { get; set; }

        /// <summary>
        /// Converting the current object of personAddRequest to 
        /// a new person object type
        /// </summary>
        /// <returns></returns>
        public Person ToPerson()
        {
            return new Person()
            {
                PersonName = PersonName,
                DateOfBirth = DateOfBirth,
                Address = Address,
                CountryID = CountryID,
                Email = Email,
                Gender = Gender.ToString(),
                ReceivedNewsLetter = ReceivedNewsLetter,
            };
        }
    }
}

   
