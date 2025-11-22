using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication5_1.Models
{
    public class CustomerModel
    {
        public string CustomerName { get; set; }

        public int SRNumber { get; set; }
        public int ERNumber { get; set; }
        public string SlabType { get; set; }
        public bool Industry { get; set; }
        public bool CommercialComplex { get; set; }
        public bool Residence { get; set; }
        public double Units { get; set; }
        public double TotalBill { get; set; }
    }
}