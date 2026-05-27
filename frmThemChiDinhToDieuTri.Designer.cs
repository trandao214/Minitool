namespace MiniTool
{
    partial class frmThemChiDinhToDieuTri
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
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtNgayvv = new System.Windows.Forms.TextBox();
            this.txtKhoa = new System.Windows.Forms.TextBox();
            this.txtDiachi = new System.Windows.Forms.TextBox();
            this.txtNgaysinh = new System.Windows.Forms.TextBox();
            this.txtHoten = new System.Windows.Forms.TextBox();
            this.txtMabn = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.stt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.soluong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mavp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnKetthuc = new System.Windows.Forms.Button();
            this.chkChon = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.sttcd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tencd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.soluongcd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvtcd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtNgaycd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mavpcd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idcd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idtodieutri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã BN";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(245, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Họ tên";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(598, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ngày sinh";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 80);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Địa chỉ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 119);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Khoa";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(248, 119);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Ngày vào viện";
            // 
            // treeView1
            // 
            this.treeView1.BackColor = System.Drawing.SystemColors.Info;
            this.treeView1.Location = new System.Drawing.Point(842, 13);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(216, 648);
            this.treeView1.TabIndex = 6;
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtNgayvv);
            this.groupBox1.Controls.Add(this.txtKhoa);
            this.groupBox1.Controls.Add(this.txtDiachi);
            this.groupBox1.Controls.Add(this.txtNgaysinh);
            this.groupBox1.Controls.Add(this.txtHoten);
            this.groupBox1.Controls.Add(this.txtMabn);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(815, 166);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin bệnh nhân";
            // 
            // txtNgayvv
            // 
            this.txtNgayvv.Location = new System.Drawing.Point(353, 119);
            this.txtNgayvv.Name = "txtNgayvv";
            this.txtNgayvv.ReadOnly = true;
            this.txtNgayvv.Size = new System.Drawing.Size(209, 22);
            this.txtNgayvv.TabIndex = 11;
            // 
            // txtKhoa
            // 
            this.txtKhoa.Location = new System.Drawing.Point(68, 119);
            this.txtKhoa.Name = "txtKhoa";
            this.txtKhoa.ReadOnly = true;
            this.txtKhoa.Size = new System.Drawing.Size(174, 22);
            this.txtKhoa.TabIndex = 10;
            // 
            // txtDiachi
            // 
            this.txtDiachi.Location = new System.Drawing.Point(68, 80);
            this.txtDiachi.Name = "txtDiachi";
            this.txtDiachi.ReadOnly = true;
            this.txtDiachi.Size = new System.Drawing.Size(708, 22);
            this.txtDiachi.TabIndex = 9;
            // 
            // txtNgaysinh
            // 
            this.txtNgaysinh.Location = new System.Drawing.Point(676, 44);
            this.txtNgaysinh.Name = "txtNgaysinh";
            this.txtNgaysinh.ReadOnly = true;
            this.txtNgaysinh.Size = new System.Drawing.Size(100, 22);
            this.txtNgaysinh.TabIndex = 8;
            // 
            // txtHoten
            // 
            this.txtHoten.Location = new System.Drawing.Point(302, 44);
            this.txtHoten.Name = "txtHoten";
            this.txtHoten.ReadOnly = true;
            this.txtHoten.Size = new System.Drawing.Size(275, 22);
            this.txtHoten.TabIndex = 7;
            // 
            // txtMabn
            // 
            this.txtMabn.Location = new System.Drawing.Point(68, 44);
            this.txtMabn.Name = "txtMabn";
            this.txtMabn.Size = new System.Drawing.Size(100, 22);
            this.txtMabn.TabIndex = 6;
            this.txtMabn.TextChanged += new System.EventHandler(this.txtMabn_TextChanged);
            this.txtMabn.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMabn_KeyDown);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dataGridView1);
            this.groupBox2.Location = new System.Drawing.Point(12, 198);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(815, 267);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Chỉ định trên tờ điều trị";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.stt,
            this.ten,
            this.soluong,
            this.dvt,
            this.mavp});
            this.dataGridView1.Location = new System.Drawing.Point(7, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(802, 222);
            this.dataGridView1.TabIndex = 0;
            // 
            // stt
            // 
            this.stt.DataPropertyName = "stt";
            this.stt.HeaderText = "STT";
            this.stt.MinimumWidth = 6;
            this.stt.Name = "stt";
            this.stt.ReadOnly = true;
            this.stt.Width = 50;
            // 
            // ten
            // 
            this.ten.DataPropertyName = "ten";
            this.ten.HeaderText = "Tên";
            this.ten.MinimumWidth = 6;
            this.ten.Name = "ten";
            this.ten.ReadOnly = true;
            this.ten.Width = 400;
            // 
            // soluong
            // 
            this.soluong.DataPropertyName = "soluong";
            this.soluong.HeaderText = "Số lượng";
            this.soluong.MinimumWidth = 6;
            this.soluong.Name = "soluong";
            this.soluong.ReadOnly = true;
            this.soluong.Width = 50;
            // 
            // dvt
            // 
            this.dvt.DataPropertyName = "dvt";
            this.dvt.HeaderText = "ĐVT";
            this.dvt.MinimumWidth = 6;
            this.dvt.Name = "dvt";
            this.dvt.ReadOnly = true;
            this.dvt.Width = 50;
            // 
            // mavp
            // 
            this.mavp.DataPropertyName = "mavp";
            this.mavp.HeaderText = "mavp";
            this.mavp.MinimumWidth = 6;
            this.mavp.Name = "mavp";
            this.mavp.ReadOnly = true;
            this.mavp.Visible = false;
            this.mavp.Width = 125;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dataGridView2);
            this.groupBox3.Location = new System.Drawing.Point(12, 471);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(815, 196);
            this.groupBox3.TabIndex = 9;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Chỉ định không trên tờ điều  trị";
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkChon,
            this.sttcd,
            this.tencd,
            this.soluongcd,
            this.dvtcd,
            this.txtNgaycd,
            this.mavpcd,
            this.idcd,
            this.idtodieutri});
            this.dataGridView2.Location = new System.Drawing.Point(6, 22);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(802, 168);
            this.dataGridView2.TabIndex = 0;
            this.dataGridView2.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView2_RowHeaderMouseClick);
            // 
            // btnInsert
            // 
            this.btnInsert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInsert.Enabled = false;
            this.btnInsert.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnInsert.Location = new System.Drawing.Point(19, 673);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(111, 35);
            this.btnInsert.TabIndex = 10;
            this.btnInsert.Text = "Insert";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // btnKetthuc
            // 
            this.btnKetthuc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKetthuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKetthuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKetthuc.Location = new System.Drawing.Point(137, 674);
            this.btnKetthuc.Name = "btnKetthuc";
            this.btnKetthuc.Size = new System.Drawing.Size(104, 34);
            this.btnKetthuc.TabIndex = 11;
            this.btnKetthuc.Text = "Kết thúc";
            this.btnKetthuc.UseVisualStyleBackColor = true;
            this.btnKetthuc.Click += new System.EventHandler(this.btnKetthuc_Click);
            // 
            // chkChon
            // 
            this.chkChon.HeaderText = "Chọn";
            this.chkChon.MinimumWidth = 6;
            this.chkChon.Name = "chkChon";
            this.chkChon.Width = 50;
            // 
            // sttcd
            // 
            this.sttcd.HeaderText = "STT";
            this.sttcd.MinimumWidth = 6;
            this.sttcd.Name = "sttcd";
            this.sttcd.ReadOnly = true;
            this.sttcd.Width = 50;
            // 
            // tencd
            // 
            this.tencd.DataPropertyName = "tencd";
            this.tencd.HeaderText = "Tên";
            this.tencd.MinimumWidth = 6;
            this.tencd.Name = "tencd";
            this.tencd.ReadOnly = true;
            this.tencd.Width = 400;
            // 
            // soluongcd
            // 
            this.soluongcd.DataPropertyName = "soluongcd";
            this.soluongcd.HeaderText = "Số lượng";
            this.soluongcd.MinimumWidth = 6;
            this.soluongcd.Name = "soluongcd";
            this.soluongcd.ReadOnly = true;
            this.soluongcd.Width = 50;
            // 
            // dvtcd
            // 
            this.dvtcd.DataPropertyName = "dvtcd";
            this.dvtcd.HeaderText = "ĐVT";
            this.dvtcd.MinimumWidth = 6;
            this.dvtcd.Name = "dvtcd";
            this.dvtcd.ReadOnly = true;
            this.dvtcd.Width = 50;
            // 
            // txtNgaycd
            // 
            this.txtNgaycd.DataPropertyName = "ngaycd";
            this.txtNgaycd.HeaderText = "Ngày chỉ định";
            this.txtNgaycd.MinimumWidth = 6;
            this.txtNgaycd.Name = "txtNgaycd";
            this.txtNgaycd.ReadOnly = true;
            this.txtNgaycd.Width = 125;
            // 
            // mavpcd
            // 
            this.mavpcd.DataPropertyName = "mavpcd";
            this.mavpcd.HeaderText = "Mã VP";
            this.mavpcd.MinimumWidth = 6;
            this.mavpcd.Name = "mavpcd";
            this.mavpcd.ReadOnly = true;
            this.mavpcd.Visible = false;
            this.mavpcd.Width = 125;
            // 
            // idcd
            // 
            this.idcd.DataPropertyName = "idcd";
            this.idcd.HeaderText = "ID";
            this.idcd.MinimumWidth = 6;
            this.idcd.Name = "idcd";
            this.idcd.ReadOnly = true;
            this.idcd.Visible = false;
            this.idcd.Width = 125;
            // 
            // idtodieutri
            // 
            this.idtodieutri.DataPropertyName = "idtodieutri";
            this.idtodieutri.HeaderText = "ID Tờ điều trị";
            this.idtodieutri.MinimumWidth = 6;
            this.idtodieutri.Name = "idtodieutri";
            this.idtodieutri.ReadOnly = true;
            this.idtodieutri.Visible = false;
            this.idtodieutri.Width = 125;
            // 
            // frmThemChiDinhToDieuTri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1079, 720);
            this.Controls.Add(this.btnKetthuc);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.treeView1);
            this.DoubleBuffered = true;
            this.Name = "frmThemChiDinhToDieuTri";
            this.Text = "Chỉnh sửa chỉ định tờ điều trị";
            this.Load += new System.EventHandler(this.frmThemChiDinhToDieuTri_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.TextBox txtNgayvv;
        private System.Windows.Forms.TextBox txtKhoa;
        private System.Windows.Forms.TextBox txtDiachi;
        private System.Windows.Forms.TextBox txtNgaysinh;
        private System.Windows.Forms.TextBox txtHoten;
        private System.Windows.Forms.TextBox txtMabn;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.DataGridViewTextBoxColumn stt;
        private System.Windows.Forms.DataGridViewTextBoxColumn ten;
        private System.Windows.Forms.DataGridViewTextBoxColumn soluong;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvt;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavp;
        private System.Windows.Forms.Button btnKetthuc;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkChon;
        private System.Windows.Forms.DataGridViewTextBoxColumn sttcd;
        private System.Windows.Forms.DataGridViewTextBoxColumn tencd;
        private System.Windows.Forms.DataGridViewTextBoxColumn soluongcd;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvtcd;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtNgaycd;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavpcd;
        private System.Windows.Forms.DataGridViewTextBoxColumn idcd;
        private System.Windows.Forms.DataGridViewTextBoxColumn idtodieutri;
    }
}