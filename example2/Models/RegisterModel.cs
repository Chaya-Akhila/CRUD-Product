using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace example2.Models
{
    public class RegisterModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string password { get; set; }

        [Required]
        [Compare("password")]
        [DataType(DataType.Password)]
        [Display(Name ="confirm password")]
        public string cpassword { get; set; }

        [Required]
        [StringLength(30)]
        [RegularExpression(@"(\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,6})",ErrorMessage ="Invalid Email")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"([6-9][0-9]{9})", ErrorMessage = "First Digit should be between 6-9 and phone no. should be 10 digits")]
        public long Phone { get; set; }

    }
}