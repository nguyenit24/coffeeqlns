
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CoffeeShopManagementSystem;
using CoffeeShopManagementSystem.DAO;

namespace CoffeeShopManagementSystem
{
    public partial class frmLogin : Form
    {

        public frmLogin()
        {
            InitializeComponent();
        }

        private void pnlMainScreen_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            if(lblError.Visible)
            {
                lblError.Visible = false;
            }
        }

        private void chbShowPw_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPw.Checked)
            {
                txtPW.UseSystemPasswordChar = false;
            }
            else
            {
                txtPW.UseSystemPasswordChar = true;
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Constant.UserName = txtUserName.Text;
            Constant.password = txtPW.Text;
            string connectionSTR = $"Server=localhost;Database=coffeeqlns;User Id={Constant.UserName};Password={Constant.password}";
            try
            {
                //MessageBox.Show(connectionSTR);
                using (var con = new System.Data.SqlClient.SqlConnection(connectionSTR))
                {
                    con.Open();
                    if (con.State == ConnectionState.Open)
                    {
                        MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        frmmain main = new frmmain();
                        main.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        lblError.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.Visible = true;
            }

        }

        private void guna2CircleButtonCloseLogin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPW_TextChanged(object sender, EventArgs e)
        {
            if (lblError.Visible)
            {
                lblError.Visible = false;
            }
        }

        private void pnlMainScreen_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
