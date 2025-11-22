using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using example1.Models;
namespace example1.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Logincheck()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Logincheck(LoginModel obj)
        {
            if(ModelState.IsValid)
            {
                LoginRepository s = new LoginRepository();
                if(s.checkUser(obj.Username,obj.passwpord))
                {
                    return View("success", obj);
                }
                else
                {
                    ViewBag.Message = "Invalid username or password";
                    return View();
                }
            }
            else
            {
                return View();
            }
        }
        public ActionResult success()
        {
            return View();
        }
    }
}