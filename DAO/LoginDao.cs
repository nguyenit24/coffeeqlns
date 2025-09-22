using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoffeeShopManagementSystem.DAO
{
    public class LoginDAO
    {
        private DataProvider dataProvider;
        public string Login(string username, string password)
        {
            Constant.UserName = "sa";
            Constant.password = "123";
            dataProvider = new DataProvider();
            string sqlQuery = "SELECT dbo.fn_LoginAndGetRole(@username, @password)";
            //MessageBox.Show(username + " " + password);
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@username", username),
                new SqlParameter("@password", password)
            };
            return dataProvider.ExecuteScalar(sqlQuery, parameters)?.ToString();
        }
    }
}
