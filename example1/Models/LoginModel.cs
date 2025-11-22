using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace example1.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage="username is required")]
        public string Username { get; set; }

        [Required(ErrorMessage = "password is required")]
        public string passwpord { get; set; }
    }
}