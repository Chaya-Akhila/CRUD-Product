using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationexample14.Models
{
    public class Movie
    {
        [Required]
        [Display(Name ="MovieId")]
        public int ID { get; set; }

        [Required]
        public String Title { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Releasedate { get; set; }

        [Required]
        public String Genre { get; set; }

        [Required]
        [Range(100,250)]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
        [StringLength(5)]

        [Required]
        public String Rating { get; set; }
    }
}