using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Product_crud.Models;

namespace Product_crud.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddProduct(ProModel obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ProRepository s = new ProRepository();
                    s.AddProduct(obj);
                    return RedirectToAction("GetAllProDetails");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Msg = ex.Message;
                return View();
            }
            return View();
        }

        public ActionResult GetAllProDetails()
        {
            ProRepository obj = new ProRepository();
            ModelState.Clear();
            return View(obj.GetAllProduct());
        }

        public ActionResult EditProDetails(int pid)
        {
            ProRepository obj = new ProRepository();
            return View(obj.GetAllProduct().Find(Pro => Pro.Pid == pid));
        }

        [HttpPost]
        public ActionResult EditProDetails(ProModel obj)
        {
            if (ModelState.IsValid)
            {
                ProRepository s1 = new ProRepository();
                s1.UpdateProduct(obj);
                return RedirectToAction("GetAllProDetails");
            }
            return View();
        }

        public ActionResult DeletePro(int Pid)
        {
            if (ModelState.IsValid)
            {
                ProRepository s = new ProRepository();
                s.DeleteProduct(Pid);
                return RedirectToAction("GetAllProDetails");
            }
            return View();
        }
    }
}
