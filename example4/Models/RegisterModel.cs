using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace example4.Models
{
    public class RegisterModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
        public string City { get; set; }

        public string Gender { get; set; }
        public bool Chat { get; set; }
        public bool Movies { get; set; }
        public bool Sports { get; set; }
    }
}