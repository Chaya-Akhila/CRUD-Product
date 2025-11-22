using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationlabexercise4_4.Models;

namespace WebApplicationlabexercise4_4.Controllers
{
    public class RegistrationController : Controller
    {
        // GET: Registration
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(User obj)
        {
            if (ModelState.IsValid)
            {

                return RedirectToAction("Index");
            }
            return View(obj);
        }
        public ActionResult Index()
        {
            return View();
        }

    }
}