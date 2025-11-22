using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using example4.Models;

namespace example4.Controllers
{
    public class RegisterController : Controller
    {
        // GET: Register
        public ActionResult AddUser()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddUser(RegisterModel obj)
        {
            if(ModelState.IsValid)
            {
                RegisterRepository obj1 = new RegisterRepository();
                obj1.AddUser(obj);
                return RedirectToAction("success");
            }
            return View();
        }
        public ActionResult Success()
        {
            return View();
        }
    }
}