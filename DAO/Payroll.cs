using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagementSystem.DAO
{
    public class Payroll
    {
        private DataProvider dataProvider;
        public Payroll()
        {
            dataProvider = new DataProvider();
        }
        public DataTable XemBangLuong(string name, string month, string year)
        {
            string query = "SELECT * FROM dbo.fn_FindPayroll(@EmployeeName, @Month, @Year)";

            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@EmployeeName", (object)name ?? DBNull.Value),
            new SqlParameter("@Month", (object)month ?? DBNull.Value),
            new SqlParameter("@Year", (object)year ?? DBNull.Value)
                };

            return dataProvider.ExecuteQuery(query, parameters);
        }
    }
}
