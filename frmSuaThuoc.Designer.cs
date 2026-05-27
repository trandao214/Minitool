namespace MiniTool
{
    partial class frmSuaThuoc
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
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMabn = new System.Windows.Forms.TextBox();
            this.txtKhoaphong = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtHoten = new System.Windows.Forms.TextBox();
            this.txtDiachi = new System.Windows.Forms.TextBox();
            this.txtNgaysinh = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.msTungay = new System.Windows.Forms.MaskedTextBox();
            this.msDenngay = new System.Windows.Forms.MaskedTextBox();
            this.btnXem = new System.Windows.Forms.Button();
            this.btnCapnhat = new System.Windows.Forms.Button();
            this.btnKethuc = new System.Windows.Forms.Button();
            this.txtNgayvv = new System.Windows.Forms.TextBox();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mabd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.madoituong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.soluong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.doituong = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.khoaphong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.xxx = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã BN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(198, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ngày vào";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 123);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Khoa phòng";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.mabd,
            this.madoituong,
            this.ten,
            this.ngay,
            this.soluong,
            this.doituong,
            this.khoaphong,
            this.xxx});
            this.dataGridView1.Location = new System.Drawing.Point(19, 180);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(692, 194);
            this.dataGridView1.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 162);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Từ ngày";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(198, 157);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "Đến ngày";
            // 
            // txtMabn
            // 
            this.txtMabn.Location = new System.Drawing.Point(84, 26);
            this.txtMabn.Name = "txtMabn";
            this.txtMabn.Size = new System.Drawing.Size(100, 20);
            this.txtMabn.TabIndex = 7;
            this.txtMabn.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMabn_KeyDown);
            // 
            // txtKhoaphong
            // 
            this.txtKhoaphong.Location = new System.Drawing.Point(84, 120);
            this.txtKhoaphong.Name = "txtKhoaphong";
            this.txtKhoaphong.ReadOnly = true;
            this.txtKhoaphong.Size = new System.Drawing.Size(292, 20);
            this.txtKhoaphong.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 59);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 13);
            this.label7.TabIndex = 11;
            this.label7.Text = "Họ tên";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(16, 92);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 13);
            this.label8.TabIndex = 12;
            this.label8.Text = "Địa chỉ";
            // 
            // txtHoten
            // 
            this.txtHoten.Location = new System.Drawing.Point(84, 59);
            this.txtHoten.Name = "txtHoten";
            this.txtHoten.Size = new System.Drawing.Size(317, 20);
            this.txtHoten.TabIndex = 13;
            // 
            // txtDiachi
            // 
            this.txtDiachi.Location = new System.Drawing.Point(84, 89);
            this.txtDiachi.Name = "txtDiachi";
            this.txtDiachi.Size = new System.Drawing.Size(580, 20);
            this.txtDiachi.TabIndex = 14;
            // 
            // txtNgaysinh
            // 
            this.txtNgaysinh.Location = new System.Drawing.Point(538, 59);
            this.txtNgaysinh.Name = "txtNgaysinh";
            this.txtNgaysinh.ReadOnly = true;
            this.txtNgaysinh.Size = new System.Drawing.Size(125, 20);
            this.txtNgaysinh.TabIndex = 15;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(478, 62);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 13);
            this.label9.TabIndex = 16;
            this.label9.Text = "Ngày sinh";
            // 
            // msTungay
            // 
            this.msTungay.Location = new System.Drawing.Point(84, 154);
            this.msTungay.Mask = "##/##/####";
            this.msTungay.Name = "msTungay";
            this.msTungay.Size = new System.Drawing.Size(108, 20);
            this.msTungay.TabIndex = 17;
            // 
            // msDenngay
            // 
            this.msDenngay.Location = new System.Drawing.Point(257, 154);
            this.msDenngay.Mask = "##/##/####";
            this.msDenngay.Name = "msDenngay";
            this.msDenngay.Size = new System.Drawing.Size(119, 20);
            this.msDenngay.TabIndex = 18;
            // 
            // btnXem
            // 
            this.btnXem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXem.Enabled = false;
            this.btnXem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXem.ForeColor = System.Drawing.Color.Lime;
            this.btnXem.Location = new System.Drawing.Point(16, 417);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(77, 32);
            this.btnXem.TabIndex = 19;
            this.btnXem.Text = "Xem";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // btnCapnhat
            // 
            this.btnCapnhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapnhat.Enabled = false;
            this.btnCapnhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapnhat.ForeColor = System.Drawing.Color.Blue;
            this.btnCapnhat.Location = new System.Drawing.Point(99, 417);
            this.btnCapnhat.Name = "btnCapnhat";
            this.btnCapnhat.Size = new System.Drawing.Size(85, 32);
            this.btnCapnhat.TabIndex = 20;
            this.btnCapnhat.Text = "Cập nhật";
            this.btnCapnhat.UseVisualStyleBackColor = true;
            this.btnCapnhat.Click += new System.EventHandler(this.btnCapnhat_Click);
            // 
            // btnKethuc
            // 
            this.btnKethuc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKethuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKethuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKethuc.Location = new System.Drawing.Point(192, 417);
            this.btnKethuc.Name = "btnKethuc";
            this.btnKethuc.Size = new System.Drawing.Size(78, 32);
            this.btnKethuc.TabIndex = 21;
            this.btnKethuc.Text = "Kết thúc";
            this.btnKethuc.UseVisualStyleBackColor = true;
            this.btnKethuc.Click += new System.EventHandler(this.btnKethuc_Click);
            // 
            // txtNgayvv
            // 
            this.txtNgayvv.Location = new System.Drawing.Point(257, 27);
            this.txtNgayvv.Name = "txtNgayvv";
            this.txtNgayvv.ReadOnly = true;
            this.txtNgayvv.Size = new System.Drawing.Size(144, 20);
            this.txtNgayvv.TabIndex = 22;
            // 
            // id
            // 
            this.id.DataPropertyName = "id";
            this.id.HeaderText = "ID";
            this.id.Name = "id";
            this.id.Visible = false;
            // 
            // mabd
            // 
            this.mabd.DataPropertyName = "mabd";
            this.mabd.HeaderText = "mabd";
            this.mabd.Name = "mabd";
            this.mabd.Visible = false;
            // 
            // madoituong
            // 
            this.madoituong.DataPropertyName = "madoituong";
            this.madoituong.HeaderText = "Mã đối tượng";
            this.madoituong.Name = "madoituong";
            this.madoituong.Visible = false;
            // 
            // ten
            // 
            this.ten.DataPropertyName = "ten";
            this.ten.HeaderText = "Tên";
            this.ten.Name = "ten";
            this.ten.Width = 250;
            // 
            // ngay
            // 
            this.ngay.DataPropertyName = "ngay";
            this.ngay.HeaderText = "Ngày";
            this.ngay.Name = "ngay";
            this.ngay.Width = 150;
            // 
            // soluong
            // 
            this.soluong.DataPropertyName = "soluong";
            this.soluong.HeaderText = "Số lượng";
            this.soluong.Name = "soluong";
            this.soluong.Width = 50;
            // 
            // doituong
            // 
            this.doituong.HeaderText = "Đối tượng";
            this.doituong.Name = "doituong";
            // 
            // khoaphong
            // 
            this.khoaphong.DataPropertyName = "khoaphong";
            this.khoaphong.HeaderText = "Khoa phòng";
            this.khoaphong.Name = "khoaphong";
            this.khoaphong.Width = 150;
            // 
            // xxx
            // 
            this.xxx.DataPropertyName = "thangud";
            this.xxx.HeaderText = "Tháng UD";
            this.xxx.Name = "xxx";
            this.xxx.Visible = false;
            // 
            // frmSuaThuoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 470);
            this.Controls.Add(this.txtNgayvv);
            this.Controls.Add(this.btnKethuc);
            this.Controls.Add(this.btnCapnhat);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.msDenngay);
            this.Controls.Add(this.msTungay);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtNgaysinh);
            this.Controls.Add(this.txtDiachi);
            this.Controls.Add(this.txtHoten);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtKhoaphong);
            this.Controls.Add(this.txtMabn);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "frmSuaThuoc";
            this.Text = "Sửa Thuốc";
            this.Load += new System.EventHandler(this.frmSuaThuoc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMabn;
        private System.Windows.Forms.TextBox txtKhoaphong;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtHoten;
        private System.Windows.Forms.TextBox txtDiachi;
        private System.Windows.Forms.TextBox txtNgaysinh;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.MaskedTextBox msTungay;
        private System.Windows.Forms.MaskedTextBox msDenngay;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnCapnhat;
        private System.Windows.Forms.Button btnKethuc;
        private System.Windows.Forms.TextBox txtNgayvv;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn mabd;
        private System.Windows.Forms.DataGridViewTextBoxColumn madoituong;
        private System.Windows.Forms.DataGridViewTextBoxColumn ten;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngay;
        private System.Windows.Forms.DataGridViewTextBoxColumn soluong;
        private System.Windows.Forms.DataGridViewComboBoxColumn doituong;
        private System.Windows.Forms.DataGridViewTextBoxColumn khoaphong;
        private System.Windows.Forms.DataGridViewTextBoxColumn xxx;
    }
}