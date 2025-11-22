using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Ado23.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public string Ename { get; set; }
    }
}