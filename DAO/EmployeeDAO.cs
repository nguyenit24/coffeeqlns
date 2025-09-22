using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagementSystem.DAO
{
    public class EmployeeDAO
    {
        private DataProvider dataProvider;

        public EmployeeDAO()
        {
            dataProvider = new DataProvider();
        }

        public DataTable GetAllEmployees()
        {
            string query = "SELECT * FROM Employee";
            return dataProvider.ExecuteQuery(query);
        }

        public bool AddEmployee(string fullName, string phone, string address, string position, decimal salary, String hireDate,string password)
        {
            string query = @"INSERT INTO Employee (FullName, PhoneNumber, Address, Position, BaseSalary, HireDate, Password)
                             VALUES (@FullName, @Phone, @Address, @Position, @Salary, @HireDate,@Password)";
            SqlParameter[] parameters = {
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@Address", address),
                new SqlParameter("@Position", position),
                new SqlParameter("@Salary", salary),
                new SqlParameter("@HireDate", hireDate),
                new SqlParameter("@Password", password)
            };

            return dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }
        public bool UpdateEmployee(int employeeId, string fullName, string phone,
                                   string address, string position, decimal salary,string password)
        {
            string query = "EXEC sp_UpdateEmployee @EmployeeID, @FullName, @Phone, @Address, @Position, @Salary, @Password";

            SqlParameter[] parameters = {
                new SqlParameter("@EmployeeID", employeeId),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@Address", address),
                new SqlParameter("@Position", position),
                new SqlParameter("@Salary", salary),
                new SqlParameter("@Password", password)
            };

            return dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteEmployee(int employeeId)
        {
            string query = "EXEC sp_DeleteEmployee @EmployeeID";
            SqlParameter[] parameters = {
                new SqlParameter("@EmployeeID", employeeId)
            };

            return dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }
        public DataTable GetEmployeeInfo()
        {
            string query = "SELECT * FROM vw_EmployeeInfo";
            return dataProvider.ExecuteQuery(query);
        }
        public DataTable MyInfo()
        {
            string query = "SELECT * FROM vw_MyInfo";
            return dataProvider.ExecuteQuery(query);
        }
    }
}
