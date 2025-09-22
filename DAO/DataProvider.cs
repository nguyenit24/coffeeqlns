using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoffeeShopManagementSystem.DAO
{
    public class DataProvider
    {
        private string connectionSTR;

        public DataProvider()
        {
            connectionSTR = $"Server=localhost;Database=coffeeqlns;User Id={Constant.UserName};Password={Constant.password}";
        }
        public void Logout()
        {
            SqlConnection.ClearAllPools();

            Constant.UserName = string.Empty;
            Constant.password = string.Empty;
        }

        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
     
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionSTR))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(query, con);
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } finally
            {
                
            }
            return dt;
        }

        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int data = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionSTR))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(query, con);
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    data = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return data;
        }

        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object result = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionSTR))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        result = cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return result;
        }
    }
}
