using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationlabexercise4_5.Models;

namespace LabExcercise4_5.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        public ActionResult Courses()
        {
            return View(new Course());
        }

        [HttpPost]
        public ActionResult Courses(Course obj)
        {
            int total = 0;


            if (obj.C) total += 750;
            if (obj.DotNet) total += 3000;
            if (obj.JAVA) total += 3000;
            if (obj.MVC) total += 700;


            int subjectsCount = 0;
            if (obj.C) subjectsCount++;
            if (obj.DotNet) subjectsCount++;
            if (obj.JAVA) subjectsCount++;
            if (obj.MVC) subjectsCount++;

            if (obj.Track == "Fast")
            {
                total += subjectsCount * 50;
            }
            else if (obj.Track == "SuperFast")
            {
                total += subjectsCount * 100;
            }

            obj.Totalfee = total;

            return View(obj);
        }
    }
}