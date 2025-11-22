using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplicationexample4.Controllers
{
    public class AkhilaController : Controller
    {
        // GET: Akhila
        public string display1(string s)
        {
            return s;
        }
        public int display2(int a, int b)
        {
            return a+b;
        }
        public string display3(int id)
        {
            return "value:"+id;
        }
        public string display4(int id,string s)
        {
            string str = id +" "+ s;
            return str;
        }
        public string display5()
        {
            return "<h1>Sathya Technologies</h1>";
        }
        public JsonResult display6()
        {
            List<string> obj = new List<string>();
            obj.Add("india");
            obj.Add("china");
            obj.Add("japan");
            return Json(obj, JsonRequestBehavior.AllowGet);
        }
        public string display7(int?a)
        {
            return "value:"+a;
        }
    }
}