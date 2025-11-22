using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationlabexercise4_2.Models;

namespace WebApplicationlabexercise4_2.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(EmpModel obj)
        {
            obj.da = 0.2 * obj.basic;
            obj.hra = 0.4 * obj.basic;
            obj.TotalSalary =obj.basic + obj.da + obj.hra;
            return View(obj);
        }
    }
}