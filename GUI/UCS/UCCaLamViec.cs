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
    public partial class UCCaLamViec : UserControl
    {
        private ShiftAssignment shiftAssignment;
        public UCCaLamViec()
        {
            InitializeComponent();
            dtgCaLamViec.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgCaLamViec.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgCaLamViec.MultiSelect = false;
            dtgCaLamViec.ReadOnly = true;
            dtgCaLamViec.RowHeadersVisible = false;
            dtgCaLamViec.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dtgCaLamViec.DefaultCellStyle.SelectionForeColor = Color.White;
            dtgCaLamViec.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgCaLamViec.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgCaLamViec.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgCaLamViec.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dtgCaLamViec.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dtgCaLamViec.DefaultCellStyle.Padding = new Padding(5);
            dtgCaLamViec.RowTemplate.Height = 30;
            dtgCaLamViec.EnableHeadersVisualStyles = false;
            dtgCaLamViec.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateGray;
            dtgCaLamViec.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dtgCaLamViec.AllowUserToAddRows = false;
        }
        public void LoadCombobox()
        {
           DataTable dt = shiftAssignment.LayDanhSachNhanVien();
            dt.Columns.Add("FullInfo", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                row["FullInfo"] = row["FullName"].ToString() + " - " + row["EmployeeID"].ToString();
            }
            cbEmployee.DataSource = dt;
            cbEmployee.ValueMember = "EmployeeID";
            cbEmployee.DisplayMember = "FullInfo";
            DataTable dt2 = shiftAssignment.CaLamViec();
            cbcalam.DataSource = dt2;
            cbcalam.ValueMember = "ShiftID";
            cbcalam.DisplayMember = "ShiftName";
        }
        private void UCCaLamViec_Load(object sender, EventArgs e)
        {
            shiftAssignment = new ShiftAssignment();
            LoadCombobox();
            dtgCaLamViec.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        public void load_dataCaLamViec()
        {
            dtgCaLamViec.DataSource = shiftAssignment.XemDanhSachCaLamViec();
 
        }

        private void txtfindbynameemp_TextChanged(object sender, EventArgs e)
        {
            string name = txtfindbynameemp.Text;
            dtgCaLamViec.DataSource = shiftAssignment.FindShiftByEmployeeName(name);
        }

        private void cbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void add_Click(object sender, EventArgs e)
        {
            shiftAssignment = new ShiftAssignment();
            string employeeId = cbEmployee.SelectedValue.ToString();
            string shiftId = cbcalam.SelectedValue.ToString();
            string date = txtdate.Text;
            if(shiftAssignment.ThemPhanCong(employeeId, shiftId, DateTime.Parse(date)) > 0)
            {
                MessageBox.Show("Thêm phân công thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_dataCaLamViec();
            }
            else
            {
                MessageBox.Show("Thêm phân công thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbcalam_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt2 = shiftAssignment.CaLamViec();
            foreach (DataRow row in dt2.Rows)
            {
              
                if (cbcalam.SelectedValue.ToString() == row["ShiftID"].ToString())
                {
                    txttg.Text = row["StartTime"].ToString() + " - " + row["EndTime"];
                }
            }
        }

        private void edit_Click(object sender, EventArgs e)
        {
            if (txtid.Text == "")
            {
                MessageBox.Show("Vui lòng chọn phân công cần sửa", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetValues();
                return;
            }
            int assignmentId = int.Parse(txtid.Text);
            string employeeId = cbEmployee.SelectedValue.ToString();
            string shiftId = cbcalam.SelectedValue.ToString();
            string date = txtdate.Text;
            if (shiftAssignment.SuaPhanCong(assignmentId, employeeId, shiftId, DateTime.Parse(date)) > 0)
            {
                MessageBox.Show("Sửa phân công thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_dataCaLamViec();
            }
            else
            {
                MessageBox.Show("Sửa phân công thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgCaLamViec_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgCaLamViec.Rows[e.RowIndex];
                if (row.Cells["AssignmentID"].Value != null)
                {
                    cbEmployee.SelectedValue = row.Cells["EmployeeID"].Value.ToString();
                    cbcalam.SelectedValue = row.Cells["ShiftID"].Value.ToString();
                    txtdate.Text = Convert.ToDateTime(row.Cells["WorkDate"].Value).ToString("dd/MM/yyyyy");
                    txttg.Text = row.Cells["StartTime"].Value.ToString() + " - " + row.Cells["EndTime"].Value.ToString();
                    txtid.Text = row.Cells["AssignmentID"].Value.ToString();
                    lblid.Visible = true;
                    txtid.Visible = true;
                }
            }
        }
        public void ResetValues()
        {
            cbEmployee.SelectedIndex = 0;
            cbcalam.SelectedIndex = 0;
            txtdate.Text = "";
            txttg.Text = "";
            lblid.Visible = false;
            txtid.Visible = false;
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if(lblid.Text == "")
            {
                MessageBox.Show("Vui lòng chọn phân công cần xóa", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetValues();
                return;
            }
            int assignmentId = int.Parse(txtid.Text);
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phân công này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (shiftAssignment.XoaPhanCong(assignmentId) > 0)
                {
                    MessageBox.Show("Xóa phân công thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    load_dataCaLamViec();
                }
                else
                {
                    MessageBox.Show("Xóa phân công thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dtgCaLamViec_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void reload_Click(object sender, EventArgs e)
        {
            ResetValues();
            load_dataCaLamViec();
        }
    }
}
