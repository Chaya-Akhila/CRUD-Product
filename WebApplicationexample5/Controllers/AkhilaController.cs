using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplicationexample5.Controllers
{
    public class AkhilaController : Controller
    {
        // GET: Akhila
        public ActionResult display(int id)
        {
            return View(id);
        }
        public ActionResult print(int b)
        {
            return View(b);
        }
    }
}