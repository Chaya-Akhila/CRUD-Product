using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Login.Models;

namespace Login.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult LoginCheck()
        {
            return View();
        }
        [HttpPost]
        public ActionResult LoginCheck(LoginModel obj)
        {
            if (ModelState.IsValid)
            {
                LoginRepository s = new LoginRepository();
                if (s.CheckUser(obj.UserName, obj.Password))
                {
                    return View("success");
                }
                else
                {
                    ViewBag.message = "invalid credentials";
                }
            }
            else
            {
                ViewBag.message = "model state is not valid";

            }
            return View();
        }
        public ActionResult success()
        {
            return View();
        }
    }
}