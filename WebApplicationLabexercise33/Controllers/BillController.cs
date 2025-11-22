using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplicationLabexercise33.Models;

namespace WebApplicationLabexercise33.Controllers
{
    public class BillController : Controller
    {
        // GET: Bill
        public ActionResult BillTotal()
        {
            return View();
        }
        [HttpPost]
        public ActionResult BillTotal(Cost obj)
        {
            obj.TotalAmount = obj.Price + obj.Quantity;
            return View(obj);
        }
    }
}