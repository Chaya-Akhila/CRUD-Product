using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApplication27.Models;

namespace WebApplication27.Controllers
{
    public class EmployeeController : ApiController
    {
        GHIBATCH_DBEntities db = new GHIBATCH_DBEntities();
        public List<Employee> Get(string str = null)
        {
            List<Employee> emps;

            if (string.IsNullOrEmpty(str))
            {
                // If search string is empty or null → return all employees
                emps = db.Employees.ToList();
            }
            else
            {
                // Otherwise filter by name
                emps = db.Employees
                         .Where(temp => temp.EmpName.Contains(str))
                         .ToList();
            }

            return emps;
        }
        public string Post(Employee emp)
        {
            db.Employees.Add(emp);
            db.SaveChanges();
            return "successfully inserted";
        }
        public string Put(Employee emp)
        {
            Employee e = db.Employees.Where(temp => temp.EmpId==emp.EmpId).FirstOrDefault();
            e.EmpName = emp.EmpName;
            e.salary = emp.salary;
            db.SaveChanges();
            return "successfully updated";
        }
        public string Delete(int eno)
        {
            Employee e = db.Employees.Where(temp => temp.EmpId == eno).FirstOrDefault();
            db.Employees.Remove(e);
            db.SaveChanges();
            return "successfully Deleted";
        }
    }
}
