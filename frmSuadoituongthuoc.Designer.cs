namespace MiniTool
{
    partial class frmSuadoituongthuoc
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
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnCapnhat = new System.Windows.Forms.Button();
            this.txtMabn = new System.Windows.Forms.TextBox();
            this.txtHoten = new System.Windows.Forms.TextBox();
            this.txtNgaysinh = new System.Windows.Forms.TextBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.txtKhoa = new System.Windows.Forms.TextBox();
            this.txtNgayvv = new System.Windows.Forms.TextBox();
            this.dtTungay = new System.Windows.Forms.DateTimePicker();
            this.dtDenngay = new System.Windows.Forms.DateTimePicker();
            this.btnXem = new System.Windows.Forms.Button();
            this.btnKetthuc = new System.Windows.Forms.Button();
            this.ngay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mavaovien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenbd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.soluong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.khoaphong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cbdoituong = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maql = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mabd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.madt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sttt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã BN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(249, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Họ tên";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(652, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ngày sinh";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 67);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Địa chỉ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 114);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 17);
            this.label5.TabIndex = 4;
            this.label5.Text = "Khoa";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(519, 119);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 17);
            this.label6.TabIndex = 5;
            this.label6.Text = "Ngày vào viện";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 167);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 17);
            this.label7.TabIndex = 6;
            this.label7.Text = "Từ ";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(265, 166);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(34, 17);
            this.label8.TabIndex = 7;
            this.label8.Text = "Đến";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ngay,
            this.mavaovien,
            this.tenbd,
            this.soluong,
            this.khoaphong,
            this.cbdoituong,
            this.id,
            this.maql,
            this.mabd,
            this.madt,
            this.sttt});
            this.dataGridView1.Location = new System.Drawing.Point(21, 218);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(946, 355);
            this.dataGridView1.TabIndex = 8;
            this.dataGridView1.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dataGridView1_EditingControlShowing_1);
            // 
            // btnCapnhat
            // 
            this.btnCapnhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapnhat.Enabled = false;
            this.btnCapnhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapnhat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnCapnhat.Location = new System.Drawing.Point(146, 579);
            this.btnCapnhat.Name = "btnCapnhat";
            this.btnCapnhat.Size = new System.Drawing.Size(103, 48);
            this.btnCapnhat.TabIndex = 9;
            this.btnCapnhat.Text = "Cập nhật";
            this.btnCapnhat.UseVisualStyleBackColor = true;
            this.btnCapnhat.Click += new System.EventHandler(this.btnCapnhat_Click);
            // 
            // txtMabn
            // 
            this.txtMabn.Location = new System.Drawing.Point(68, 19);
            this.txtMabn.Name = "txtMabn";
            this.txtMabn.Size = new System.Drawing.Size(100, 22);
            this.txtMabn.TabIndex = 10;
            this.txtMabn.TextChanged += new System.EventHandler(this.txtMabn_TextChanged);
            this.txtMabn.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMabn_KeyDown);
            // 
            // txtHoten
            // 
            this.txtHoten.Location = new System.Drawing.Point(305, 19);
            this.txtHoten.Name = "txtHoten";
            this.txtHoten.ReadOnly = true;
            this.txtHoten.Size = new System.Drawing.Size(312, 22);
            this.txtHoten.TabIndex = 11;
            // 
            // txtNgaysinh
            // 
            this.txtNgaysinh.Location = new System.Drawing.Point(730, 22);
            this.txtNgaysinh.Name = "txtNgaysinh";
            this.txtNgaysinh.ReadOnly = true;
            this.txtNgaysinh.Size = new System.Drawing.Size(100, 22);
            this.txtNgaysinh.TabIndex = 12;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(68, 61);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.ReadOnly = true;
            this.txtDiaChi.Size = new System.Drawing.Size(762, 22);
            this.txtDiaChi.TabIndex = 13;
            // 
            // txtKhoa
            // 
            this.txtKhoa.Location = new System.Drawing.Point(68, 114);
            this.txtKhoa.Name = "txtKhoa";
            this.txtKhoa.ReadOnly = true;
            this.txtKhoa.Size = new System.Drawing.Size(376, 22);
            this.txtKhoa.TabIndex = 14;
            // 
            // txtNgayvv
            // 
            this.txtNgayvv.Location = new System.Drawing.Point(624, 119);
            this.txtNgayvv.Name = "txtNgayvv";
            this.txtNgayvv.ReadOnly = true;
            this.txtNgayvv.Size = new System.Drawing.Size(206, 22);
            this.txtNgayvv.TabIndex = 15;
            // 
            // dtTungay
            // 
            this.dtTungay.CustomFormat = "dd/MM/yyyy";
            this.dtTungay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtTungay.Location = new System.Drawing.Point(68, 163);
            this.dtTungay.Name = "dtTungay";
            this.dtTungay.Size = new System.Drawing.Size(181, 22);
            this.dtTungay.TabIndex = 16;
            // 
            // dtDenngay
            // 
            this.dtDenngay.CustomFormat = "dd/MM/yyyy";
            this.dtDenngay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtDenngay.Location = new System.Drawing.Point(305, 163);
            this.dtDenngay.Name = "dtDenngay";
            this.dtDenngay.Size = new System.Drawing.Size(200, 22);
            this.dtDenngay.TabIndex = 17;
            // 
            // btnXem
            // 
            this.btnXem.Enabled = false;
            this.btnXem.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnXem.Location = new System.Drawing.Point(21, 579);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(101, 48);
            this.btnXem.TabIndex = 18;
            this.btnXem.Text = "Xem";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // btnKetthuc
            // 
            this.btnKetthuc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKetthuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKetthuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKetthuc.Location = new System.Drawing.Point(268, 579);
            this.btnKetthuc.Name = "btnKetthuc";
            this.btnKetthuc.Size = new System.Drawing.Size(112, 48);
            this.btnKetthuc.TabIndex = 19;
            this.btnKetthuc.Text = "Kết thúc";
            this.btnKetthuc.UseVisualStyleBackColor = true;
            this.btnKetthuc.Click += new System.EventHandler(this.btnKetthuc_Click);
            // 
            // ngay
            // 
            this.ngay.DataPropertyName = "ngay";
            this.ngay.HeaderText = "Ngày";
            this.ngay.Name = "ngay";
            this.ngay.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ngay.Width = 150;
            // 
            // mavaovien
            // 
            this.mavaovien.DataPropertyName = "mavaovien";
            this.mavaovien.HeaderText = "MAVAOVIEN";
            this.mavaovien.Name = "mavaovien";
            this.mavaovien.ReadOnly = true;
            this.mavaovien.Visible = false;
            // 
            // tenbd
            // 
            this.tenbd.DataPropertyName = "tenbd";
            this.tenbd.HeaderText = "Tên thuốc";
            this.tenbd.Name = "tenbd";
            this.tenbd.Width = 200;
            // 
            // soluong
            // 
            this.soluong.DataPropertyName = "soluong";
            this.soluong.HeaderText = "Số lượng";
            this.soluong.Name = "soluong";
            this.soluong.Width = 50;
            // 
            // khoaphong
            // 
            this.khoaphong.DataPropertyName = "tenkp";
            this.khoaphong.HeaderText = "Khoa ";
            this.khoaphong.Name = "khoaphong";
            // 
            // cbdoituong
            // 
            this.cbdoituong.HeaderText = "Đối tượng";
            this.cbdoituong.Name = "cbdoituong";
            this.cbdoituong.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cbdoituong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.cbdoituong.Width = 80;
            // 
            // id
            // 
            this.id.DataPropertyName = "id";
            this.id.HeaderText = "ID";
            this.id.Name = "id";
            this.id.ReadOnly = true;
            this.id.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.id.Visible = false;
            // 
            // maql
            // 
            this.maql.DataPropertyName = "maql";
            this.maql.HeaderText = "maql";
            this.maql.Name = "maql";
            this.maql.ReadOnly = true;
            this.maql.Visible = false;
            // 
            // mabd
            // 
            this.mabd.DataPropertyName = "mabd";
            this.mabd.HeaderText = "Mã BD";
            this.mabd.Name = "mabd";
            this.mabd.ReadOnly = true;
            this.mabd.Visible = false;
            // 
            // madt
            // 
            this.madt.DataPropertyName = "madt";
            this.madt.HeaderText = "Ma DT";
            this.madt.Name = "madt";
            this.madt.ReadOnly = true;
            this.madt.Visible = false;
            // 
            // sttt
            // 
            this.sttt.DataPropertyName = "sttt";
            this.sttt.HeaderText = "STTT";
            this.sttt.Name = "sttt";
            this.sttt.ReadOnly = true;
            this.sttt.Visible = false;
            // 
            // frmSuadoituongthuoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(991, 659);
            this.Controls.Add(this.btnKetthuc);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.dtDenngay);
            this.Controls.Add(this.dtTungay);
            this.Controls.Add(this.txtNgayvv);
            this.Controls.Add(this.txtKhoa);
            this.Controls.Add(this.txtDiaChi);
            this.Controls.Add(this.txtNgaysinh);
            this.Controls.Add(this.txtHoten);
            this.Controls.Add(this.txtMabn);
            this.Controls.Add(this.btnCapnhat);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "frmSuadoituongthuoc";
            this.Text = "Sửa đối tượng thuốc";
            this.Load += new System.EventHandler(this.frmSuadoituongthuoc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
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
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnCapnhat;
        private System.Windows.Forms.TextBox txtMabn;
        private System.Windows.Forms.TextBox txtHoten;
        private System.Windows.Forms.TextBox txtNgaysinh;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.TextBox txtKhoa;
        private System.Windows.Forms.TextBox txtNgayvv;
        private System.Windows.Forms.DateTimePicker dtTungay;
        private System.Windows.Forms.DateTimePicker dtDenngay;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnKetthuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngay;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavaovien;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenbd;
        private System.Windows.Forms.DataGridViewTextBoxColumn soluong;
        private System.Windows.Forms.DataGridViewTextBoxColumn khoaphong;
        private System.Windows.Forms.DataGridViewComboBoxColumn cbdoituong;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn maql;
        private System.Windows.Forms.DataGridViewTextBoxColumn mabd;
        private System.Windows.Forms.DataGridViewTextBoxColumn madt;
        private System.Windows.Forms.DataGridViewTextBoxColumn sttt;
    }
}