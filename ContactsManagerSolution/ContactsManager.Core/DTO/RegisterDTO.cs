using ContactsManager.Core.Enums;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsManager.Core.DTO
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Person Name is required")]
        public string? PersonName { get; set; }


        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address format")]
        [Remote(action: "AlreadyRegisteredEmail", controller:"Account",
            ErrorMessage ="This email already Exists")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "PhoneNumber is required")]
        [RegularExpression(@"^\+?[0-9]+$", ErrorMessage = "Phone number should contain only numbers and an optional leading +")]
        [DataType(DataType.PhoneNumber)]
        public string? phoneNumber { get; set; }

        [Required(ErrorMessage = "Password is required")]

        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Passwords should be identical")]

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "both passwords should be equal")]
        public string? ConfirmPassword { get; set; }
        public UserTypeOptions UserType { get; set; } = UserTypeOptions.User;
    }
}
