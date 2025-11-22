using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication5_4.Models;

namespace WebApplication5_4.Controllers
{
    public class CustomerController : Controller
    {
        // GET: Customer
        public ActionResult Calculate()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Calculate(CustModel obj)
        {
            if (obj.TransactionMode == "Deposit")
                obj.NetBalance = obj.CurrentBalance + obj.TransactionAmount;
            else if (obj.TransactionMode == "Withdraw")
                obj.NetBalance = obj.CurrentBalance - obj.TransactionAmount;

            return View(obj);
        }
    }
}