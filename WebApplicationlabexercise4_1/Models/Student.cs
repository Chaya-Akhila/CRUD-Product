using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationlabexercise4_1.Models
{
    public class StudentModel
    {
        public int StudentNo { get; set; }
        public string StudentName { get; set; }
        public int Marks1 { get; set; }
        public int Marks2 { get; set; }
        public int Marks3 { get; set; }

        public int Total { get; set; }
        public double Percentage { get; set; }
    }
}