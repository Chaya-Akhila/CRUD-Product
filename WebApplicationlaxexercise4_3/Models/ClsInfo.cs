using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebApplicationlaxexercise4_3.Models;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationlaxexercise4_3.Models
{
    public class ClsInfo
    {
        [Required]
        public String Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public String Password { get; set; }
    }
}