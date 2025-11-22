using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Login.Models;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Login.Models
{
    public class LoginRepository
    {
        public bool CheckUser(string Name, string Password)
        {
            string constr = ConfigurationManager.ConnectionStrings["getconn"].ToString();
            bool flag = false;
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand com = new SqlCommand("sp_login", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@Name", Name);
            com.Parameters.AddWithValue("@Password", Password);
            flag = Convert.ToBoolean(com.ExecuteScalar());
            con.Close();
            return flag;
        }

    }
}