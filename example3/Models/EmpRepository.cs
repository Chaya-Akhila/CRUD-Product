using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace example3.Models
{
    public class EmpRepository
    {
        string constr = ConfigurationManager.ConnectionStrings["getconn"].ToString();


        public bool CheckEmployee(string Name,string Password)
        {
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


        public void AddEmp(EmpModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_add1", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Empid", obj.EmpId);
                cmd.Parameters.AddWithValue("@Name", obj.Name);
                cmd.Parameters.AddWithValue("@Password", obj.Password);
                cmd.Parameters.AddWithValue("@City", obj.City);
                cmd.Parameters.AddWithValue("@Address", obj.Address);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Record already exists", ex);
            }
            finally
            {
                con.Close();
            }
        }
        public List<EmpModel>GetAllEmpDetails()
        {
            SqlConnection con = new SqlConnection(constr);
            List<EmpModel> obj = new List<EmpModel>();
            SqlCommand com = new SqlCommand("sp_view1", con);
            com.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();
            foreach (DataRow dr in dt.Rows)
            {
                obj.Add(new EmpModel()
                {
                    EmpId=Convert.ToInt32(dr["EmpId"]),
                    Name=Convert.ToString(dr["Name"]),
                    Password=Convert.ToString(dr["Password"]),
                    City=Convert.ToString(dr["City"]),
                    Address=Convert.ToString(dr["Address"])
                });
            }
            return obj;
        }
          public void UpdateEmployee(EmpModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand com = new SqlCommand("sp_update1", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@Empid", obj.EmpId);
            com.Parameters.AddWithValue("@Name", obj.Name);
            com.Parameters.AddWithValue("@Password", obj.Password);
            com.Parameters.AddWithValue("@City", obj.City);
            com.Parameters.AddWithValue("@Address", obj.Address);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }7
        public void DeleteEmployee(int Id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand com = new SqlCommand("sp_delete1", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@Empid",Id);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }
    }
}