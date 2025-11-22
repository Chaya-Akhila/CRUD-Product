using WebApplication5_3 .Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Schema;


namespace WebApplication5_3.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        public ActionResult Student()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Student(StudentModel obj)
        {
            obj.Total = obj.Marks1 + obj.Marks2 + obj.Marks3;
            if (obj.Total >= 250 && obj.Total <= 300)
                obj.Result = "First Class";
            else if (obj.Total >= 200 && obj.Total <= 250)
                obj.Result = "Second Class";
            else if (obj.Total >= 150 && obj.Total <= 200)
                obj.Result = "Third Class";
            else if (obj.Total <= 150)
                obj.Result = "Failed";
            return View(obj);
        }
    }
}