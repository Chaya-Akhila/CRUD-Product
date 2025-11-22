using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using example3.Models;

namespace example3.Controllers
{
    public class EmployeeController : Controller
    {
        public ActionResult LoginCheck()
        {
            return View();
        }
        [HttpPost]
        public ActionResult LoginCheck(EmpModel obj)
        {
            if(ModelState.IsValid)
            {
                EmpRepository s = new EmpRepository();
                bool isvalid = s.CheckEmployee(obj.Name, obj.Password);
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
                    return RedirectToAction("LoginCheck");
                }
            }
            catch(Exception ex)
            {
                ViewBag.Msg = ex.Message;
                return View();
            }
            return View();
        }
        public ActionResult GetAllEmpDetails()
        {
            if(Session["Name"]==null)
            {
                return RedirectToAction("LoginCheck");
            }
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
        public ActionResult EditEmpDetails(int Id,EmpModel obj)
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