using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationlabexercise31.Models;

namespace WebApplicationlabexercise31.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Details()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Details(ClsInfo obj)
        {
            obj.Fullname = obj.Firstname + obj.Lastname;
            return View(obj);
        }
    }
}