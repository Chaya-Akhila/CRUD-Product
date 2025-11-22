using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebApplication15.Models
{
    public class UserModel
    {
        [Required]
        [StringLength(40)]
        [RegularExpression(@"\D{1, 40}",ErrorMessage ="only alphabets allowed")]
        public string username { get; set; }

        [Required]
        [StringLength(40)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [StringLength(20)]
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string confirmpassword { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression(@"\w+@[a-zA-Z_]+?\:[a-zA-Z]{2,6}", ErrorMessage = "invalid email")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^[6-9][0-9]{9}$", ErrorMessage = "First digit should be between 6 and 9, and phone number should be 10 digits.")]
        public string PhoneNumber { get; set; }
    }
}