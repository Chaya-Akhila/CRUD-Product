using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApplication26.Models;

namespace WebApplication26.Controllers
{
    public class EmployeeController : ApiController
    {
        public List<Employee>Get()
        {
            GHIBATCH_DBEntities db = new GHIBATCH_DBEntities();
            List<Employee> emps = db.Employees.ToList();
            return emps;
        }
    }
}
