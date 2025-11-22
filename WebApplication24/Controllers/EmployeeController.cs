using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication24.Models;

namespace WebApplication24.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Index()
        {
            return View();
        }

        // GET: Employee/SearchEmp
        [HttpGet]
        public ActionResult SearchEmp(string str)
        {
            GHIBATCH_DBEntities db = new GHIBATCH_DBEntities();

            // if search text is empty → return all employees
            List<Employee> emps;
            if (string.IsNullOrEmpty(str))
            {
                emps = db.Employees.ToList();
            }
            else
            {
                emps = db.Employees
                         .Where(temp => temp.EmpName.Contains(str))
                         .ToList();
            }

            return Json(emps, JsonRequestBehavior.AllowGet);
        }
    }
}
