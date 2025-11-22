using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication9.Controllers
{
    public class AkhilaController : Controller
    {
        // GET: Akhila
        public ActionResult index()
        { 
            return View();
        }

        public ActionResult create()
        {
            return View();
        }
    }
}