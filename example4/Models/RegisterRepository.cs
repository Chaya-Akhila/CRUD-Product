using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

namespace example4.Models
{
    public class RegisterRepository
    {
        public void AddUser(RegisterModel obj)
        {

            string constr = ConfigurationManager.ConnectionStrings["getconn"].ToString();

            SqlConnection cn = new SqlConnection(constr);
            SqlCommand cm = new SqlCommand("sp_add2", cn);
            cm.CommandType = System.Data.CommandType.StoredProcedure;

            cm.Parameters.AddWithValue("@Username", obj.Username);
            cm.Parameters.AddWithValue("@Password", obj.Password);
            cm.Parameters.AddWithValue("@City", obj.City);
            cm.Parameters.AddWithValue("@Gender", obj.Gender);
            cm.Parameters.AddWithValue("@Chat", obj.Chat);
            cm.Parameters.AddWithValue("@Movies", obj.Movies);
            cm.Parameters.AddWithValue("@Sports", obj.Sports);

            cn.Open();
            cm.ExecuteNonQuery();
            cn.Close();
        }
    }
}

