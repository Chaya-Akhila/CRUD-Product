using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication5_2.Models;

namespace WebApplication5_2.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Salary()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Salary(EmpModel obj)
        {
            if (obj.Designation == "Manager")
                obj.TotalSalary = obj.BasicSalary + 0.2 * obj.BasicSalary;
            if (obj.Designation == "Analyst")
                obj.TotalSalary = obj.BasicSalary + 0.1 * obj.BasicSalary;
            if (obj.Designation == "Clerk")
                obj.TotalSalary = obj.BasicSalary + 0.05 * obj.BasicSalary;

            return View(obj);
        }
    }
}