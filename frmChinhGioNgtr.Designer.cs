namespace MiniTool
{
    partial class frmChinhGioNgtr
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtMabn = new System.Windows.Forms.TextBox();
            this.cbNgay = new System.Windows.Forms.ComboBox();
            this.txtHoten = new System.Windows.Forms.TextBox();
            this.txtPhai = new System.Windows.Forms.TextBox();
            this.txtNamsinh = new System.Windows.Forms.TextBox();
            this.txtDiachi = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnCapnhat = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.tenkp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaytiepdon = new DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn();
            this.ngayKham = new DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn();
            this.ngayKetthuc = new DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn();
            this.maql_tiepdon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mavaovien_tiepdon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maql_pk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mavaovien_pk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.makp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã BN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(266, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ngày khám";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Họ tên";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(384, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Giới tính";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(543, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Ngáy sinh";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(30, 113);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Địa chỉ";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tenkp,
            this.ngaytiepdon,
            this.ngayKham,
            this.ngayKetthuc,
            this.maql_tiepdon,
            this.mavaovien_tiepdon,
            this.maql_pk,
            this.mavaovien_pk,
            this.makp});
            this.dataGridView1.Location = new System.Drawing.Point(33, 153);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(837, 150);
            this.dataGridView1.TabIndex = 6;
            this.dataGridView1.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dataGridView1_CellBeginEdit);
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            // 
            // txtMabn
            // 
            this.txtMabn.Location = new System.Drawing.Point(87, 30);
            this.txtMabn.Name = "txtMabn";
            this.txtMabn.Size = new System.Drawing.Size(133, 22);
            this.txtMabn.TabIndex = 7;
            this.txtMabn.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMabn_KeyDown);
            // 
            // cbNgay
            // 
            this.cbNgay.FormattingEnabled = true;
            this.cbNgay.Location = new System.Drawing.Point(352, 26);
            this.cbNgay.Name = "cbNgay";
            this.cbNgay.Size = new System.Drawing.Size(174, 24);
            this.cbNgay.TabIndex = 8;
            this.cbNgay.SelectedValueChanged += new System.EventHandler(this.cbNgay_SelectedValueChanged);
            // 
            // txtHoten
            // 
            this.txtHoten.Location = new System.Drawing.Point(87, 70);
            this.txtHoten.Name = "txtHoten";
            this.txtHoten.ReadOnly = true;
            this.txtHoten.Size = new System.Drawing.Size(278, 22);
            this.txtHoten.TabIndex = 9;
            // 
            // txtPhai
            // 
            this.txtPhai.Location = new System.Drawing.Point(454, 69);
            this.txtPhai.Name = "txtPhai";
            this.txtPhai.ReadOnly = true;
            this.txtPhai.Size = new System.Drawing.Size(72, 22);
            this.txtPhai.TabIndex = 10;
            // 
            // txtNamsinh
            // 
            this.txtNamsinh.Location = new System.Drawing.Point(620, 69);
            this.txtNamsinh.Name = "txtNamsinh";
            this.txtNamsinh.ReadOnly = true;
            this.txtNamsinh.Size = new System.Drawing.Size(141, 22);
            this.txtNamsinh.TabIndex = 11;
            // 
            // txtDiachi
            // 
            this.txtDiachi.Location = new System.Drawing.Point(88, 113);
            this.txtDiachi.Name = "txtDiachi";
            this.txtDiachi.ReadOnly = true;
            this.txtDiachi.Size = new System.Drawing.Size(673, 22);
            this.txtDiachi.TabIndex = 12;
            // 
            // btnTim
            // 
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnTim.Location = new System.Drawing.Point(671, 23);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(90, 39);
            this.btnTim.TabIndex = 13;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // btnCapnhat
            // 
            this.btnCapnhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapnhat.Enabled = false;
            this.btnCapnhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapnhat.ForeColor = System.Drawing.Color.Blue;
            this.btnCapnhat.Location = new System.Drawing.Point(33, 316);
            this.btnCapnhat.Name = "btnCapnhat";
            this.btnCapnhat.Size = new System.Drawing.Size(139, 47);
            this.btnCapnhat.TabIndex = 14;
            this.btnCapnhat.Text = "Cập nhật";
            this.btnCapnhat.UseVisualStyleBackColor = true;
            this.btnCapnhat.Click += new System.EventHandler(this.btnCapnhat_Click);
            // 
            // button1
            // 
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Red;
            this.button1.Location = new System.Drawing.Point(178, 316);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(125, 47);
            this.button1.TabIndex = 15;
            this.button1.Text = "Kết thúc";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tenkp
            // 
            this.tenkp.DataPropertyName = "tenkp";
            this.tenkp.HeaderText = "Phòng khám";
            this.tenkp.MinimumWidth = 6;
            this.tenkp.Name = "tenkp";
            this.tenkp.ReadOnly = true;
            this.tenkp.Width = 150;
            // 
            // ngaytiepdon
            // 
            this.ngaytiepdon.BackColor = System.Drawing.SystemColors.Window;
            // 
            // 
            // 
            this.ngaytiepdon.BackgroundStyle.Class = "DataGridViewBorder";
            this.ngaytiepdon.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaytiepdon.Culture = new System.Globalization.CultureInfo("en-US");
            this.ngaytiepdon.DataPropertyName = "ngaytiepdon";
            this.ngaytiepdon.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ngaytiepdon.HeaderText = "Ngày tiếp đón";
            this.ngaytiepdon.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ngaytiepdon.Mask = "##/##/#### ##:##";
            this.ngaytiepdon.MinimumWidth = 6;
            this.ngaytiepdon.Name = "ngaytiepdon";
            this.ngaytiepdon.PasswordChar = '\0';
            this.ngaytiepdon.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ngaytiepdon.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ngaytiepdon.Text = "  /  /       :";
            this.ngaytiepdon.Width = 150;
            // 
            // ngayKham
            // 
            this.ngayKham.BackColor = System.Drawing.SystemColors.Window;
            // 
            // 
            // 
            this.ngayKham.BackgroundStyle.Class = "DataGridViewBorder";
            this.ngayKham.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngayKham.Culture = new System.Globalization.CultureInfo("en-US");
            this.ngayKham.DataPropertyName = "ngaykham";
            this.ngayKham.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ngayKham.HeaderText = "Ngày khám";
            this.ngayKham.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ngayKham.Mask = "##/##/#### ##:##";
            this.ngayKham.MinimumWidth = 6;
            this.ngayKham.Name = "ngayKham";
            this.ngayKham.PasswordChar = '\0';
            this.ngayKham.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ngayKham.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ngayKham.Text = "  /  /       :";
            this.ngayKham.Width = 150;
            // 
            // ngayKetthuc
            // 
            this.ngayKetthuc.BackColor = System.Drawing.SystemColors.Window;
            // 
            // 
            // 
            this.ngayKetthuc.BackgroundStyle.Class = "DataGridViewBorder";
            this.ngayKetthuc.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngayKetthuc.Culture = new System.Globalization.CultureInfo("en-US");
            this.ngayKetthuc.DataPropertyName = "ngayketthuc";
            this.ngayKetthuc.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ngayKetthuc.HeaderText = "Ngày kết thúc";
            this.ngayKetthuc.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ngayKetthuc.Mask = "##/##/#### ##:##";
            this.ngayKetthuc.MinimumWidth = 6;
            this.ngayKetthuc.Name = "ngayKetthuc";
            this.ngayKetthuc.PasswordChar = '\0';
            this.ngayKetthuc.PromptChar = ' ';
            this.ngayKetthuc.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ngayKetthuc.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ngayKetthuc.Text = "  /  /       :";
            this.ngayKetthuc.Width = 150;
            // 
            // maql_tiepdon
            // 
            this.maql_tiepdon.DataPropertyName = "maql_td";
            this.maql_tiepdon.HeaderText = "maql tiếp đón";
            this.maql_tiepdon.MinimumWidth = 6;
            this.maql_tiepdon.Name = "maql_tiepdon";
            this.maql_tiepdon.Visible = false;
            this.maql_tiepdon.Width = 125;
            // 
            // mavaovien_tiepdon
            // 
            this.mavaovien_tiepdon.DataPropertyName = "mavaovien_td";
            this.mavaovien_tiepdon.HeaderText = "mavaovien tiếp đón";
            this.mavaovien_tiepdon.MinimumWidth = 6;
            this.mavaovien_tiepdon.Name = "mavaovien_tiepdon";
            this.mavaovien_tiepdon.Visible = false;
            this.mavaovien_tiepdon.Width = 125;
            // 
            // maql_pk
            // 
            this.maql_pk.DataPropertyName = "maql_pk";
            this.maql_pk.HeaderText = "maql phòng khám";
            this.maql_pk.MinimumWidth = 6;
            this.maql_pk.Name = "maql_pk";
            this.maql_pk.Visible = false;
            this.maql_pk.Width = 125;
            // 
            // mavaovien_pk
            // 
            this.mavaovien_pk.DataPropertyName = "mavaovien_pk";
            this.mavaovien_pk.HeaderText = "mã vào viện phòng khám";
            this.mavaovien_pk.MinimumWidth = 6;
            this.mavaovien_pk.Name = "mavaovien_pk";
            this.mavaovien_pk.Visible = false;
            this.mavaovien_pk.Width = 125;
            // 
            // makp
            // 
            this.makp.DataPropertyName = "makp";
            this.makp.HeaderText = "mã KP";
            this.makp.MinimumWidth = 6;
            this.makp.Name = "makp";
            this.makp.Visible = false;
            this.makp.Width = 125;
            // 
            // frmChinhGioNgtr
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(901, 448);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnCapnhat);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtDiachi);
            this.Controls.Add(this.txtNamsinh);
            this.Controls.Add(this.txtPhai);
            this.Controls.Add(this.txtHoten);
            this.Controls.Add(this.cbNgay);
            this.Controls.Add(this.txtMabn);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "frmChinhGioNgtr";
            this.Text = "Sửa giờ bệnh nhân ngoại trú";
            this.Load += new System.EventHandler(this.frmChinhGioNgtr_Load);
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
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtMabn;
        private System.Windows.Forms.ComboBox cbNgay;
        private System.Windows.Forms.TextBox txtHoten;
        private System.Windows.Forms.TextBox txtPhai;
        private System.Windows.Forms.TextBox txtNamsinh;
        private System.Windows.Forms.TextBox txtDiachi;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnCapnhat;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenkp;
        private DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn ngaytiepdon;
        private DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn ngayKham;
        private DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn ngayKetthuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn maql_tiepdon;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavaovien_tiepdon;
        private System.Windows.Forms.DataGridViewTextBoxColumn maql_pk;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavaovien_pk;
        private System.Windows.Forms.DataGridViewTextBoxColumn makp;
    }
}