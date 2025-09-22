using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTruongHoc.GUI.Forms
{
    public partial class EmpployeeForm : Form
    {
        private string id;
        public EmpployeeForm(String id)
        {
            InitializeComponent();
            this.id = id;
            lblid.Text = id;
        }
    }
}
