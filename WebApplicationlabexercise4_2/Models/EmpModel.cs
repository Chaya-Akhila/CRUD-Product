using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationlabexercise4_2.Models
{
    public class EmpModel
    {
        public int Eno { get; set; }
        public string Ename { get; set; }
        public double basic { get; set; }
        public double da { get; set; }
        public double hra { get; set; }
        public double TotalSalary { get; set; }
    }
}