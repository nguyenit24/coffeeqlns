using CoffeeShopManagementSystem;
using CoffeeShopManagementSystem.DAO;
using QuanLyTruongHoc.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTruongHoc.GUI.UCS
{
    public partial class MyInfoEmployee : UserControl
    {
        private EmployeeDAO employeeDAO;
        private ShiftAssignment shiftAssignmentDAO;
        public MyInfoEmployee()
        {
            InitializeComponent();
            
            dtgphancong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgphancong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgphancong.MultiSelect = false;
            dtgphancong.ReadOnly = true;
            dtgphancong.RowHeadersVisible = false;
            dtgphancong.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dtgphancong.DefaultCellStyle.SelectionForeColor = Color.White;
            dtgphancong.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgphancong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgphancong.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgphancong.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dtgphancong.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dtgphancong.DefaultCellStyle.Padding = new Padding(5);
            dtgphancong.RowTemplate.Height = 30;
            dtgphancong.EnableHeadersVisualStyles = false;
            dtgphancong.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateGray;
            dtgphancong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dtgphancong.AllowUserToAddRows = false;
        }

        private void MyInfoEmployee_Load(object sender, EventArgs e)
        {
            employeeDAO = new EmployeeDAO();
            DataTable dt = employeeDAO.MyInfo();
            txtfullname.Text = dt.Rows[0]["FullName"].ToString();
            txtphone.Text = dt.Rows[0]["PhoneNumber"].ToString();
            txtaddr.Text = dt.Rows[0]["Address"].ToString();
            txtpos.Text = dt.Rows[0]["Position"].ToString();
            txtbasesa.Text = dt.Rows[0]["BaseSalary"].ToString();
            password.Text = dt.Rows[0]["Password"].ToString();
            lblid.Text = dt.Rows[0]["EmployeeID"].ToString();

            shiftAssignmentDAO = new ShiftAssignment();
            DataTable dt2 = shiftAssignmentDAO.MyShiftAssignment();
            dtgphancong.DataSource = dt2;
        }

      
        private void edit_Click_1(object sender, EventArgs e)
        {
            if (checkInput())
            {
                return;
            }
            int employeeId = int.Parse(lblid.Text);
            decimal salary = decimal.Parse(txtbasesa.Text);
            if (employeeDAO.UpdateEmployee(employeeId, txtfullname.Text, txtphone.Text, txtaddr.Text, txtpos.Text, salary, password.Text))
            {
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MyInfoEmployee_Load(sender, e);
            }
            else
            {
                MessageBox.Show("Cập nhật nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        public bool checkInput()
        {
            if (string.IsNullOrWhiteSpace(txtfullname.Text) ||
                string.IsNullOrWhiteSpace(txtphone.Text) ||
                string.IsNullOrWhiteSpace(txtaddr.Text) ||
                string.IsNullOrWhiteSpace(txtpos.Text) ||
                string.IsNullOrWhiteSpace(txtbasesa.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
            return false;

        }
    }
}
