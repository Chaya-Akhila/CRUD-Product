using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationexample12.Models;

namespace WebApplicationexample12.Controllers
{
    public class EmpController : Controller
    {
        // GET: Emp
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(EmpModel obj)
        {
            obj.gross = obj.basic + obj.da + obj.hra;
            obj.net = obj.gross - obj.dedc ;
            return View(obj);
        }
    }
}