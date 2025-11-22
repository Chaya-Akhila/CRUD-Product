using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationexample14.Models;

namespace WebApplicationexample14.Controllers
{
    public class MovieController : Controller
    {
        // GET: Movie
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Movie ID)
        {
            if(ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        public ActionResult view()
        {
            return View();
        }
    }
}