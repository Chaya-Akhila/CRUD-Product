using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication25.Models;

namespace WebApplication25.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult SearchEmp(string str)
        {
            GHIBATCH_DBEntities db = new GHIBATCH_DBEntities();
            List<Employee> emps = db.Employees.Where(temp => temp.EmpName.Contains(str)).ToList();
            return Json(emps, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Index1()
        {
            return View();
        }
        public ActionResult InsertEmp(Employee emp)
        {
            GHIBATCH_DBEntities db = new GHIBATCH_DBEntities();
            db.Employees.Add(emp);
            db.SaveChanges();
            return Content("Successfully Inserted");
        }


        public ActionResult Index2()
        {
            return View();
        }
        public ActionResult UpdateEmp(Employee emp)
        {
            GHIBATCH_DBEntities db = new GHIBATCH_DBEntities();
            Employee e= db.Employees.Where(temp => temp.EmpId==emp.EmpId).FirstOrDefault();
            e.EmpName = emp.EmpName;
            e.salary = emp.salary;
            db.SaveChanges();
            return Content("Successfully Updated");
        }


        public ActionResult Index3()
        {
            return View();
        }
        public ActionResult DeleteEmp(int eno)
        {
            GHIBATCH_DBEntities db = new GHIBATCH_DBEntities();
            Employee e = db.Employees.Where(temp => temp.EmpId == eno).FirstOrDefault();
            db.Employees.Remove(e);
            db.SaveChanges();
            return Content("Successfully Deleted");
        }
    }
}