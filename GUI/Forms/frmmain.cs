using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using CoffeeShopManagementSystem.GUI.UCS;
using QuanLyTruongHoc.GUI.UCS;

namespace CoffeeShopManagementSystem
{
    public partial class frmmain : Form
    {
        //private Color closeButtonColor = Color.FromArgb(205, 92, 92);     
        //private Color maximizeButtonColor = Color.FromArgb(210, 180, 140); 
        //private Color minimizeButtonColor = Color.FromArgb(160, 190, 120); 

        private UserControl UserControl = null;

        public frmmain()
        {
            InitializeComponent();

            //guna2CircleButtonClose.Parent = pnlTitleBar;
            //guna2CircleButtonMinimize.Parent = pnlTitleBar;
            //guna2CircleButtonMaximize.Parent = pnlTitleBar;

            //guna2CircleButtonClose.FillColor = closeButtonColor;
            //guna2CircleButtonMinimize.FillColor = minimizeButtonColor;
            //guna2CircleButtonMaximize.FillColor = maximizeButtonColor;

            //guna2CircleButtonClose.Visible = true;
            //guna2CircleButtonMinimize.Visible = true;
            //guna2CircleButtonMaximize.Visible = true;

            //UpdateButtonPositions();

            //this.Resize += new EventHandler(Form1_Resize);
        }

        private void UpdateButtonPositions()
        {
            //guna2CircleButtonMinimize.Location = new Point(pnlTitleBar.Width - 90, 5);
            //guna2CircleButtonMaximize.Location = new Point(pnlTitleBar.Width - 60, 5);
            //guna2CircleButtonClose.Location = new Point(pnlTitleBar.Width - 30, 5);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            UpdateButtonPositions();
        }

        private void guna2CircleButtonClose_MouseEnter(object sender, EventArgs e)
        {
            //guna2CircleButtonClose.FillColor = LightenColor(closeButtonColor, 0.2f);
        }

        private void guna2CircleButtonClose_MouseLeave(object sender, EventArgs e)
        {
            //guna2CircleButtonClose.FillColor = closeButtonColor;
        }

        private void guna2CircleButtonMinimize_MouseEnter(object sender, EventArgs e)
        {
            //guna2CircleButtonMinimize.FillColor = LightenColor(minimizeButtonColor, 0.2f);
        }

        private void guna2CircleButtonMinimize_MouseLeave(object sender, EventArgs e)
        {
            //guna2CircleButtonMinimize.FillColor = minimizeButtonColor;
        }

        private void guna2CircleButtonMaximize_MouseEnter(object sender, EventArgs e)
        {
            //guna2CircleButtonMaximize.FillColor = LightenColor(maximizeButtonColor, 0.2f);
        }

        private void guna2CircleButtonMaximize_MouseLeave(object sender, EventArgs e)
        {
            //guna2CircleButtonMaximize.FillColor = maximizeButtonColor;
        }

        private Color LightenColor(Color color, float factor)
        {
            int r = (int)Math.Min(255, color.R + (255 - color.R) * factor);
            int g = (int)Math.Min(255, color.G + (255 - color.G) * factor);
            int b = (int)Math.Min(255, color.B + (255 - color.B) * factor);
            return Color.FromArgb(r, g, b);
        }

        // Các sự kiện điều khiển nút
        private void guna2CircleButtonClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2CircleButtonMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void guna2CircleButtonMaximize_Click(object sender, EventArgs e)
        {
            //if (this.WindowState == FormWindowState.Normal)
            //{
            //    this.WindowState = FormWindowState.Maximized;
            //}
            //else
            //{
            //    this.WindowState = FormWindowState.Normal;
            //}
        }

        // Di chuyển Form bằng Guna2Panel
        private bool isDragging = false;
        private Point startPoint;

        private void guna2PanelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            //if (e.Button == MouseButtons.Left)
            //{
            //    isDragging = true;
            //    startPoint = new Point(e.X, e.Y);
            //}
        }

        private void guna2PanelTitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            //if (isDragging)
            //{
            //    Point p = PointToScreen(e.Location);
            //    this.Location = new Point(p.X - startPoint.X, p.Y - startPoint.Y);
            ////}
        }

        private void guna2PanelTitleBar_MouseUp(object sender, EventArgs e)
        {
            //isDragging = false;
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
    }
}