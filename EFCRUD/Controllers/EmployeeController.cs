using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EFCRUD.Models;

namespace EFCRUD.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        ENTITY_DBEntities s = new ENTITY_DBEntities();

        // GET: Emp
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(EMP obj)
        {
            s.EMPs.Add(obj);
            s.SaveChanges();
            return RedirectToAction("Read");
        }
        public ActionResult Read()
        {
            var data = s.EMPs.ToList();
            return View(data);
        }
        public ActionResult Update(int id)
        {
            var data = s.EMPs.Where(x => x.Eid == id).SingleOrDefault();
            return View(data);
        }
        [HttpPost]
        public ActionResult Update(int id, EMP obj)
        {
            var data = s.EMPs.FirstOrDefault(x => x.Eid == id);
            if (data != null)
            {
                data.Ename = obj.Ename;
                data.Job = obj.Job;
                data.Salary = obj.Salary;
                data.deptno = obj.deptno;
                s.SaveChanges();
                return RedirectToAction("Read");

            }
            else
                return View();
        }
        public ActionResult Delete(int id)
        {
            var data = s.EMPs.FirstOrDefault(x => x.Eid == id);
            if (data != null)
            {
                s.EMPs.Remove(data);
                s.SaveChanges();
                return RedirectToAction("Read");
            }
            else
                return View();
        }
    }
}