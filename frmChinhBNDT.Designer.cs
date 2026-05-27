namespace MiniTool
{
    partial class frmChinhBNDT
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.hoten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngayvao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hiendien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.benhandt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mavaovien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maql = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.makp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.makp_dt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã BN";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(59, 13);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(279, 13);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Tìm";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.hoten,
            this.ngayvao,
            this.hiendien,
            this.benhandt,
            this.mavaovien,
            this.maql,
            this.makp,
            this.makp_dt});
            this.dataGridView1.Location = new System.Drawing.Point(12, 39);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(689, 150);
            this.dataGridView1.TabIndex = 3;
            // 
            // button2
            // 
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.Enabled = false;
            this.button2.Location = new System.Drawing.Point(16, 208);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(85, 26);
            this.button2.TabIndex = 4;
            this.button2.Text = "Cập nhật lại";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // hoten
            // 
            this.hoten.DataPropertyName = "hoten";
            this.hoten.HeaderText = "Họ tên";
            this.hoten.Name = "hoten";
            this.hoten.Width = 200;
            // 
            // ngayvao
            // 
            this.ngayvao.DataPropertyName = "ngayvao";
            this.ngayvao.HeaderText = "Ngày vào";
            this.ngayvao.Name = "ngayvao";
            this.ngayvao.Width = 150;
            // 
            // hiendien
            // 
            this.hiendien.DataPropertyName = "hiendien";
            this.hiendien.HeaderText = "Hiện diện";
            this.hiendien.Name = "hiendien";
            this.hiendien.Width = 150;
            // 
            // benhandt
            // 
            this.benhandt.DataPropertyName = "benhandt";
            this.benhandt.HeaderText = "Khoa chuyển";
            this.benhandt.Name = "benhandt";
            this.benhandt.Width = 150;
            // 
            // mavaovien
            // 
            this.mavaovien.DataPropertyName = "mavaovien";
            this.mavaovien.HeaderText = "Mã vào viện";
            this.mavaovien.Name = "mavaovien";
            this.mavaovien.Visible = false;
            this.mavaovien.Width = 150;
            // 
            // maql
            // 
            this.maql.DataPropertyName = "maql";
            this.maql.HeaderText = "Mã QL";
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
            // makp_dt
            // 
            this.makp_dt.DataPropertyName = "makp_dt";
            this.makp_dt.HeaderText = "makp dt";
            this.makp_dt.Name = "makp_dt";
            this.makp_dt.Visible = false;
            // 
            // frmChinhBNDT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(717, 261);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "frmChinhBNDT";
            this.Text = "Cập nhật lại bệnh nhân chuyển khoa";
            this.Load += new System.EventHandler(this.frmChinhBNDT_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridViewTextBoxColumn hoten;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngayvao;
        private System.Windows.Forms.DataGridViewTextBoxColumn hiendien;
        private System.Windows.Forms.DataGridViewTextBoxColumn benhandt;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavaovien;
        private System.Windows.Forms.DataGridViewTextBoxColumn maql;
        private System.Windows.Forms.DataGridViewTextBoxColumn makp;
        private System.Windows.Forms.DataGridViewTextBoxColumn makp_dt;
    }
}