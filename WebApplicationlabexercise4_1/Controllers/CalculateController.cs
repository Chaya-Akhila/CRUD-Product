using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationlabexercise4_1.Models;

namespace WebApplicationlabexercise4_1.Controllers
{
    public class CalculateController : Controller
    {
        // GET: Calculate
        public ActionResult Calculate()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Calculate(Stu model)
        {
            model.Total = model.Marks1 + model.Marks2 + model.Marks3;
            model.Percentage = model.Total / 3.0;
            return View(model);
        }
    }
}