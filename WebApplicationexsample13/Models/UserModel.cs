using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplicationexsample13.Models
{
    public class UserModel
    {
        public string username { get; set; }
        public string password { get; set; }
        public string confirmpassword { get; set; }
        public string city { get; set; }
        public string Gender { get; set; }
        public string Hobbies { get; set; }
        public bool Chat { get; set; }
        public bool Movies { get; set; }
        public bool sports { get; set; }
    }
}