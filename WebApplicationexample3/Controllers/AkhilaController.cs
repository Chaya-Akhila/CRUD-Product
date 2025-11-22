using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplicationexample3.Controllers
{
    public class AkhilaController : Controller
    {
        // GET: Akhila
        public ActionResult GetHelp()
        {
            return View();
        }
        public ActionResult GetHelp2()
        {
            return View("GetHelp");
        }
        public ActionResult GetExternalView()
        {
            return View("~/Views/Akhila/mypage.cshtml");
        }
    }
}