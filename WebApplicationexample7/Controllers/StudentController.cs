using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationexample7.Models;

namespace WebApplicationexample7.Controllers
{
    public class StudentController : Controller
    {
        // GET: Akhila
        public ActionResult showdetails()
        {
            List<Student> sobj = new List<Student>();
            Student obj1 = new Student() { sid = 101, sname = "Akhila", marks = 85 };
            Student obj2 = new Student() { sid = 102, sname = "Vanaja", marks = 95 };
            Student obj3 = new Student() { sid = 103, sname = "Anusha", marks = 89 };
            sobj.Add(obj1);
            sobj.Add(obj2);
            sobj.Add(obj3);
            return View(sobj);
        }
    }
}