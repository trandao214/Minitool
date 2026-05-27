namespace MiniTool
{
    partial class frmMapDiaChi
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
            this.cbdmXa = new System.Windows.Forms.ComboBox();
            this.cbdmHuyen = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbdmTinh = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbbvXa = new System.Windows.Forms.ComboBox();
            this.cbbvHuyen = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbbvTinh = new System.Windows.Forms.ComboBox();
            this.btnCapnhat = new System.Windows.Forms.Button();
            this.btnKetthuc = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbdmXa);
            this.groupBox1.Controls.Add(this.cbdmHuyen);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cbdmTinh);
            this.groupBox1.Location = new System.Drawing.Point(13, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(949, 104);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh mục 130";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // cbdmXa
            // 
            this.cbdmXa.FormattingEnabled = true;
            this.cbdmXa.Location = new System.Drawing.Point(691, 40);
            this.cbdmXa.Name = "cbdmXa";
            this.cbdmXa.Size = new System.Drawing.Size(220, 24);
            this.cbdmXa.TabIndex = 5;
            this.cbdmXa.SelectedIndexChanged += new System.EventHandler(this.cbdmXa_SelectedIndexChanged);
            // 
            // cbdmHuyen
            // 
            this.cbdmHuyen.FormattingEnabled = true;
            this.cbdmHuyen.Location = new System.Drawing.Point(397, 40);
            this.cbdmHuyen.Name = "cbdmHuyen";
            this.cbdmHuyen.Size = new System.Drawing.Size(220, 24);
            this.cbdmHuyen.TabIndex = 4;
            this.cbdmHuyen.SelectedIndexChanged += new System.EventHandler(this.cbdmHuyen_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(660, 43);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(25, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "Xã";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(342, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Huyện";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tỉnh";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // cbdmTinh
            // 
            this.cbdmTinh.FormattingEnabled = true;
            this.cbdmTinh.Location = new System.Drawing.Point(49, 40);
            this.cbdmTinh.Name = "cbdmTinh";
            this.cbdmTinh.Size = new System.Drawing.Size(252, 24);
            this.cbdmTinh.TabIndex = 0;
            this.cbdmTinh.SelectedIndexChanged += new System.EventHandler(this.cbdmTinh_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbbvXa);
            this.groupBox2.Controls.Add(this.cbbvHuyen);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.cbbvTinh);
            this.groupBox2.Location = new System.Drawing.Point(13, 123);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(949, 104);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh mục Bệnh viện";
            // 
            // cbbvXa
            // 
            this.cbbvXa.FormattingEnabled = true;
            this.cbbvXa.Location = new System.Drawing.Point(691, 40);
            this.cbbvXa.Name = "cbbvXa";
            this.cbbvXa.Size = new System.Drawing.Size(220, 24);
            this.cbbvXa.TabIndex = 5;
            this.cbbvXa.SelectedIndexChanged += new System.EventHandler(this.cbbvXa_SelectedIndexChanged);
            // 
            // cbbvHuyen
            // 
            this.cbbvHuyen.FormattingEnabled = true;
            this.cbbvHuyen.Location = new System.Drawing.Point(397, 40);
            this.cbbvHuyen.Name = "cbbvHuyen";
            this.cbbvHuyen.Size = new System.Drawing.Size(220, 24);
            this.cbbvHuyen.TabIndex = 4;
            this.cbbvHuyen.SelectedIndexChanged += new System.EventHandler(this.cbbvHuyen_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(660, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(25, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Xã";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(342, 43);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 17);
            this.label5.TabIndex = 2;
            this.label5.Text = "Huyện";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(36, 17);
            this.label6.TabIndex = 1;
            this.label6.Text = "Tỉnh";
            // 
            // cbbvTinh
            // 
            this.cbbvTinh.FormattingEnabled = true;
            this.cbbvTinh.Location = new System.Drawing.Point(49, 40);
            this.cbbvTinh.Name = "cbbvTinh";
            this.cbbvTinh.Size = new System.Drawing.Size(252, 24);
            this.cbbvTinh.TabIndex = 0;
            this.cbbvTinh.SelectedIndexChanged += new System.EventHandler(this.cbbvTinh_SelectedIndexChanged);
            // 
            // btnCapnhat
            // 
            this.btnCapnhat.Enabled = false;
            this.btnCapnhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapnhat.ForeColor = System.Drawing.Color.Blue;
            this.btnCapnhat.Location = new System.Drawing.Point(13, 234);
            this.btnCapnhat.Name = "btnCapnhat";
            this.btnCapnhat.Size = new System.Drawing.Size(91, 44);
            this.btnCapnhat.TabIndex = 7;
            this.btnCapnhat.Text = "Cập nhật";
            this.btnCapnhat.UseVisualStyleBackColor = true;
            this.btnCapnhat.Click += new System.EventHandler(this.btnCapnhat_Click);
            // 
            // btnKetthuc
            // 
            this.btnKetthuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKetthuc.ForeColor = System.Drawing.Color.Red;
            this.btnKetthuc.Location = new System.Drawing.Point(110, 234);
            this.btnKetthuc.Name = "btnKetthuc";
            this.btnKetthuc.Size = new System.Drawing.Size(91, 44);
            this.btnKetthuc.TabIndex = 8;
            this.btnKetthuc.Text = "Kết thúc";
            this.btnKetthuc.UseVisualStyleBackColor = true;
            this.btnKetthuc.Click += new System.EventHandler(this.btnKetthuc_Click);
            // 
            // frmMapDiaChi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(974, 436);
            this.Controls.Add(this.btnKetthuc);
            this.Controls.Add(this.btnCapnhat);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.Name = "frmMapDiaChi";
            this.Text = "Địa chỉ 130";
            this.Load += new System.EventHandler(this.frmMapDiaChi_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbdmTinh;
        private System.Windows.Forms.ComboBox cbdmXa;
        private System.Windows.Forms.ComboBox cbdmHuyen;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cbbvXa;
        private System.Windows.Forms.ComboBox cbbvHuyen;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbbvTinh;
        private System.Windows.Forms.Button btnCapnhat;
        private System.Windows.Forms.Button btnKetthuc;
    }
}