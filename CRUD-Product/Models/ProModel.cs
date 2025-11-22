using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace CRUD_Product.Models
{
    public class ProModel
        {
            [Required]
            public int Pid { get; set; }

            [Required]
            public string Pname { get; set; }

            [Required]
            public double Price { get; set; }

            [Required]
            public int Rating { get; set; }

            [Required]
            public string Mfgplace { get; set; }

            [Required]
            public DateTime Mfgdate { get; set; }
        
    }
}
