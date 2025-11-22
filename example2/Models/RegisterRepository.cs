using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace example2.Models
{
    public class RegisterRepository
    {
        public void AddUser(RegisterModel obj)
        {
            string constr = ConfigurationManager.ConnectionStrings["getconn"].ToString();
            SqlConnection con = new SqlConnection(constr);
            SqlCommand com = new SqlCommand("prc_add", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@tusername",obj.Username);
            com.Parameters.AddWithValue("@tpwd",obj.password);
            com.Parameters.AddWithValue("@temail",obj.Email);
            com.Parameters.AddWithValue("@tphone",obj.Phone);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }
    }
}