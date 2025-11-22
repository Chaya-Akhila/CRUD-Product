using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication5_4.Models
{
    public class CustModel
    {
        public string CustomerName { get; set; }
        public double CurrentBalance { get; set; }
        public double TransactionAmount { get; set; }
        public String TransactionMode { get; set; }
        public double NetBalance { get; set; }

    }
}