using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationlabexercise4_5.Models
{
    public class Course
    {
        public string Studentname { get; set; }

        public string Coursename { get; set; }

        public bool C { get; set; }
        public bool DotNet { get; set; }
        public bool JAVA { get; set; }

        public bool MVC { get; set; }

        public string Track { get; set; }
        public int Totalfee { get; set; }


    }
}