namespace MiniTool
{
    partial class frmSuaGioXN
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.tenxn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenkp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.trangthai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaychidinh = new DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn();
            this.ngaylaymau = new DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn();
            this.ngaykq = new DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn();
            this.mavp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maql = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mavaovien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaychidinh_old = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaylaymau_old = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaykq_old = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 7);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã BN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(194, 7);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ngày";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(51, 10);
            this.textBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(76, 20);
            this.textBox1.TabIndex = 2;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(248, 10);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(151, 20);
            this.dateTimePicker1.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(433, 6);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(82, 25);
            this.button1.TabIndex = 4;
            this.button1.Text = "Danh sách";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tenxn,
            this.tenkp,
            this.trangthai,
            this.ngaychidinh,
            this.ngaylaymau,
            this.ngaykq,
            this.mavp,
            this.id,
            this.maql,
            this.mavaovien,
            this.ngaychidinh_old,
            this.ngaylaymau_old,
            this.ngaykq_old});
            this.dataGridView1.Location = new System.Drawing.Point(11, 89);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(900, 204);
            this.dataGridView1.TabIndex = 5;
            // 
            // button2
            // 
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.Enabled = false;
            this.button2.Location = new System.Drawing.Point(11, 297);
            this.button2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(84, 31);
            this.button2.TabIndex = 6;
            this.button2.Text = "Cập nhật";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(11, 45);
            this.textBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(274, 20);
            this.textBox2.TabIndex = 7;
            // 
            // tenxn
            // 
            this.tenxn.DataPropertyName = "tenxn";
            this.tenxn.HeaderText = "Tên xét nghiệm";
            this.tenxn.Name = "tenxn";
            this.tenxn.Width = 200;
            // 
            // tenkp
            // 
            this.tenkp.DataPropertyName = "tenkp";
            this.tenkp.HeaderText = "Khoa phòng";
            this.tenkp.Name = "tenkp";
            this.tenkp.Width = 150;
            // 
            // trangthai
            // 
            this.trangthai.DataPropertyName = "trangthai";
            this.trangthai.HeaderText = "Trạng thái";
            this.trangthai.Name = "trangthai";
            this.trangthai.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // ngaychidinh
            // 
            // 
            // 
            // 
            this.ngaychidinh.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.ngaychidinh.BackgroundStyle.Class = "DataGridViewDateTimeBorder";
            this.ngaychidinh.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaychidinh.BackgroundStyle.TextColor = System.Drawing.SystemColors.ControlText;
            this.ngaychidinh.ButtonClear.Checked = true;
            this.ngaychidinh.CustomFormat = "MM/dd/yyyy HH:mm";
            this.ngaychidinh.DataPropertyName = "ngaychidinh";
            dataGridViewCellStyle2.Format = "dd/MM/yyyy HH:mm";
            this.ngaychidinh.DefaultCellStyle = dataGridViewCellStyle2;
            this.ngaychidinh.Format = DevComponents.Editors.eDateTimePickerFormat.Custom;
            this.ngaychidinh.HeaderText = "Ngày chỉ định";
            this.ngaychidinh.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Left;
            // 
            // 
            // 
            // 
            // 
            // 
            this.ngaychidinh.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaychidinh.MonthCalendar.CalendarDimensions = new System.Drawing.Size(1, 1);
            // 
            // 
            // 
            this.ngaychidinh.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaychidinh.MonthCalendar.DisplayMonth = new System.DateTime(2023, 5, 1, 0, 0, 0, 0);
            // 
            // 
            // 
            this.ngaychidinh.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaychidinh.Name = "ngaychidinh";
            this.ngaychidinh.Width = 120;
            // 
            // ngaylaymau
            // 
            // 
            // 
            // 
            this.ngaylaymau.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.ngaylaymau.BackgroundStyle.Class = "DataGridViewDateTimeBorder";
            this.ngaylaymau.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaylaymau.BackgroundStyle.TextColor = System.Drawing.SystemColors.ControlText;
            this.ngaylaymau.CustomFormat = "MM/dd/yyyy HH:mm";
            this.ngaylaymau.DataPropertyName = "ngaylaymau";
            this.ngaylaymau.Format = DevComponents.Editors.eDateTimePickerFormat.Custom;
            this.ngaylaymau.HeaderText = "Ngày lấy mẫu";
            this.ngaylaymau.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Left;
            // 
            // 
            // 
            // 
            // 
            // 
            this.ngaylaymau.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaylaymau.MonthCalendar.CalendarDimensions = new System.Drawing.Size(1, 1);
            // 
            // 
            // 
            this.ngaylaymau.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaylaymau.MonthCalendar.DisplayMonth = new System.DateTime(2023, 5, 1, 0, 0, 0, 0);
            // 
            // 
            // 
            this.ngaylaymau.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaylaymau.Name = "ngaylaymau";
            this.ngaylaymau.Width = 120;
            // 
            // ngaykq
            // 
            // 
            // 
            // 
            this.ngaykq.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.ngaykq.BackgroundStyle.Class = "DataGridViewDateTimeBorder";
            this.ngaykq.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaykq.BackgroundStyle.TextColor = System.Drawing.SystemColors.ControlText;
            this.ngaykq.CustomFormat = "MM/dd/yyyy HH:mm";
            this.ngaykq.DataPropertyName = "ngaykq";
            this.ngaykq.Format = DevComponents.Editors.eDateTimePickerFormat.Custom;
            this.ngaykq.HeaderText = "Ngày kết quả";
            this.ngaykq.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Left;
            // 
            // 
            // 
            // 
            // 
            // 
            this.ngaykq.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaykq.MonthCalendar.CalendarDimensions = new System.Drawing.Size(1, 1);
            // 
            // 
            // 
            this.ngaykq.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaykq.MonthCalendar.DisplayMonth = new System.DateTime(2023, 5, 1, 0, 0, 0, 0);
            // 
            // 
            // 
            this.ngaykq.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaykq.Name = "ngaykq";
            this.ngaykq.Width = 120;
            // 
            // mavp
            // 
            this.mavp.DataPropertyName = "mavp";
            this.mavp.HeaderText = "mã vp";
            this.mavp.Name = "mavp";
            this.mavp.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.mavp.Visible = false;
            // 
            // id
            // 
            this.id.DataPropertyName = "id";
            this.id.HeaderText = "Id";
            this.id.Name = "id";
            this.id.Visible = false;
            // 
            // maql
            // 
            this.maql.DataPropertyName = "maql";
            this.maql.HeaderText = "Mã QL";
            this.maql.Name = "maql";
            this.maql.Visible = false;
            // 
            // mavaovien
            // 
            this.mavaovien.DataPropertyName = "mavaovien";
            this.mavaovien.HeaderText = "Mã vào viện";
            this.mavaovien.Name = "mavaovien";
            this.mavaovien.Visible = false;
            // 
            // ngaychidinh_old
            // 
            this.ngaychidinh_old.DataPropertyName = "ngaychidinh_old";
            this.ngaychidinh_old.HeaderText = "Ngày chỉ định cũ";
            this.ngaychidinh_old.Name = "ngaychidinh_old";
            this.ngaychidinh_old.Visible = false;
            // 
            // ngaylaymau_old
            // 
            this.ngaylaymau_old.DataPropertyName = "ngaylaymau_old";
            this.ngaylaymau_old.HeaderText = "ngày lẫy mẫu cú";
            this.ngaylaymau_old.Name = "ngaylaymau_old";
            this.ngaylaymau_old.Visible = false;
            // 
            // ngaykq_old
            // 
            this.ngaykq_old.DataPropertyName = "ngaykq_old";
            this.ngaykq_old.HeaderText = "ngày kết quả cũ";
            this.ngaykq_old.Name = "ngaykq_old";
            this.ngaykq_old.Visible = false;
            // 
            // frmSuaGioXN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(927, 391);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmSuaGioXN";
            this.Text = "frmSuaGioXN";
            this.Load += new System.EventHandler(this.frmSuaGioXN_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenxn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenkp;
        private System.Windows.Forms.DataGridViewTextBoxColumn trangthai;
        private DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn ngaychidinh;
        private DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn ngaylaymau;
        private DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn ngaykq;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavp;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn maql;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavaovien;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaychidinh_old;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaylaymau_old;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaykq_old;
    }
}