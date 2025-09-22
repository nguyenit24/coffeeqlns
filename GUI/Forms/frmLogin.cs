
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
        private LoginDAO loginDAO = new LoginDAO();
        private DataProvider dataProvider = new DataProvider();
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
            try
            {
               string role = loginDAO.Login(txtUserName.Text, txtPW.Text);
                if(role != "")
                {
                    if(role == "Invalid")
                    {
                       lblError.Text = "Sai tên đăng nhập hoặc mật khẩu!";
                          lblError.Visible = true;
                    } else
                    {
                        
                        if (role == "HRManager")
                        {
                            string connectionSTR = $"Server=localhost;Database=coffeeqlns;User Id={txtUserName.Text};Password={txtPW.Text}";
                            try
                            {
                                using (var con = new System.Data.SqlClient.SqlConnection(connectionSTR))
                                {
                                    con.Open();
                                    if (con.State == ConnectionState.Open)
                                    {
                                        this.Hide();
                                        MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        Constant.UserName = txtUserName.Text;
                                        Constant.password = txtPW.Text;
                                        frmmain frmmain = new frmmain(role, txtUserName.Text);
                                        frmmain.ShowDialog();
                                        this.Close();
                                    } else
                                    {
                                        lblError.Text = "Kết nối thất bại!";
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
                         else if(role == "EmployeeRole")
                        {
                            this.Hide();
                            Constant.UserName = txtUserName.Text;
                            Constant.password = txtPW.Text;
                            frmmain frmmain = new frmmain(role, txtUserName.Text);
                            frmmain.ShowDialog();

                            this.Close();
                        }
                      

                    }
                } else                 
                {
                    lblError.Text = "Lỗi hệ thống!";
                    lblError.Visible = true;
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
            dataProvider.Logout();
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

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
