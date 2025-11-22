using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication22.Models;

namespace WebApplication22.Controllers
{
    public class EmppsController : Controller
    {
        GHIBATCH_DBEntities s = new GHIBATCH_DBEntities();

        // GET: Empps
        public ActionResult create()
        {
            return View();
        }

        // GET: Empps/Details/5
        [HttpPost]
        public ActionResult create(Empp obj)
        {
            s.Empps.Add(obj);
            s.SaveChanges();
            return RedirectToAction("Read");
        }
        public ActionResult Read(Empp obj)
        {
            var data = s.Empps.ToList();
            return View(data);
        }
        [HttpGet]
        public ActionResult Update(int id)
        {
            var data = s.Empps.Where(x => x.Eno == id).SingleOrDefault();
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(int id,Empp obj)
        {
            var data = s.Empps.FirstOrDefault(x => x.Eno == id);
            if (data != null)
            {
                data.Ename = obj.Ename;
                data.job = obj.job;
                data.salary = obj.salary;
                data.deptno = obj.deptno;
                s.SaveChanges();
                return RedirectToAction("Read");

            }
            else
                return View();
        }
        public ActionResult Delete(int id)
        {
            var data = s.Empps.FirstOrDefault(x => x.Eno == id);
            if (data != null)
            {
                s.Empps.Remove(data);
                s.SaveChanges();
                return RedirectToAction("Read");

            }
            else
                return View();
        }
    }
}
