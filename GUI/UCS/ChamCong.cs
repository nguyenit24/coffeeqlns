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

namespace CoffeeShopManagementSystem.GUI.UCS
{
    public partial class ChamCong : UserControl
    {
        private Attendance attendance;
        public ChamCong()
        {
            InitializeComponent();
            dtgChamCong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgChamCong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgChamCong.MultiSelect = false;
            dtgChamCong.ReadOnly = true;
            dtgChamCong.RowHeadersVisible = false;
            dtgChamCong.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dtgChamCong.DefaultCellStyle.SelectionForeColor = Color.White;
            dtgChamCong.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgChamCong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgChamCong.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgChamCong.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dtgChamCong.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dtgChamCong.DefaultCellStyle.Padding = new Padding(5);
            dtgChamCong.RowTemplate.Height = 30;
            dtgChamCong.EnableHeadersVisualStyles = false;
            dtgChamCong.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateGray;
            dtgChamCong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dtgChamCong.AllowUserToAddRows = false;
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void ChamCong_Load(object sender, EventArgs e)
        {
            attendance = new Attendance();
            LoadData();
            LoadCombobox();
        }

        public void LoadData()
        {
            dtgChamCong.DataSource = attendance.XemDanhSachChamCong();
        }

        private void cbcalam_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShiftAssignment shiftAssignment = new ShiftAssignment();
            DataTable dt2 = shiftAssignment.CaLamViec();
            foreach (DataRow row in dt2.Rows)
            {

                if (cbcalam.SelectedValue.ToString() == row["ShiftID"].ToString())
                {
                    txttg.Text = row["StartTime"].ToString() + " - " + row["EndTime"];
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dtpTime_ValueChanged(object sender, EventArgs e)
        {

        }

        public void LoadCombobox()
        {
            ShiftAssignment shiftAssignment = new ShiftAssignment();
            DataTable dt = shiftAssignment.LayDanhSachNhanVien();
            dt.Columns.Add("FullInfo", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                row["FullInfo"] = row["FullName"].ToString() + " - " + row["EmployeeID"].ToString();
            }
            cbnhanvien.DataSource = dt;
            cbnhanvien.ValueMember = "EmployeeID";
            cbnhanvien.DisplayMember = "FullInfo";
            DataTable dt2 = shiftAssignment.CaLamViec();
            cbcalam.DataSource = dt2;
            cbcalam.ValueMember = "ShiftID";
            cbcalam.DisplayMember = "ShiftName";
        }

        private void btncheckin_Click(object sender, EventArgs e)
        {
            DateTime selectedTime = dtpime.Value;
            TimeSpan timeOnly = selectedTime.TimeOfDay;
            if (attendance.CheckIn(cbnhanvien.SelectedValue.ToString(),cbcalam.SelectedValue.ToString(),timeOnly,dtpWorkDate.Value) > 0)
            {
                MessageBox.Show("Chấm công vào thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Chấm công vào thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadData();
        }

        private void btncheckout_Click(object sender, EventArgs e)
        {
            DateTime selectedTime = dtpime.Value;
            TimeSpan timeOnly = selectedTime.TimeOfDay;
            if (attendance.CheckOut(cbnhanvien.SelectedValue.ToString(), cbcalam.SelectedValue.ToString(), timeOnly, dtpWorkDate.Value) > 0)
            {
                MessageBox.Show("Chấm công ra thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Chấm công ra thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadData();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {

        }

        private void dtgChamCong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgChamCong.Rows[e.RowIndex];
                string id = row.Cells["AttendanceID"].Value.ToString();
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa bản ghi chấm công này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (attendance.XoaChamCong(int.Parse(id)) > 0)
                    {
                        MessageBox.Show("Xóa bản ghi chấm công thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Xóa bản ghi chấm công thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }        
        }
    }
}
