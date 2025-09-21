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
    public class Attendance
    {
        private DataProvider dataProvider;
        public Attendance()
        {
            dataProvider = new DataProvider();
        }
        public DataTable XemDanhSachChamCong()
        {
            string query = "select * from vw_Attendance";
            return dataProvider.ExecuteQuery(query);
        }

        public int CheckIn(string employeeId, string shiftID, TimeSpan time, DateTime date)
        {

            string query = "EXECUTE sp_EmployeeCheckIn @EmployeeID  , @WorkDate , @ShiftID , @CheckIn";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EmployeeID", int.Parse(employeeId)),
                   new SqlParameter("@WorkDate", date.Date),
                new SqlParameter("@ShiftID", int.Parse(shiftID)),
                new SqlParameter("@CheckIn", time),
             
            };
            return dataProvider.ExecuteNonQuery(query, parameters);
        }
        public int CheckOut(string employeeId, string shiftID, TimeSpan time, DateTime date)
        {

            string query = "EXECUTE sp_EmployeeCheckOut  @EmployeeID  , @WorkDate , @ShiftID , @CheckOut";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EmployeeID", int.Parse(employeeId)),
                  new SqlParameter("@WorkDate", date.Date),
                new SqlParameter("@ShiftID", int.Parse(shiftID)),
                new SqlParameter("@CheckOut", time)
              
            };
            return dataProvider.ExecuteNonQuery(query, parameters);
        }
        public int XoaChamCong(int attendanceId)
        {
            string query = "EXECUTE sp_DeleteAttendance @AttendanceID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@AttendanceID", attendanceId)
            };
            return dataProvider.ExecuteNonQuery(query, parameters);
        }
    }
}
