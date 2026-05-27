namespace MiniTool
{
    partial class frmBothongtinhoadon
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.cbDotDieutri = new System.Windows.Forms.ComboBox();
            this.mabn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hoten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenkp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngayvv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngayrv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.trangthai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idttrv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maql = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.makp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngayud = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã BN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(359, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ngày vao";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(77, 14);
            this.textBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 2;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mabn,
            this.hoten,
            this.tenkp,
            this.ngayvv,
            this.ngayrv,
            this.trangthai,
            this.idttrv,
            this.maql,
            this.makp,
            this.ngayud});
            this.dataGridView1.Location = new System.Drawing.Point(16, 66);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1211, 191);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_RowHeaderMouseClick);
            // 
            // button1
            // 
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Location = new System.Drawing.Point(714, 9);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(101, 33);
            this.button1.TabIndex = 5;
            this.button1.Text = "Tìm";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.Enabled = false;
            this.button2.Location = new System.Drawing.Point(16, 270);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(115, 37);
            this.button2.TabIndex = 6;
            this.button2.Text = "Bỏ hóa đơn";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.Enabled = false;
            this.button3.Location = new System.Drawing.Point(151, 268);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(155, 38);
            this.button3.TabIndex = 7;
            this.button3.Text = "Khôi phục hóa đơn";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // cbDotDieutri
            // 
            this.cbDotDieutri.FormattingEnabled = true;
            this.cbDotDieutri.Location = new System.Drawing.Point(433, 14);
            this.cbDotDieutri.Name = "cbDotDieutri";
            this.cbDotDieutri.Size = new System.Drawing.Size(214, 24);
            this.cbDotDieutri.TabIndex = 8;
            this.cbDotDieutri.SelectedValueChanged += new System.EventHandler(this.cbDotDieutri_SelectedValueChanged);
            // 
            // mabn
            // 
            this.mabn.DataPropertyName = "mabn";
            this.mabn.HeaderText = "Mã BN";
            this.mabn.Name = "mabn";
            // 
            // hoten
            // 
            this.hoten.DataPropertyName = "hoten";
            this.hoten.HeaderText = "Họ Tên";
            this.hoten.Name = "hoten";
            this.hoten.Width = 200;
            // 
            // tenkp
            // 
            this.tenkp.DataPropertyName = "tenkp";
            this.tenkp.HeaderText = "Khoa phòng";
            this.tenkp.Name = "tenkp";
            this.tenkp.Width = 200;
            // 
            // ngayvv
            // 
            this.ngayvv.DataPropertyName = "ngayvv";
            this.ngayvv.HeaderText = "Ngày vào";
            this.ngayvv.Name = "ngayvv";
            this.ngayvv.Width = 150;
            // 
            // ngayrv
            // 
            this.ngayrv.DataPropertyName = "ngayrv";
            this.ngayrv.HeaderText = "Ngày ra";
            this.ngayrv.Name = "ngayrv";
            this.ngayrv.Width = 150;
            // 
            // trangthai
            // 
            this.trangthai.DataPropertyName = "trangthai";
            this.trangthai.HeaderText = "Trạng thái";
            this.trangthai.Name = "trangthai";
            this.trangthai.ReadOnly = true;
            // 
            // idttrv
            // 
            this.idttrv.DataPropertyName = "idttrv";
            this.idttrv.HeaderText = "idttrv";
            this.idttrv.Name = "idttrv";
            this.idttrv.Visible = false;
            // 
            // maql
            // 
            this.maql.DataPropertyName = "maql";
            this.maql.HeaderText = "id";
            this.maql.Name = "maql";
            this.maql.Visible = false;
            // 
            // makp
            // 
            this.makp.DataPropertyName = "makp";
            this.makp.HeaderText = "makp";
            this.makp.Name = "makp";
            this.makp.Visible = false;
            // 
            // ngayud
            // 
            this.ngayud.DataPropertyName = "ngayud";
            this.ngayud.HeaderText = "Ngày UD";
            this.ngayud.Name = "ngayud";
            this.ngayud.ReadOnly = true;
            this.ngayud.Visible = false;
            // 
            // frmBothongtinhoadon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1239, 382);
            this.Controls.Add(this.cbDotDieutri);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmBothongtinhoadon";
            this.Text = "Khôi phục bệnh nhân nội trú";
            this.Load += new System.EventHandler(this.frmBothongtinhoadon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ComboBox cbDotDieutri;
        private System.Windows.Forms.DataGridViewTextBoxColumn mabn;
        private System.Windows.Forms.DataGridViewTextBoxColumn hoten;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenkp;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngayvv;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngayrv;
        private System.Windows.Forms.DataGridViewTextBoxColumn trangthai;
        private System.Windows.Forms.DataGridViewTextBoxColumn idttrv;
        private System.Windows.Forms.DataGridViewTextBoxColumn maql;
        private System.Windows.Forms.DataGridViewTextBoxColumn makp;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngayud;
    }
}