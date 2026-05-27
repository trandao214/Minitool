namespace MiniTool
{
    partial class frmCapNhatGiaXang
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gia_th = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gia_bh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gia_dv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gia_nn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gia_cs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.txtGia = new System.Windows.Forms.TextBox();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnKetThuc = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Location = new System.Drawing.Point(34, 32);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(915, 590);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh sách tiền xăng";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.ten,
            this.gia_th,
            this.gia_bh,
            this.gia_dv,
            this.gia_nn,
            this.gia_cs});
            this.dataGridView1.Location = new System.Drawing.Point(6, 53);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(900, 524);
            this.dataGridView1.TabIndex = 0;
            // 
            // id
            // 
            this.id.DataPropertyName = "id";
            this.id.HeaderText = "ID";
            this.id.Name = "id";
            this.id.Visible = false;
            // 
            // ten
            // 
            this.ten.DataPropertyName = "ten";
            this.ten.HeaderText = "Tên";
            this.ten.Name = "ten";
            this.ten.ReadOnly = true;
            this.ten.Width = 350;
            // 
            // gia_th
            // 
            this.gia_th.DataPropertyName = "gia_th";
            this.gia_th.HeaderText = "Giá TH";
            this.gia_th.Name = "gia_th";
            this.gia_th.ReadOnly = true;
            this.gia_th.Width = 50;
            // 
            // gia_bh
            // 
            this.gia_bh.DataPropertyName = "gia_bh";
            this.gia_bh.HeaderText = "Giá BH";
            this.gia_bh.Name = "gia_bh";
            this.gia_bh.ReadOnly = true;
            this.gia_bh.Width = 50;
            // 
            // gia_dv
            // 
            this.gia_dv.DataPropertyName = "gia_dv";
            this.gia_dv.HeaderText = "Giá DV";
            this.gia_dv.Name = "gia_dv";
            this.gia_dv.ReadOnly = true;
            this.gia_dv.Width = 50;
            // 
            // gia_nn
            // 
            this.gia_nn.DataPropertyName = "gia_nn";
            this.gia_nn.HeaderText = "Giá NN";
            this.gia_nn.Name = "gia_nn";
            this.gia_nn.ReadOnly = true;
            this.gia_nn.Width = 50;
            // 
            // gia_cs
            // 
            this.gia_cs.DataPropertyName = "gia_cs";
            this.gia_cs.HeaderText = "Giá CS";
            this.gia_cs.Name = "gia_cs";
            this.gia_cs.ReadOnly = true;
            this.gia_cs.Width = 50;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(955, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Giá mới";
            // 
            // txtGia
            // 
            this.txtGia.Location = new System.Drawing.Point(1018, 85);
            this.txtGia.Name = "txtGia";
            this.txtGia.Size = new System.Drawing.Size(143, 22);
            this.txtGia.TabIndex = 2;
            this.txtGia.TextChanged += new System.EventHandler(this.txtGia_TextChanged);
            this.txtGia.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGia_KeyDown);
            this.txtGia.Leave += new System.EventHandler(this.txtGia_Leave);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat.Enabled = false;
            this.btnCapNhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.ForeColor = System.Drawing.Color.Blue;
            this.btnCapNhat.Location = new System.Drawing.Point(958, 140);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(142, 74);
            this.btnCapNhat.TabIndex = 3;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnKetThuc
            // 
            this.btnKetThuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKetThuc.ForeColor = System.Drawing.Color.Red;
            this.btnKetThuc.Location = new System.Drawing.Point(1107, 140);
            this.btnKetThuc.Name = "btnKetThuc";
            this.btnKetThuc.Size = new System.Drawing.Size(118, 74);
            this.btnKetThuc.TabIndex = 4;
            this.btnKetThuc.Text = "Kết thúc";
            this.btnKetThuc.UseVisualStyleBackColor = true;
            this.btnKetThuc.Click += new System.EventHandler(this.btnKetThuc_Click);
            // 
            // frmCapNhatGiaXang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1224, 621);
            this.Controls.Add(this.btnKetThuc);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.txtGia);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.Name = "frmCapNhatGiaXang";
            this.Text = "Cập nhật giá xăng xe";
            this.Load += new System.EventHandler(this.frmCapNhatGiaXang_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtGia;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn ten;
        private System.Windows.Forms.DataGridViewTextBoxColumn gia_th;
        private System.Windows.Forms.DataGridViewTextBoxColumn gia_bh;
        private System.Windows.Forms.DataGridViewTextBoxColumn gia_dv;
        private System.Windows.Forms.DataGridViewTextBoxColumn gia_nn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gia_cs;
        private System.Windows.Forms.Button btnKetThuc;
    }
}