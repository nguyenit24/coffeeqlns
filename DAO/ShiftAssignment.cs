using CoffeeShopManagementSystem.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace QuanLyTruongHoc.DAO
{
    public class ShiftAssignment
    {
        private DataProvider dataProvider;

        public ShiftAssignment()
        {
            dataProvider = new DataProvider();
        }
        public DataTable XemDanhSachCaLamViec()
        {
            string query = "select * from vw_ShiftAssignment";
            return dataProvider.ExecuteQuery(query);
        }
        public DataTable FindShiftByEmployeeName(string name)
        {
            string query = $"select * from dbo.fn_FindShiftByEmployeeName(N'{name}')";
            return dataProvider.ExecuteQuery(query);
        }
        public int ThemPhanCong(string employeeId, string shiftId, DateTime date)
        {
            string query = "EXECUTE dbo.sp_AddShiftAssignment @EmployeeID , @ShiftID , @WorkDate";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EmployeeID", employeeId),
                new SqlParameter("@ShiftID", shiftId),
                new SqlParameter("@WorkDate", date)
            };
            return dataProvider.ExecuteNonQuery(query, parameters);
        }
        public int SuaPhanCong(int assignmentId, string employeeId, string shiftId, DateTime date)
        {
            string query = "EXECUTE dbo.sp_UpdateShiftAssignment @AssignmentID, @EmployeeID, @ShiftID, @WorkDate";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@AssignmentID", assignmentId),
            new SqlParameter("@EmployeeID", employeeId),
            new SqlParameter("@ShiftID", shiftId),
            new SqlParameter("@WorkDate", date)
            };
            return dataProvider.ExecuteNonQuery(query, parameters);
        }
        public int XoaPhanCong(int assignmentId)
        {
            string query = "EXECUTE dbo.sp_DeleteShiftAssignment @AssignmentID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@AssignmentID", assignmentId)
            };
            return dataProvider.ExecuteNonQuery(query, parameters);
        }

        public DataTable LayDanhSachNhanVien()
        {
            string query = "SELECT EmployeeID, FullName FROM Employee";
            return dataProvider.ExecuteQuery(query);
        }
        public DataTable CaLamViec()
        {
            string query = "SELECT * FROM Shift";
            return dataProvider.ExecuteQuery(query);
        }
        public DataTable MyShiftAssignment()
        {
            string query = "SELECT * FROM vw_MyShiftAssignment";
            return dataProvider.ExecuteQuery(query);
        }

    }
}
