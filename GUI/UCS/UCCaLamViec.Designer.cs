namespace QuanLyTruongHoc.GUI.UCS
{
    partial class UCCaLamViec
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtgCaLamViec = new System.Windows.Forms.DataGridView();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtfindbynameemp = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbEmployee = new System.Windows.Forms.ComboBox();
            this.txtdate = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbcalam = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txttg = new System.Windows.Forms.TextBox();
            this.add = new System.Windows.Forms.Button();
            this.edit = new System.Windows.Forms.Button();
            this.delete = new System.Windows.Forms.Button();
            this.lblid = new System.Windows.Forms.Label();
            this.txtid = new System.Windows.Forms.Label();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.reload = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgCaLamViec)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgCaLamViec
            // 
            this.dtgCaLamViec.AllowUserToAddRows = false;
            this.dtgCaLamViec.AllowUserToDeleteRows = false;
            this.dtgCaLamViec.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgCaLamViec.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgCaLamViec.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgCaLamViec.Location = new System.Drawing.Point(19, 56);
            this.dtgCaLamViec.Name = "dtgCaLamViec";
            this.dtgCaLamViec.RowHeadersWidth = 51;
            this.dtgCaLamViec.RowTemplate.Height = 24;
            this.dtgCaLamViec.Size = new System.Drawing.Size(1075, 336);
            this.dtgCaLamViec.TabIndex = 0;
            this.dtgCaLamViec.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgCaLamViec_CellClick);
            this.dtgCaLamViec.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgCaLamViec_CellContentClick);
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(19, 17);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(238, 33);
            this.guna2HtmlLabel1.TabIndex = 1;
            this.guna2HtmlLabel1.Text = "Quản lý ca làm việc";
            // 
            // txtfindbynameemp
            // 
            this.txtfindbynameemp.Location = new System.Drawing.Point(819, 23);
            this.txtfindbynameemp.Name = "txtfindbynameemp";
            this.txtfindbynameemp.Size = new System.Drawing.Size(275, 22);
            this.txtfindbynameemp.TabIndex = 3;
            this.txtfindbynameemp.TextChanged += new System.EventHandler(this.txtfindbynameemp_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 419);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(202, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Chọn nhân viên (Tên - ID)";
            // 
            // cbEmployee
            // 
            this.cbEmployee.FormattingEnabled = true;
            this.cbEmployee.Location = new System.Drawing.Point(19, 449);
            this.cbEmployee.Name = "cbEmployee";
            this.cbEmployee.Size = new System.Drawing.Size(265, 24);
            this.cbEmployee.TabIndex = 9;
            this.cbEmployee.SelectedIndexChanged += new System.EventHandler(this.cbEmployee_SelectedIndexChanged);
            // 
            // txtdate
            // 
            this.txtdate.Location = new System.Drawing.Point(316, 453);
            this.txtdate.Name = "txtdate";
            this.txtdate.Size = new System.Drawing.Size(222, 22);
            this.txtdate.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(312, 419);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Ngày làm";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(575, 419);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Ca làm";
            // 
            // cbcalam
            // 
            this.cbcalam.FormattingEnabled = true;
            this.cbcalam.Location = new System.Drawing.Point(566, 451);
            this.cbcalam.Name = "cbcalam";
            this.cbcalam.Size = new System.Drawing.Size(183, 24);
            this.cbcalam.TabIndex = 9;
            this.cbcalam.SelectedIndexChanged += new System.EventHandler(this.cbcalam_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(779, 419);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(144, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Thời gian làm việc";
            // 
            // txttg
            // 
            this.txttg.Location = new System.Drawing.Point(783, 451);
            this.txttg.Name = "txttg";
            this.txttg.ReadOnly = true;
            this.txttg.Size = new System.Drawing.Size(295, 22);
            this.txttg.TabIndex = 10;
            // 
            // add
            // 
            this.add.Location = new System.Drawing.Point(627, 508);
            this.add.Name = "add";
            this.add.Size = new System.Drawing.Size(150, 37);
            this.add.TabIndex = 11;
            this.add.Text = "Thêm Ca Làm";
            this.add.UseVisualStyleBackColor = true;
            this.add.Click += new System.EventHandler(this.add_Click);
            // 
            // edit
            // 
            this.edit.Location = new System.Drawing.Point(783, 508);
            this.edit.Name = "edit";
            this.edit.Size = new System.Drawing.Size(150, 37);
            this.edit.TabIndex = 11;
            this.edit.Text = "Sửa Ca Làm";
            this.edit.UseVisualStyleBackColor = true;
            this.edit.Click += new System.EventHandler(this.edit_Click);
            // 
            // delete
            // 
            this.delete.Location = new System.Drawing.Point(944, 508);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(150, 37);
            this.delete.TabIndex = 11;
            this.delete.Text = "Xóa";
            this.delete.UseVisualStyleBackColor = true;
            this.delete.Click += new System.EventHandler(this.delete_Click);
            // 
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblid.ForeColor = System.Drawing.Color.Red;
            this.lblid.Location = new System.Drawing.Point(15, 508);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(253, 20);
            this.lblid.TabIndex = 6;
            this.lblid.Text = "Bạn đang chọn ca làm việc ID :  ";
            this.lblid.Visible = false;
            // 
            // txtid
            // 
            this.txtid.AutoSize = true;
            this.txtid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtid.ForeColor = System.Drawing.Color.Red;
            this.txtid.Location = new System.Drawing.Point(250, 508);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(18, 20);
            this.txtid.TabIndex = 6;
            this.txtid.Text = "1";
            this.txtid.Visible = false;
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(566, 23);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(247, 27);
            this.guna2HtmlLabel2.TabIndex = 1;
            this.guna2HtmlLabel2.Text = "Tìm kiếm theo tên nhân viên";
            // 
            // reload
            // 
            this.reload.Location = new System.Drawing.Point(438, 17);
            this.reload.Name = "reload";
            this.reload.Size = new System.Drawing.Size(110, 28);
            this.reload.TabIndex = 11;
            this.reload.Text = "Làm mới";
            this.reload.UseVisualStyleBackColor = true;
            this.reload.Click += new System.EventHandler(this.reload_Click);
            // 
            // UCCaLamViec
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.delete);
            this.Controls.Add(this.edit);
            this.Controls.Add(this.reload);
            this.Controls.Add(this.add);
            this.Controls.Add(this.txttg);
            this.Controls.Add(this.txtdate);
            this.Controls.Add(this.cbcalam);
            this.Controls.Add(this.cbEmployee);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.lblid);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtfindbynameemp);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Controls.Add(this.dtgCaLamViec);
            this.Name = "UCCaLamViec";
            this.Size = new System.Drawing.Size(1114, 558);
            this.Load += new System.EventHandler(this.UCCaLamViec_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgCaLamViec)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgCaLamViec;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private System.Windows.Forms.TextBox txtfindbynameemp;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbEmployee;
        private System.Windows.Forms.TextBox txtdate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbcalam;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txttg;
        private System.Windows.Forms.Button add;
        private System.Windows.Forms.Button edit;
        private System.Windows.Forms.Button delete;
        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.Label txtid;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private System.Windows.Forms.Button reload;
    }
}
