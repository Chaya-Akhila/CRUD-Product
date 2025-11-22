using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationlabexercise4_4.Models
{
    public class User
    {
        [Required]
        [StringLength(40)]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        [Required]
        [Range (18,25)]
        public string Age { get; set; }

        [Required]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^[6-9][0-9]{9}$", ErrorMessage = "Phone number must be 10 digits and start with 6–9")]

        public string Phone { get; set; }
    }
}