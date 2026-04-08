using Entities;
using ServiceContracts.Enums;
using System;
using System.ComponentModel.DataAnnotations;


namespace ServiceContracts.DTO
{
    public class PersonUpdateRequest
    {
        [Required(ErrorMessage ="Person ID can't be blank")]
        public Guid? PersonID { get; set; }
        [Required(ErrorMessage = "Person name is required")]
        public string? PersonName { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public GenderOptions Gender { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        public string? Email { get; set; }
        public bool ReceivedNewsLetter { get; set; }
        public string? Address { get; set; }
        public Guid? CountryID { get; set; }

        /// <summary>
        /// the DTO that contains the person details to be updated
        /// </summary>
        /// <returns></returns>
        public Person ToPerson()
        {
            return new Person()
            {
                PersonID = PersonID,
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
