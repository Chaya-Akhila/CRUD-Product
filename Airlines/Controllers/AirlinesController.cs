using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Airlines.Controllers
{
    public class AirlinesController : Controller
    {
        // GET: Airlines
        public ActionResult Index()
        {
            return View();
        }
    }
}