using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace Ado23.Models
{
    public class EmpContext:DbContext
    {
        public EmpContext():base("con1")
        {

        }
        public DbSet<Employee> Employees { get; set; }
    }
}