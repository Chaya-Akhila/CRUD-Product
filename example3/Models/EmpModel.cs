using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace example3.Models
{
    public class EmpModel
    {
        
        public int EmpId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        public string Name { get; set; }

        [Required]
        public string Password { get; set; } 

    
        public string City { get; set; }


        public string Address { get; set; }
    }
}
