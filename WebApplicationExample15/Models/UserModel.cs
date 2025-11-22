using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationExample15.Models
{
        public class UserModel
        {
            [Required]
            [StringLength(40)]
            [RegularExpression(@"\D{1,40}", ErrorMessage = "Only Alphabets Allowed")]
            public string Username { get; set; }

            [Required]
            [StringLength(20)]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Required]
            [StringLength(20)]
            [DataType(DataType.Password)]
            [Compare("Password")]
            public string ConfirmPassword { get; set; }

            [Required]
            [StringLength(30)]
            [RegularExpression(@"^[\w\.-]+@[\w\.-]+\.[a-zA-Z]{2,6}$", ErrorMessage = "Invalid E-Mail")]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.PhoneNumber)]
            [RegularExpression(@"^[6-9][0-9]{9}$", ErrorMessage = "Phone number must start with 6-9 and be 10 digits long")]
            public string Phone { get; set; }

        }
    }
}
