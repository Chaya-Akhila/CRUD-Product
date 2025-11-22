using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using example2.Models;

namespace example2.Controllers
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
                return RedirectToAction("Success");
            }
            return View();
        }
        public ActionResult Success()
        {
            return View();
        }
    }
}