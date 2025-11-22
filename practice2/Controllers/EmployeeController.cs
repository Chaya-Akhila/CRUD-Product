using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using practice2.Models;

namespace practice2.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult LoginCheck()
        {
            return View();
        }
        [HttpPost]
        public ActionResult LoginCheck(EmpModel obj)
        {
            if (ModelState.IsValid)
            {
                EmpRepository s = new EmpRepository();
                bool isvalid = s.CheckUser(obj.Name, obj.Password);
                if (isvalid)
                {
                    Session["Name"] = obj.Name;
                    return RedirectToAction("GetAllEmpDetails");
                }
                else
                {
                    ViewBag.Message = "Login failed.please check enployee username/password.";
                }
            }
            else
            {
                ViewBag.Message = "Model state not valid";
            }
            return View(obj);
        }



        public ActionResult AddEmployee()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddEmployee(EmpModel obj)
        {
            if(ModelState.IsValid)
            {
                EmpRepository s = new EmpRepository();
                s.AddEmployee(obj);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }

        public ActionResult GetAllEmpDetails()
        {
            EmpRepository obj = new EmpRepository();
            ModelState.Clear();
            return View(obj.GetallEmpDetails());
        }

        public ActionResult EditAllEmpDetails(int EmpId)
        {
            EmpRepository obj = new EmpRepository();
            return View(obj.GetallEmpDetails().Find(e => e.EmpId == EmpId));

        }
        [HttpPost]
        public ActionResult EditAllEmpDetails(int EmpId ,EmpModel obj)
        {
            if(ModelState.IsValid)
            {
                EmpRepository obj1 = new EmpRepository();
                obj1.UpdateEmp(obj);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }
        public ActionResult  DeleteAllEmpDetails(int EmpId)
        {
            if (ModelState.IsValid)
            {
                EmpRepository obj = new EmpRepository();
                obj.DeleteEmp(EmpId);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }

    }
}