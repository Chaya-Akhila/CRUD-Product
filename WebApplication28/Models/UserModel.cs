using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace WebApplication28.Models
{
    public class UserModel
    {
        [Required]
        [StringLength(40)]
        [Remote("CheckUsername","User",ErrorMessage ="Someone has chosen that name already")]
        public string Username { get; set;}

        [Required]
        [StringLength(20)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [StringLength(20)]
        [DataType(DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare("Password")]
        public string ConfirmPassword { get; set; }

        [Required]
        [StringLength(40)]
        [RegularExpression(@"\D{1,40}", ErrorMessage = "Only alphabets are allowed")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(40)]
        [RegularExpression(@"\D{1,40}", ErrorMessage = "Only alphabets are allowed")]
        public string LastName { get; set; }

        [Required(ErrorMessage ="Select Male or Female")]
        public string Gender { get; set; }

        [StringLength(20)]
        [DataType(DataType.PhoneNumber)]
        public long Phone { get; set; }

        [StringLength(50)]
        [RegularExpression(@"(\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,6})", ErrorMessage = "Invalid E-Mail")]
        public string Email { get; set; }

        [Range(18, 70)]
        public int Age { get; set; }

        public string State { get; set; }
        public bool ReceivedNewsLetters { get; set; }
        public string Hobbies { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Subscription")]
        public DateTime DateOfSubscription { get; set; }

        [Required]
        [Display(Name = "Country")]
        public int CountryId { get; set; }

        public string MartialStatus { get; set; }

        [StringLength(3000)]
        [DataType(DataType.MultilineText)]
        public string Address { get; set; }

        public double RegistrationFee { get; set; }
    }
}