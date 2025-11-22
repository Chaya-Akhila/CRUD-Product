using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplicationexample2.Controllers
{
    public class AkhilaController : Controller
    {
        // GET: Akhila
        public ActionResult GetData()
        {
            ViewBag.FirstName = "Chaya Akhila";
            ViewBag.lastName = "Kukkala";
            ViewBag.FullName = ViewBag.FirstName + " " + ViewBag.lastName;
            return View();
        }
        public ActionResult Getval()
        {
            int a=10,b=20;
            int c = a + b;
            return View(c);
        }
    }
}