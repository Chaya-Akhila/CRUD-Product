using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using empcrud.Models;

namespace empcrud.Controllers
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
            try
            {
                if (ModelState.IsValid)
                {
                    EmpRepository s = new EmpRepository();
                    s.AddEmp(obj);
                    return RedirectToAction("GetAllEmpDetails");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Msg = ex.Message;
                return View();
            }
            return View();
        }
        public ActionResult GetAllEmpDetails()
        {
            
            EmpRepository obj = new EmpRepository();
            ModelState.Clear();
            return View(obj.GetAllEmpDetails());

        }

        public ActionResult EditEmpDetails(int Id)
        {
            EmpRepository obj = new EmpRepository();
            return View(obj.GetAllEmpDetails().Find(Emp => Emp.EmpId == Id));
        }

        [HttpPost]
        public ActionResult EditEmpDetails(int Id, EmpModel obj)
        {
            if (ModelState.IsValid)
            {
                EmpRepository obj1 = new EmpRepository();
                obj1.UpdateEmployee(obj);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }
        public ActionResult DeleteEmp(int id)
        {
            if (ModelState.IsValid)
            {
                EmpRepository obj = new EmpRepository();
                obj.DeleteEmployee(id);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }
    }
}