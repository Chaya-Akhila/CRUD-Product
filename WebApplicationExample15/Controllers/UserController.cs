using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationExample15.Models;


namespace WebApplicationExample15.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Create()
        {
            return View();

        }
        [HttpPost]
        public ActionResult Create(UserModel obj)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        public ActionResult Index()
        {
            return View();
        }
    }
}