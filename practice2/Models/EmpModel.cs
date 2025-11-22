using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace practice2.Models
{
    public class EmpModel
    {
        [Display(Name="id")]
        public int EmpId { get; set; }

        [Required(ErrorMessage ="name req")]
        public string Name { get; set; }

        public string Password { get; set; }

        public string City { get; set; }

        public string Address { get; set; }

    }
}