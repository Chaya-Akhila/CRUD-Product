using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationlaxexercise4_3.Models;

namespace WebApplicationlaxexercise4_3.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(ClsInfo obj)
        {
            if (ModelState.IsValid)
            {
                if (obj.Username == "sathya" && obj.Password == "sathya")
                {
                    ViewBag.Message = "Welcome " + obj.Username;
                }
                else
                {
                    ViewBag.Message = "Invalid User";
                }
            }
            return View();
        }
    }
}