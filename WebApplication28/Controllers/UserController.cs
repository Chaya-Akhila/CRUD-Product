using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication28.Models;
using System.Data.Entity;

namespace WebApplication28.Controllers
{
    public class UserController : Controller
    {
        GHIBATCH_DBEntities obj = new GHIBATCH_DBEntities();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Create()
        {
            var temp = obj.Countries.ToList<Country>();
            ViewBag.CountriesList = temp;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Users2 s)
        {
            if(ModelState.IsValid)
            {
                var b = obj.Entry(s);
                b.State = EntityState.Added;
                obj.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }
        public ActionResult CheckUsername(string Username)
        {
            bool IsValid;
            var results = obj.Users2.SingleOrDefault<Users2>(b=>b.Username == Username);
            if (results == null)
                IsValid = true;//Valid
            else
                IsValid = false;//Invalid
            return Json(IsValid, JsonRequestBehavior.AllowGet);
        }
    }
}