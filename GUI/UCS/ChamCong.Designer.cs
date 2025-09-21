namespace CoffeeShopManagementSystem.GUI.UCS
{
    partial class ChamCong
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
            this.dtgChamCong = new System.Windows.Forms.DataGridView();
            this.btncheckin = new System.Windows.Forms.Button();
            this.btncheckout = new System.Windows.Forms.Button();
            this.cbnhanvien = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbcalam = new System.Windows.Forms.ComboBox();
            this.txttg = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpWorkDate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpime = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dtgChamCong)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgChamCong
            // 
            this.dtgChamCong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgChamCong.Location = new System.Drawing.Point(17, 48);
            this.dtgChamCong.Name = "dtgChamCong";
            this.dtgChamCong.RowHeadersWidth = 51;
            this.dtgChamCong.RowTemplate.Height = 24;
            this.dtgChamCong.Size = new System.Drawing.Size(1018, 349);
            this.dtgChamCong.TabIndex = 0;
            this.dtgChamCong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgChamCong_CellClick);
            // 
            // btncheckin
            // 
            this.btncheckin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncheckin.ForeColor = System.Drawing.SystemColors.InfoText;
            this.btncheckin.Location = new System.Drawing.Point(841, 418);
            this.btncheckin.Name = "btncheckin";
            this.btncheckin.Size = new System.Drawing.Size(194, 47);
            this.btncheckin.TabIndex = 1;
            this.btncheckin.Text = "Check In";
            this.btncheckin.UseVisualStyleBackColor = true;
            this.btncheckin.Click += new System.EventHandler(this.btncheckin_Click);
            // 
            // btncheckout
            // 
            this.btncheckout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncheckout.ForeColor = System.Drawing.Color.IndianRed;
            this.btncheckout.Location = new System.Drawing.Point(841, 480);
            this.btncheckout.Name = "btncheckout";
            this.btncheckout.Size = new System.Drawing.Size(194, 47);
            this.btncheckout.TabIndex = 1;
            this.btncheckout.Text = "Check Out";
            this.btncheckout.UseVisualStyleBackColor = true;
            this.btncheckout.Click += new System.EventHandler(this.btncheckout_Click);
            // 
            // cbnhanvien
            // 
            this.cbnhanvien.FormattingEnabled = true;
            this.cbnhanvien.Location = new System.Drawing.Point(17, 433);
            this.cbnhanvien.Name = "cbnhanvien";
            this.cbnhanvien.Size = new System.Drawing.Size(275, 24);
            this.cbnhanvien.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 410);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Nhân viên";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(311, 410);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Ca Làm";
            // 
            // cbcalam
            // 
            this.cbcalam.FormattingEnabled = true;
            this.cbcalam.Location = new System.Drawing.Point(315, 433);
            this.cbcalam.Name = "cbcalam";
            this.cbcalam.Size = new System.Drawing.Size(168, 24);
            this.cbcalam.TabIndex = 2;
            this.cbcalam.SelectedIndexChanged += new System.EventHandler(this.cbcalam_SelectedIndexChanged);
            // 
            // txttg
            // 
            this.txttg.Location = new System.Drawing.Point(511, 435);
            this.txttg.Name = "txttg";
            this.txttg.ReadOnly = true;
            this.txttg.Size = new System.Drawing.Size(267, 22);
            this.txttg.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(507, 410);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Thời gian";
            // 
            // dtpWorkDate
            // 
            this.dtpWorkDate.Location = new System.Drawing.Point(17, 505);
            this.dtpWorkDate.Name = "dtpWorkDate";
            this.dtpWorkDate.Size = new System.Drawing.Size(260, 22);
            this.dtpWorkDate.TabIndex = 5;
            this.dtpWorkDate.ValueChanged += new System.EventHandler(this.dtpTime_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 482);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Ngày giờ";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(311, 482);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(210, 20);
            this.label5.TabIndex = 3;
            this.label5.Text = "Giờ Checkin / checkout ";
            this.label5.Click += new System.EventHandler(this.label4_Click);
            // 
            // dtpime
            // 
            this.dtpime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpime.Location = new System.Drawing.Point(315, 507);
            this.dtpime.Name = "dtpime";
            this.dtpime.ShowUpDown = true;
            this.dtpime.Size = new System.Drawing.Size(253, 22);
            this.dtpime.TabIndex = 5;
            this.dtpime.ValueChanged += new System.EventHandler(this.dtpTime_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(19, 11);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(183, 25);
            this.label6.TabIndex = 6;
            this.label6.Text = "Bảng Chấm Công";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(694, 16);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(341, 20);
            this.label7.TabIndex = 6;
            this.label7.Text = "Click vào chấm công nếu như muốn xóa";
            // 
            // ChamCong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dtpime);
            this.Controls.Add(this.dtpWorkDate);
            this.Controls.Add(this.txttg);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbcalam);
            this.Controls.Add(this.cbnhanvien);
            this.Controls.Add(this.btncheckout);
            this.Controls.Add(this.btncheckin);
            this.Controls.Add(this.dtgChamCong);
            this.Name = "ChamCong";
            this.Size = new System.Drawing.Size(1050, 545);
            this.Load += new System.EventHandler(this.ChamCong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgChamCong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgChamCong;
        private System.Windows.Forms.Button btncheckin;
        private System.Windows.Forms.Button btncheckout;
        private System.Windows.Forms.ComboBox cbnhanvien;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbcalam;
        private System.Windows.Forms.TextBox txttg;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpWorkDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpime;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }
}
