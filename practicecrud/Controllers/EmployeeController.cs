using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using practicecrud.Models;

namespace practicecrud.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult AddEmployee()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddEmployee(EmpModel obj)
        {

            EmpRepository s = new EmpRepository();
            s.AddEmp(obj);
            return RedirectToAction("GetAllEmpDetails");

        }
        public ActionResult GetAllEmpDetails()
        {
            EmpRepository obj = new EmpRepository();
            ModelState.Clear();
            return View(obj.GetAllEmpDetails());
        }

        public ActionResult EditEmpDetails(int EmpId)
        {
            EmpRepository obj = new EmpRepository();
            return View(obj.GetAllEmpDetails().Find(Emp => Emp.EmpId == EmpId));
        }

        [HttpPost]
        public ActionResult EditEmpDetails(int EmpId, EmpModel obj)
        {
            if (ModelState.IsValid)
            {
                EmpRepository obj1 = new EmpRepository();
                obj1.UpdateEmployee(obj);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }


        public ActionResult DeleteEmpDetails(int EmpId)
        {
            if (ModelState.IsValid)
            {
                EmpRepository obj1 = new EmpRepository();
                obj1.DeleteEmpDetails(EmpId);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }




        public ActionResult success()
        {
            return View();
        }
        

    }
}