using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace Product_crud.Models
{
    public class ProRepository
    {

        //Create
        string constr = ConfigurationManager.ConnectionStrings["getconn"].ToString();

        public void AddProduct(ProModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_create", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Pid", obj.Pid);
                cmd.Parameters.AddWithValue("@Pname", obj.Pname);
                cmd.Parameters.AddWithValue("@Price", obj.Price);
                cmd.Parameters.AddWithValue("@Rating", obj.Rating);
                cmd.Parameters.AddWithValue("@Mfgplace", obj.Mfgplace);
                cmd.Parameters.AddWithValue("@Mfgdate", obj.Mfgdate);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Record Altready Exists", ex);
            }
            finally
            {
                con.Close();
            }
        }

        //Display
        public List<ProModel> GetAllProduct()
        {
            SqlConnection con = new SqlConnection(constr);
            List<ProModel> obj = new List<ProModel>();
            SqlCommand com = new SqlCommand("sp_display", con);
            com.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();
            foreach (DataRow dr in dt.Rows)
            {
                obj.Add(new ProModel()
                {
                    Pid = Convert.ToInt32(dr["Pid"]),
                    Pname = Convert.ToString(dr["Pname"]),
                    Price = Convert.ToDouble(dr["Price"]),
                    Rating = Convert.ToInt32(dr["Rating"]),
                    Mfgplace = Convert.ToString(dr["Mfgplace"]),
                    Mfgdate = Convert.ToDateTime(dr["Mfgdate"]),
                });
            }
            return obj;
        }

        //Update
        public void UpdateProduct(ProModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("sp_update", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PId", obj.Pid);
            cmd.Parameters.AddWithValue("@PName", obj.Pname);
            cmd.Parameters.AddWithValue("@Price", obj.Price);
            cmd.Parameters.AddWithValue("@Rating", obj.Rating);
            cmd.Parameters.AddWithValue("@MfgPlace", obj.Mfgplace);
            cmd.Parameters.AddWithValue("@MfgDate", obj.Mfgdate);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteProduct(int PId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("sp_delete", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PId", PId);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}