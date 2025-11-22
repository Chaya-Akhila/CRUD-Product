using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationLabexercise32.Models;

namespace WebApplicationLabexercise32.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Operations()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Operations(ClsInfo obj,string Operations)
        {
            switch(Operations)
            {
                case "sum":
                    obj.c = obj.a + obj.b;
                    break;
                case "sub":
                    obj.c = obj.a - obj.b;
                    break;
                case "mul":
                    obj.c = obj.a * obj.b;
                    break;
                case "div":
                    obj.c = obj.a / obj.b;
                    break;
            }
            return View(obj);
        }
    }
}