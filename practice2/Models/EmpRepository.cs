using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace practice2.Models
{
    public class EmpRepository
    {
        string constr = ConfigurationManager.ConnectionStrings["getconn"].ToString();

        public bool CheckUser(string tName,string tPassword)
        {
            SqlConnection con = new SqlConnection(constr);
            bool flag = false;
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_login", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", tName);
            cmd.Parameters.AddWithValue("@Password", tPassword);
            flag = Convert.ToBoolean(cmd.ExecuteScalar());
            con.Close();
            return flag;
        }



        public void AddEmployee(EmpModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_add1", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmpId", obj.EmpId);
            cmd.Parameters.AddWithValue("@Name", obj.Name);
            cmd.Parameters.AddWithValue("@Password", obj.Password);
            cmd.Parameters.AddWithValue("@City", obj.City);
            cmd.Parameters.AddWithValue("@Address", obj.Address);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public List<EmpModel> GetallEmpDetails()
        {
            SqlConnection con = new SqlConnection(constr);
            List<EmpModel> obj = new List<EmpModel>();
            SqlCommand cmd = new SqlCommand("sp_view1", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();
            foreach(DataRow dr in dt.Rows)
            {
                obj.Add(new EmpModel()
                {
                    EmpId = Convert.ToInt32(dr["EmpId"]),
                    Name = Convert.ToString(dr["Name"]),
                    Password = Convert.ToString(dr["Password"]),
                    City = Convert.ToString(dr["City"]),
                    Address = Convert.ToString(dr["Address"]),

                });
            }
            return (obj);

        }
        public void UpdateEmp(EmpModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_update1", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmpId", obj.EmpId);
            cmd.Parameters.AddWithValue("@Name", obj.Name);
            cmd.Parameters.AddWithValue("@Password", obj.Password);
            cmd.Parameters.AddWithValue("@City", obj.City);
            cmd.Parameters.AddWithValue("@Address", obj.Address);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void DeleteEmp(int EmpId)
        {
            SqlConnection con = new SqlConnection(constr);
            List<EmpModel> obj = new List<EmpModel>();
            SqlCommand cmd = new SqlCommand("sp_delete1", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmpId", EmpId);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}