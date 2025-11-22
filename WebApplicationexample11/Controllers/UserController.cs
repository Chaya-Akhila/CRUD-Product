using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationexample11.Models;

namespace WebApplicationexample11.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult AddNumbers()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddNumbers(ClsInfo obj)
        {
            obj.c = obj.a + obj.b;
            return View(obj);
        }
    }
}