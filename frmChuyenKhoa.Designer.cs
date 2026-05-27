namespace MiniTool
{
    partial class frmChuyenKhoa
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtmabn = new System.Windows.Forms.TextBox();
            this.txtngaysinh = new System.Windows.Forms.TextBox();
            this.txtgioitinh = new System.Windows.Forms.TextBox();
            this.txtdiachi = new System.Windows.Forms.TextBox();
            this.txtngayvaovien = new System.Windows.Forms.TextBox();
            this.txtkhoaphong = new System.Windows.Forms.TextBox();
            this.cbkhoaphongmoi = new System.Windows.Forms.ComboBox();
            this.btcapnhat = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.txthoten = new System.Windows.Forms.TextBox();
            this.btnKetThuc = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã BN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ngày sinh";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Địa chỉ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(253, 77);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Giới tính";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 162);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 17);
            this.label5.TabIndex = 4;
            this.label5.Text = "Ngày vào viện";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(343, 162);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 17);
            this.label6.TabIndex = 5;
            this.label6.Text = "Khoa phòng";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 213);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(111, 17);
            this.label7.TabIndex = 6;
            this.label7.Text = "Khoa phòng mới";
            // 
            // txtmabn
            // 
            this.txtmabn.Location = new System.Drawing.Point(126, 32);
            this.txtmabn.Name = "txtmabn";
            this.txtmabn.Size = new System.Drawing.Size(100, 22);
            this.txtmabn.TabIndex = 7;
            this.txtmabn.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtmabn_KeyDown);
            // 
            // txtngaysinh
            // 
            this.txtngaysinh.Location = new System.Drawing.Point(126, 74);
            this.txtngaysinh.Name = "txtngaysinh";
            this.txtngaysinh.ReadOnly = true;
            this.txtngaysinh.Size = new System.Drawing.Size(100, 22);
            this.txtngaysinh.TabIndex = 8;
            // 
            // txtgioitinh
            // 
            this.txtgioitinh.Location = new System.Drawing.Point(319, 74);
            this.txtgioitinh.Name = "txtgioitinh";
            this.txtgioitinh.ReadOnly = true;
            this.txtgioitinh.Size = new System.Drawing.Size(100, 22);
            this.txtgioitinh.TabIndex = 9;
            // 
            // txtdiachi
            // 
            this.txtdiachi.Location = new System.Drawing.Point(126, 117);
            this.txtdiachi.Name = "txtdiachi";
            this.txtdiachi.ReadOnly = true;
            this.txtdiachi.Size = new System.Drawing.Size(495, 22);
            this.txtdiachi.TabIndex = 10;
            // 
            // txtngayvaovien
            // 
            this.txtngayvaovien.Location = new System.Drawing.Point(126, 159);
            this.txtngayvaovien.Name = "txtngayvaovien";
            this.txtngayvaovien.ReadOnly = true;
            this.txtngayvaovien.Size = new System.Drawing.Size(180, 22);
            this.txtngayvaovien.TabIndex = 11;
            // 
            // txtkhoaphong
            // 
            this.txtkhoaphong.Location = new System.Drawing.Point(434, 157);
            this.txtkhoaphong.Name = "txtkhoaphong";
            this.txtkhoaphong.ReadOnly = true;
            this.txtkhoaphong.Size = new System.Drawing.Size(187, 22);
            this.txtkhoaphong.TabIndex = 12;
            // 
            // cbkhoaphongmoi
            // 
            this.cbkhoaphongmoi.FormattingEnabled = true;
            this.cbkhoaphongmoi.Location = new System.Drawing.Point(126, 210);
            this.cbkhoaphongmoi.Name = "cbkhoaphongmoi";
            this.cbkhoaphongmoi.Size = new System.Drawing.Size(180, 24);
            this.cbkhoaphongmoi.TabIndex = 13;
            this.cbkhoaphongmoi.SelectedIndexChanged += new System.EventHandler(this.cbkhoaphongmoi_SelectedIndexChanged);
            // 
            // btcapnhat
            // 
            this.btcapnhat.Enabled = false;
            this.btcapnhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btcapnhat.ForeColor = System.Drawing.Color.Lime;
            this.btcapnhat.Location = new System.Drawing.Point(12, 273);
            this.btcapnhat.Name = "btcapnhat";
            this.btcapnhat.Size = new System.Drawing.Size(108, 45);
            this.btcapnhat.TabIndex = 14;
            this.btcapnhat.Text = "Cập nhật";
            this.btcapnhat.UseVisualStyleBackColor = true;
            this.btcapnhat.Click += new System.EventHandler(this.btcapnhat_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(253, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 17);
            this.label8.TabIndex = 15;
            this.label8.Text = "Họ tên";
            // 
            // txthoten
            // 
            this.txthoten.Location = new System.Drawing.Point(319, 32);
            this.txthoten.Name = "txthoten";
            this.txthoten.ReadOnly = true;
            this.txthoten.Size = new System.Drawing.Size(302, 22);
            this.txthoten.TabIndex = 16;
            // 
            // btnKetThuc
            // 
            this.btnKetThuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKetThuc.ForeColor = System.Drawing.Color.Red;
            this.btnKetThuc.Location = new System.Drawing.Point(144, 273);
            this.btnKetThuc.Name = "btnKetThuc";
            this.btnKetThuc.Size = new System.Drawing.Size(113, 45);
            this.btnKetThuc.TabIndex = 17;
            this.btnKetThuc.Text = "Kết thúc";
            this.btnKetThuc.UseVisualStyleBackColor = true;
            this.btnKetThuc.Click += new System.EventHandler(this.btnKetThuc_Click);
            // 
            // frmChuyenKhoa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(679, 383);
            this.Controls.Add(this.btnKetThuc);
            this.Controls.Add(this.txthoten);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btcapnhat);
            this.Controls.Add(this.cbkhoaphongmoi);
            this.Controls.Add(this.txtkhoaphong);
            this.Controls.Add(this.txtngayvaovien);
            this.Controls.Add(this.txtdiachi);
            this.Controls.Add(this.txtgioitinh);
            this.Controls.Add(this.txtngaysinh);
            this.Controls.Add(this.txtmabn);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "frmChuyenKhoa";
            this.Text = "Chuyển khoa";
            this.Load += new System.EventHandler(this.frmChuyenKhoa_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtmabn;
        private System.Windows.Forms.TextBox txtngaysinh;
        private System.Windows.Forms.TextBox txtgioitinh;
        private System.Windows.Forms.TextBox txtdiachi;
        private System.Windows.Forms.TextBox txtngayvaovien;
        private System.Windows.Forms.TextBox txtkhoaphong;
        private System.Windows.Forms.ComboBox cbkhoaphongmoi;
        private System.Windows.Forms.Button btcapnhat;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txthoten;
        private System.Windows.Forms.Button btnKetThuc;
    }
}