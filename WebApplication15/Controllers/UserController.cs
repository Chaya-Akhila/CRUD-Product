using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication15.Models;

namespace WebApplication15.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult create(UserModel obj)
        {
           if(ModelState.IsValid)
            {
                return RedirectToAction("index");
            }
            return View();
        }
        public ActionResult index()
        {
            return View();
        }
    }
}