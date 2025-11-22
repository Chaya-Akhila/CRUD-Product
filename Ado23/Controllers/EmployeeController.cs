using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Ado23.Models;

namespace Ado23.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Index()
        {
            EmpContext context = new EmpContext();
            List<Employee> obj = context.Employees.ToList();
            return View(obj);
        }
    }
}