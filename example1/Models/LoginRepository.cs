using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace example1.Models
{
    public class LoginRepository
    {
        public bool checkUser(string tusername,string tpassword)
        {
            string constr = ConfigurationManager.ConnectionStrings["getconn"].ToString();
            bool flag = false;
            SqlConnection cn = new SqlConnection(constr);
            cn.Open();
            SqlCommand com = new SqlCommand("prc_Users", cn);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@v_uid", tusername);
            com.Parameters.AddWithValue("@v_pwd", tpassword);
            flag = Convert.ToBoolean(com.ExecuteScalar());
            cn.Close();
            return flag;

        }
    }
}