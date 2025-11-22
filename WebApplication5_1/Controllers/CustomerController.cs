using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication5_1.Models;

namespace WebApplication5_1 .Controllers
{
    public class CustomerController : Controller
    {
        // GET: Customer
        public ActionResult Calculate()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Calculate(CustomerModel obj)
        {
            obj.Units = obj.SRNumber - obj.ERNumber;

            int rate = 0;
            if (obj.SlabType == "Industry")
                rate = 5;
            else if (obj.SlabType == "Commercial")
                rate = 4;
            else if (obj.SlabType == "Residence")
                rate = 3;

            obj.TotalBill = obj.Units * rate;

            return View(obj);
        }
    }
}