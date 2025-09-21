using CoffeeShopManagementSystem.DAO;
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
    public partial class BangLuong : UserControl
    {
        private Payroll payrollDAO;
        public BangLuong()
        {
            InitializeComponent();
            dtgPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgPayroll.MultiSelect = false;
            dtgPayroll.ReadOnly = true;
            dtgPayroll.RowHeadersVisible = false;
            dtgPayroll.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dtgPayroll.DefaultCellStyle.SelectionForeColor = Color.White;
            dtgPayroll.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgPayroll.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgPayroll.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dtgPayroll.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dtgPayroll.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dtgPayroll.DefaultCellStyle.Padding = new Padding(5);
            dtgPayroll.RowTemplate.Height = 30;
            dtgPayroll.EnableHeadersVisualStyles = false;
            dtgPayroll.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateGray;
            dtgPayroll.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dtgPayroll.AllowUserToAddRows = false;
        }

        private void BangLuong_Load(object sender, EventArgs e)
        {
            LoadMonths();
            load_dataBangLuong();
        }

        private void LoadMonths()
        {
            cbMonth.Items.Clear();
            cbMonth.Items.Add("All");
            for (int i = 1; i <= 12; i++)
            {
                cbMonth.Items.Add(i.ToString());
            }
            cbMonth.SelectedIndex = 0; 
        }

        private void btnfind_Click(object sender, EventArgs e)
        {
            try
            {
               
                string fullname = string.IsNullOrWhiteSpace(txtEmployeeName.Text) ? null : txtEmployeeName.Text.Trim();
                string month = cbMonth.SelectedItem.ToString() == "All" ? null : cbMonth.SelectedItem.ToString();
                string year = string.IsNullOrWhiteSpace(txtyear.Text) ? null : txtyear.Text.Trim();
                payrollDAO = new Payroll();
                DataTable dt = payrollDAO.XemBangLuong(fullname, month, year);
                dtgPayroll.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        private void load_dataBangLuong()
        {
            payrollDAO = new Payroll();
            DataTable dt = payrollDAO.XemBangLuong(null,null,null);
            dtgPayroll.DataSource = dt;
        }

        private void btnreload_Click(object sender, EventArgs e)
        {
            load_dataBangLuong();
            txtEmployeeName.Clear();
            cbMonth.SelectedIndex = 0;
            txtyear.Clear();
        }
    }
}
