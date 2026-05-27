namespace MiniTool
{
    partial class frmSuaTheBHYT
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
            this.cbThongTin = new System.Windows.Forms.ComboBox();
            this.txtMaBN = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtNamSinh = new System.Windows.Forms.TextBox();
            this.txtSoThe = new System.Windows.Forms.TextBox();
            this.txtMaDKKCB = new System.Windows.Forms.TextBox();
            this.txtTenDKKCB = new System.Windows.Forms.TextBox();
            this.cbNgayVao = new System.Windows.Forms.ComboBox();
            this.msTuNgay = new System.Windows.Forms.MaskedTextBox();
            this.msDenNgay = new System.Windows.Forms.MaskedTextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.cbTuyen = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtKhoaPhong = new System.Windows.Forms.TextBox();
            this.btnKetThuc = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thông tin";
            // 
            // cbThongTin
            // 
            this.cbThongTin.FormattingEnabled = true;
            this.cbThongTin.Location = new System.Drawing.Point(86, 14);
            this.cbThongTin.Name = "cbThongTin";
            this.cbThongTin.Size = new System.Drawing.Size(140, 24);
            this.cbThongTin.TabIndex = 1;
            this.cbThongTin.SelectedIndexChanged += new System.EventHandler(this.cbThongTin_SelectedIndexChanged);
            // 
            // txtMaBN
            // 
            this.txtMaBN.Location = new System.Drawing.Point(497, 16);
            this.txtMaBN.Name = "txtMaBN";
            this.txtMaBN.Size = new System.Drawing.Size(147, 22);
            this.txtMaBN.TabIndex = 2;
            this.txtMaBN.TextChanged += new System.EventHandler(this.txtMaBN_TextChanged);
            this.txtMaBN.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMaBN_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(442, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Mã BN";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Họ tên";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(425, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "Năm sinh";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 101);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 17);
            this.label5.TabIndex = 6;
            this.label5.Text = "Ngày vào";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(31, 142);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 17);
            this.label6.TabIndex = 7;
            this.label6.Text = "Số thẻ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(467, 142);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(25, 17);
            this.label7.TabIndex = 8;
            this.label7.Text = "Từ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(705, 142);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(34, 17);
            this.label8.TabIndex = 9;
            this.label8.Text = "Đến";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(26, 186);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 17);
            this.label9.TabIndex = 10;
            this.label9.Text = "ĐKKCB";
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat.Enabled = false;
            this.btnCapNhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.ForeColor = System.Drawing.Color.Blue;
            this.btnCapNhat.Location = new System.Drawing.Point(86, 287);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(116, 41);
            this.btnCapNhat.TabIndex = 11;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // txtHoTen
            // 
            this.txtHoTen.Enabled = false;
            this.txtHoTen.Location = new System.Drawing.Point(86, 58);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.ReadOnly = true;
            this.txtHoTen.Size = new System.Drawing.Size(287, 22);
            this.txtHoTen.TabIndex = 12;
            // 
            // txtNamSinh
            // 
            this.txtNamSinh.Location = new System.Drawing.Point(497, 57);
            this.txtNamSinh.Name = "txtNamSinh";
            this.txtNamSinh.ReadOnly = true;
            this.txtNamSinh.Size = new System.Drawing.Size(147, 22);
            this.txtNamSinh.TabIndex = 13;
            // 
            // txtSoThe
            // 
            this.txtSoThe.Location = new System.Drawing.Point(86, 142);
            this.txtSoThe.Name = "txtSoThe";
            this.txtSoThe.Size = new System.Drawing.Size(287, 22);
            this.txtSoThe.TabIndex = 14;
            this.txtSoThe.TextChanged += new System.EventHandler(this.txtSoThe_TextChanged);
            this.txtSoThe.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSoThe_KeyDown);
            // 
            // txtMaDKKCB
            // 
            this.txtMaDKKCB.Location = new System.Drawing.Point(86, 186);
            this.txtMaDKKCB.Name = "txtMaDKKCB";
            this.txtMaDKKCB.ReadOnly = true;
            this.txtMaDKKCB.Size = new System.Drawing.Size(67, 22);
            this.txtMaDKKCB.TabIndex = 15;
            this.txtMaDKKCB.TextChanged += new System.EventHandler(this.txtMaDKKCB_TextChanged);
            // 
            // txtTenDKKCB
            // 
            this.txtTenDKKCB.Location = new System.Drawing.Point(160, 185);
            this.txtTenDKKCB.Name = "txtTenDKKCB";
            this.txtTenDKKCB.ReadOnly = true;
            this.txtTenDKKCB.Size = new System.Drawing.Size(484, 22);
            this.txtTenDKKCB.TabIndex = 16;
            // 
            // cbNgayVao
            // 
            this.cbNgayVao.FormattingEnabled = true;
            this.cbNgayVao.Location = new System.Drawing.Point(86, 99);
            this.cbNgayVao.Name = "cbNgayVao";
            this.cbNgayVao.Size = new System.Drawing.Size(287, 24);
            this.cbNgayVao.TabIndex = 17;
            this.cbNgayVao.TextChanged += new System.EventHandler(this.cbNgayVao_TextChanged);
            // 
            // msTuNgay
            // 
            this.msTuNgay.Location = new System.Drawing.Point(497, 142);
            this.msTuNgay.Mask = "##/##/####";
            this.msTuNgay.Name = "msTuNgay";
            this.msTuNgay.Size = new System.Drawing.Size(147, 22);
            this.msTuNgay.TabIndex = 18;
            this.msTuNgay.TextChanged += new System.EventHandler(this.msTuNgay_TextChanged);
            // 
            // msDenNgay
            // 
            this.msDenNgay.Location = new System.Drawing.Point(746, 141);
            this.msDenNgay.Mask = "##/##/####";
            this.msDenNgay.Name = "msDenNgay";
            this.msDenNgay.Size = new System.Drawing.Size(135, 22);
            this.msDenNgay.TabIndex = 19;
            this.msDenNgay.TextChanged += new System.EventHandler(this.msDenNgay_TextChanged);
            // 
            // btnTim
            // 
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.Enabled = false;
            this.btnTim.Location = new System.Drawing.Point(693, 11);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(100, 32);
            this.btnTim.TabIndex = 20;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.txtTim_Click);
            // 
            // cbTuyen
            // 
            this.cbTuyen.FormattingEnabled = true;
            this.cbTuyen.Location = new System.Drawing.Point(86, 228);
            this.cbTuyen.Name = "cbTuyen";
            this.cbTuyen.Size = new System.Drawing.Size(121, 24);
            this.cbTuyen.TabIndex = 21;
            this.cbTuyen.SelectedIndexChanged += new System.EventHandler(this.cbTuyen_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(407, 104);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 17);
            this.label10.TabIndex = 22;
            this.label10.Text = "Khoa phòng";
            // 
            // txtKhoaPhong
            // 
            this.txtKhoaPhong.Location = new System.Drawing.Point(497, 101);
            this.txtKhoaPhong.Name = "txtKhoaPhong";
            this.txtKhoaPhong.ReadOnly = true;
            this.txtKhoaPhong.Size = new System.Drawing.Size(384, 22);
            this.txtKhoaPhong.TabIndex = 23;
            // 
            // btnKetThuc
            // 
            this.btnKetThuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKetThuc.ForeColor = System.Drawing.Color.Red;
            this.btnKetThuc.Location = new System.Drawing.Point(224, 287);
            this.btnKetThuc.Name = "btnKetThuc";
            this.btnKetThuc.Size = new System.Drawing.Size(106, 41);
            this.btnKetThuc.TabIndex = 24;
            this.btnKetThuc.Text = "Kết thúc";
            this.btnKetThuc.UseVisualStyleBackColor = true;
            this.btnKetThuc.Click += new System.EventHandler(this.btnKetThuc_Click);
            // 
            // frmSuaTheBHYT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(910, 357);
            this.Controls.Add(this.btnKetThuc);
            this.Controls.Add(this.txtKhoaPhong);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.cbTuyen);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.msDenNgay);
            this.Controls.Add(this.msTuNgay);
            this.Controls.Add(this.cbNgayVao);
            this.Controls.Add(this.txtTenDKKCB);
            this.Controls.Add(this.txtMaDKKCB);
            this.Controls.Add(this.txtSoThe);
            this.Controls.Add(this.txtNamSinh);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtMaBN);
            this.Controls.Add(this.cbThongTin);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "frmSuaTheBHYT";
            this.Text = "SuaTheBHYT";
            this.Load += new System.EventHandler(this.SuaTheBHYT_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbThongTin;
        private System.Windows.Forms.TextBox txtMaBN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtNamSinh;
        private System.Windows.Forms.TextBox txtSoThe;
        private System.Windows.Forms.TextBox txtMaDKKCB;
        private System.Windows.Forms.TextBox txtTenDKKCB;
        private System.Windows.Forms.ComboBox cbNgayVao;
        private System.Windows.Forms.MaskedTextBox msTuNgay;
        private System.Windows.Forms.MaskedTextBox msDenNgay;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.ComboBox cbTuyen;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtKhoaPhong;
        private System.Windows.Forms.Button btnKetThuc;
    }
}