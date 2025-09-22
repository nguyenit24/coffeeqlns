using CoffeeShopManagementSystem.DAO;
using CoffeeShopManagementSystem.GUI.UCS;
using Guna.UI2.WinForms;
using QuanLyTruongHoc.GUI.UCS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoffeeShopManagementSystem
{
    public partial class frmmain : Form
    {
        private UserControl UserControl = null;
        string role = "";
        string username = "";

        public frmmain(string role, string username)
        {
            InitializeComponent();
            this.role = role;
            this.username = username;
            if (role == "EmployeeRole")
            {
               btnEmployee.Visible = false;

                btnChamcong.Visible = false;
                btnluong.Visible = false;
                btnluong.Visible = false;
                btnCaLamForm.Visible = false;
             
                lblPageTitle.Text = "Nhân Viên";
                lblUserName.Text = "Tài Khoản: " + username;
                if (UserControl != null)
                {
                    pnlContent.Controls.Remove(UserControl);
                    UserControl.Dispose();
                    UserControl = null;
                }
                UserControl = new MyInfoEmployee();
                pnlContent.Controls.Add(UserControl);
                UserControl.BringToFront();

            }
            else if (role == "HRManager")
            {
                lblPageTitle.Text = "Quản Lý Nhân Sự";
                lblUserName.Text = "Tài Khoản: " + username;
            }
            MessageBox.Show(Constant.UserName + " "+ Constant.password);
        }

        private void UpdateButtonPositions()
        {
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            UpdateButtonPositions();
        }

        private void guna2CircleButtonClose_MouseEnter(object sender, EventArgs e)
        {
        }

        private void guna2CircleButtonClose_MouseLeave(object sender, EventArgs e)
        {
        }

        private void guna2CircleButtonMinimize_MouseEnter(object sender, EventArgs e)
        {
        }

        private void guna2CircleButtonMinimize_MouseLeave(object sender, EventArgs e)
        {
           
        }

        private void guna2CircleButtonMaximize_MouseEnter(object sender, EventArgs e)
        {
           
        }

        private void guna2CircleButtonMaximize_MouseLeave(object sender, EventArgs e)
        {
          
        }

       
        private void guna2CircleButtonClose_Click(object sender, EventArgs e)
        {
            DataProvider dataProvider = new DataProvider();
            dataProvider.Logout();
            Application.Exit();
        }

        private void guna2CircleButtonMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void guna2CircleButtonMaximize_Click(object sender, EventArgs e)
        {
           
        }

     
       
        private void guna2PanelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
         
        }

        private void guna2PanelTitleBar_MouseMove(object sender, MouseEventArgs e)
        {
          
        }

        private void guna2PanelTitleBar_MouseUp(object sender, EventArgs e)
        {
       
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            if (UserControl != null)
            {
                pnlContent.Controls.Remove(UserControl);
                UserControl.Dispose();
                UserControl = null;
            }
            UserControl = new UCNhanVien();
            pnlContent.Controls.Add(UserControl);
            UserControl.BringToFront();
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            Constant.UserName = "";
            Constant.password = "";
            if (UserControl != null) {
                pnlContent.Controls.Remove(UserControl);
                UserControl.Dispose();
                UserControl = null;
            }
            this.Hide();
            frmLogin loginForm = new frmLogin();
            loginForm.ShowDialog();
            DataProvider dataProvider = new DataProvider();
            dataProvider.Logout();
            this.Close();
        }

        private void btnCaLamForm_Click(object sender, EventArgs e)
        { 
            if (UserControl != null)
            {
                pnlContent.Controls.Remove(UserControl);
                UserControl.Dispose();
                UserControl = null;
            }
            UserControl = new UCCaLamViec();
            pnlContent.Controls.Add(UserControl);
            UserControl.BringToFront();
            ((UCCaLamViec)UserControl).load_dataCaLamViec();
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            if (UserControl != null)
            {
                pnlContent.Controls.Remove(UserControl);
                UserControl.Dispose();
                UserControl = null;
            }
            UserControl = new ChamCong();
            pnlContent.Controls.Add(UserControl);
            UserControl.Dock = DockStyle.Fill;
            UserControl.BringToFront();

        }

        private void btnluong_Click(object sender, EventArgs e)
        {
            if (UserControl != null)
            {
                pnlContent.Controls.Remove(UserControl);
                UserControl.Dispose();
                UserControl = null;
            }
            UserControl = new BangLuong();
            pnlContent.Controls.Add(UserControl);
            UserControl.Dock = DockStyle.Fill;
            UserControl.BringToFront();
        }

        private void btnChamcong_Click(object sender, EventArgs e)
        {
            if (UserControl != null)
            {
                pnlContent.Controls.Remove(UserControl);
                UserControl.Dispose();
                UserControl = null;
            }
            UserControl = new ChamCong();
            pnlContent.Controls.Add(UserControl);
            UserControl.Dock = DockStyle.Fill;
            UserControl.BringToFront();
        }

        
    }
}