
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CoffeeShopManagementSystem.DAO;
namespace CoffeeShopManagementSystem.GUI.UCS
{
    public partial class UCNhanVien : UserControl
    {
        private EmployeeDAO employeeDAO;
        
        private void UCNhanVien_Load(object sender, EventArgs e)
        {
            dgvEmployee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
           
            dgvEmployee.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvEmployee.RowTemplate.Height = 35;

            employeeDAO = new EmployeeDAO();
            load_dataNhanVien();
        }
        public UCNhanVien()
        {
            InitializeComponent();
        }

        public void load_dataNhanVien()
        {
            DataTable dt = employeeDAO.GetEmployeeInfo();
            dgvEmployee.DataSource = dt;    
        }

        private void add_Click(object sender, EventArgs e)
        {
            if (checkInput())
            {
                return;
            }
            DateTime currentDate = DateTime.Now;
            String hireDateString = currentDate.ToString("yyyy-MM-dd");
            decimal salary = decimal.Parse(txtbasesa.Text);
            if (employeeDAO.AddEmployee(txtfullname.Text, txtphone.Text, txtaddr.Text, txtpos.Text, salary, hireDateString,password.Text))
            {
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_dataNhanVien();
            }
            else
            {
                MessageBox.Show("Thêm nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvEmployee_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployee.Rows[e.RowIndex];
                lblid.Text = row.Cells["ID"].Value.ToString();
                lblnv.Visible = true;
                lblid.Visible = true;
                txtfullname.Text = row.Cells["FullName"].Value.ToString();
                txtphone.Text = row.Cells["Phone"].Value.ToString();
                txtaddr.Text = row.Cells["Addr"].Value.ToString();
                txtpos.Text = row.Cells["Pos"].Value.ToString();
                txtbasesa.Text = row.Cells["BaseSalary"].Value.ToString();
                password.Text = row.Cells["Password"].Value.ToString();
            } else
            {
                refesh();
            }
        }

        private void edit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblid.Text))
            {

                MessageBox.Show("Vui lòng chọn nhân viên để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (checkInput())
            {
                return;
            }
            int employeeId = int.Parse(lblid.Text);
            decimal salary = decimal.Parse(txtbasesa.Text);
            if (employeeDAO.UpdateEmployee(employeeId, txtfullname.Text, txtphone.Text, txtaddr.Text, txtpos.Text, salary,password.Text))
            {
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_dataNhanVien();
            }
            else
            {
                MessageBox.Show("Cập nhật nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblid.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int employeeId = int.Parse(lblid.Text);
            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                if (employeeDAO.DeleteEmployee(employeeId))
                {
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    load_dataNhanVien();
                    refesh();
                }
                else
                {
                    MessageBox.Show("Xóa nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        public void refesh()
        {
            lblid.Text = "";
            lblid.Visible = false;
            lblnv.Visible = false;
            txtfullname.Text = "";
            txtphone.Text = "";
            txtaddr.Text = "";
            txtpos.Text = "";
            txtbasesa.Text = "";
            password.Text = "";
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

        private void dgvEmployee_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
