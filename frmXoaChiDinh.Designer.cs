namespace MiniTool
{
    partial class frmXoaChiDinh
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
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tenvp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.trangthai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngay = new DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn();
            this.khoaphong = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.doituong = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.khoaphongcu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaychidinh = new DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn();
            this.mavp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaylaymau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaykq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.done = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loaiba = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.madoituong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mabs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.makp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mavaovien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maql = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bs = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.btnXoa = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.btnKetThuc = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnKhoiPhuc = new System.Windows.Forms.Button();
            this.btnIntatca = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.chon = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tencd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaycd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.trangthaicd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenkp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.makpcd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mavpcd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idcd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.donecd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaylaymaucd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaykqcd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnUpdate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã BN";
            // 
            // textBox1
            // 
            this.textBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox1.Location = new System.Drawing.Point(112, 16);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(132, 22);
            this.textBox1.TabIndex = 1;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(300, 16);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Ngày";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(351, 16);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(265, 22);
            this.dateTimePicker1.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(675, 16);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 28);
            this.button1.TabIndex = 4;
            this.button1.Text = "Danh sách";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(112, 55);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(229, 22);
            this.textBox2.TabIndex = 5;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tenvp,
            this.trangthai,
            this.ngay,
            this.khoaphong,
            this.doituong,
            this.khoaphongcu,
            this.ngaychidinh,
            this.mavp,
            this.id,
            this.ngaylaymau,
            this.ngaykq,
            this.done,
            this.loaiba,
            this.madoituong,
            this.mabs,
            this.makp,
            this.mavaovien,
            this.maql,
            this.bs});
            this.dataGridView1.Location = new System.Drawing.Point(7, 7);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1013, 320);
            this.dataGridView1.TabIndex = 6;
            this.dataGridView1.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dataGridView1_CellBeginEdit);
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            this.dataGridView1.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dataGridView1_EditingControlShowing);
            this.dataGridView1.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_RowHeaderMouseClick);
            // 
            // tenvp
            // 
            this.tenvp.DataPropertyName = "tenvp";
            this.tenvp.HeaderText = "Chỉ định";
            this.tenvp.Name = "tenvp";
            this.tenvp.ReadOnly = true;
            this.tenvp.Width = 200;
            // 
            // trangthai
            // 
            this.trangthai.DataPropertyName = "trangthai";
            this.trangthai.HeaderText = "Trạng thái";
            this.trangthai.Name = "trangthai";
            this.trangthai.ReadOnly = true;
            // 
            // ngay
            // 
            this.ngay.BackColor = System.Drawing.SystemColors.Window;
            // 
            // 
            // 
            this.ngay.BackgroundStyle.Class = "DataGridViewBorder";
            this.ngay.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngay.Culture = new System.Globalization.CultureInfo("en-US");
            this.ngay.DataPropertyName = "ngay";
            this.ngay.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ngay.HeaderText = "Ngày chỉ đinh";
            this.ngay.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ngay.Mask = "##/##/#### ##:##";
            this.ngay.Name = "ngay";
            this.ngay.PasswordChar = '\0';
            this.ngay.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ngay.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ngay.Text = "  /  /       :";
            // 
            // khoaphong
            // 
            this.khoaphong.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.khoaphong.DisplayStyleForCurrentCellOnly = true;
            this.khoaphong.HeaderText = "Khoa phòng";
            this.khoaphong.Name = "khoaphong";
            // 
            // doituong
            // 
            this.doituong.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.doituong.DisplayStyleForCurrentCellOnly = true;
            this.doituong.HeaderText = "Đối tượng";
            this.doituong.Name = "doituong";
            // 
            // khoaphongcu
            // 
            this.khoaphongcu.DataPropertyName = "tenkp";
            this.khoaphongcu.HeaderText = "Khoa phòng cũ";
            this.khoaphongcu.Name = "khoaphongcu";
            this.khoaphongcu.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.khoaphongcu.Visible = false;
            this.khoaphongcu.Width = 120;
            // 
            // ngaychidinh
            // 
            // 
            // 
            // 
            this.ngaychidinh.BackgroundStyle.Class = "DataGridViewDateTimeBorder";
            this.ngaychidinh.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaychidinh.DataPropertyName = "ngay";
            this.ngaychidinh.HeaderText = "Ngày chỉ định cũ";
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
            this.ngaychidinh.MonthCalendar.DisplayMonth = new System.DateTime(2024, 9, 1, 0, 0, 0, 0);
            // 
            // 
            // 
            this.ngaychidinh.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ngaychidinh.Name = "ngaychidinh";
            this.ngaychidinh.Visible = false;
            // 
            // mavp
            // 
            this.mavp.DataPropertyName = "mavp";
            this.mavp.HeaderText = "Mã VP";
            this.mavp.Name = "mavp";
            this.mavp.Visible = false;
            // 
            // id
            // 
            this.id.DataPropertyName = "id";
            this.id.HeaderText = "ID";
            this.id.Name = "id";
            this.id.Visible = false;
            // 
            // ngaylaymau
            // 
            this.ngaylaymau.DataPropertyName = "ngaylaymau";
            this.ngaylaymau.HeaderText = "Ngày lấy mẫu";
            this.ngaylaymau.Name = "ngaylaymau";
            this.ngaylaymau.Visible = false;
            // 
            // ngaykq
            // 
            this.ngaykq.DataPropertyName = "ngaykq";
            this.ngaykq.HeaderText = "Ngày KQ";
            this.ngaykq.Name = "ngaykq";
            this.ngaykq.Visible = false;
            // 
            // done
            // 
            this.done.DataPropertyName = "done";
            this.done.HeaderText = "Done";
            this.done.Name = "done";
            this.done.Visible = false;
            // 
            // loaiba
            // 
            this.loaiba.DataPropertyName = "loaiba";
            this.loaiba.HeaderText = "Loai ba";
            this.loaiba.Name = "loaiba";
            this.loaiba.Visible = false;
            // 
            // madoituong
            // 
            this.madoituong.DataPropertyName = "madoituong";
            this.madoituong.HeaderText = "Mã đối tượng";
            this.madoituong.Name = "madoituong";
            this.madoituong.Visible = false;
            // 
            // mabs
            // 
            this.mabs.DataPropertyName = "mabs";
            this.mabs.HeaderText = "mabs";
            this.mabs.Name = "mabs";
            this.mabs.Visible = false;
            // 
            // makp
            // 
            this.makp.DataPropertyName = "makp";
            this.makp.HeaderText = "Ma KP";
            this.makp.Name = "makp";
            this.makp.Visible = false;
            // 
            // mavaovien
            // 
            this.mavaovien.DataPropertyName = "mavaovien";
            this.mavaovien.HeaderText = "ma  vao vien";
            this.mavaovien.Name = "mavaovien";
            this.mavaovien.Visible = false;
            // 
            // maql
            // 
            this.maql.DataPropertyName = "maql";
            this.maql.HeaderText = "Mã QL";
            this.maql.Name = "maql";
            this.maql.Visible = false;
            // 
            // bs
            // 
            this.bs.HeaderText = "Bác sỹ chỉ định";
            this.bs.Name = "bs";
            this.bs.Width = 150;
            // 
            // btnXoa
            // 
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.Enabled = false;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.ForeColor = System.Drawing.Color.Red;
            this.btnXoa.Location = new System.Drawing.Point(7, 335);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(114, 41);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(47, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 17);
            this.label3.TabIndex = 8;
            this.label3.Text = "Họ tên";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(363, 60);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 17);
            this.label6.TabIndex = 14;
            this.label6.Text = "Địa chỉ";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(425, 57);
            this.textBox5.Margin = new System.Windows.Forms.Padding(4);
            this.textBox5.Name = "textBox5";
            this.textBox5.ReadOnly = true;
            this.textBox5.Size = new System.Drawing.Size(631, 22);
            this.textBox5.TabIndex = 15;
            // 
            // btnKetThuc
            // 
            this.btnKetThuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKetThuc.ForeColor = System.Drawing.Color.Red;
            this.btnKetThuc.Location = new System.Drawing.Point(21, 555);
            this.btnKetThuc.Name = "btnKetThuc";
            this.btnKetThuc.Size = new System.Drawing.Size(125, 44);
            this.btnKetThuc.TabIndex = 16;
            this.btnKetThuc.Text = "Kết thúc";
            this.btnKetThuc.UseVisualStyleBackColor = true;
            this.btnKetThuc.Click += new System.EventHandler(this.btnKetThuc_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(21, 116);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1035, 431);
            this.tabControl1.TabIndex = 17;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.tabPage1.Controls.Add(this.btnUpdate);
            this.tabPage1.Controls.Add(this.dataGridView1);
            this.tabPage1.Controls.Add(this.btnXoa);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1027, 402);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Sửa chỉ định";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.tabPage2.Controls.Add(this.btnKhoiPhuc);
            this.tabPage2.Controls.Add(this.btnIntatca);
            this.tabPage2.Controls.Add(this.btnIn);
            this.tabPage2.Controls.Add(this.dataGridView2);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1027, 402);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "In lại chỉ định";
            // 
            // btnKhoiPhuc
            // 
            this.btnKhoiPhuc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKhoiPhuc.Enabled = false;
            this.btnKhoiPhuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKhoiPhuc.ForeColor = System.Drawing.Color.Blue;
            this.btnKhoiPhuc.Location = new System.Drawing.Point(311, 341);
            this.btnKhoiPhuc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKhoiPhuc.Name = "btnKhoiPhuc";
            this.btnKhoiPhuc.Size = new System.Drawing.Size(140, 43);
            this.btnKhoiPhuc.TabIndex = 16;
            this.btnKhoiPhuc.Text = "Khôi phục";
            this.btnKhoiPhuc.UseVisualStyleBackColor = true;
            this.btnKhoiPhuc.Click += new System.EventHandler(this.btnKhoiPhuc_Click);
            // 
            // btnIntatca
            // 
            this.btnIntatca.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIntatca.Enabled = false;
            this.btnIntatca.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIntatca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnIntatca.Location = new System.Drawing.Point(158, 341);
            this.btnIntatca.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnIntatca.Name = "btnIntatca";
            this.btnIntatca.Size = new System.Drawing.Size(123, 43);
            this.btnIntatca.TabIndex = 15;
            this.btnIntatca.Text = "In lại tất cả";
            this.btnIntatca.UseVisualStyleBackColor = true;
            this.btnIntatca.Click += new System.EventHandler(this.btnIntatca_Click);
            // 
            // btnIn
            // 
            this.btnIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIn.Enabled = false;
            this.btnIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnIn.Location = new System.Drawing.Point(6, 341);
            this.btnIn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(125, 43);
            this.btnIn.TabIndex = 14;
            this.btnIn.Text = "In lại";
            this.btnIn.UseVisualStyleBackColor = true;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chon,
            this.tencd,
            this.ngaycd,
            this.trangthaicd,
            this.tenkp,
            this.makpcd,
            this.mavpcd,
            this.idcd,
            this.donecd,
            this.ngaylaymaucd,
            this.ngaykqcd});
            this.dataGridView2.Location = new System.Drawing.Point(6, 14);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(1015, 320);
            this.dataGridView2.TabIndex = 13;
            // 
            // chon
            // 
            this.chon.DataPropertyName = "chon";
            this.chon.FalseValue = false;
            this.chon.HeaderText = "Chọn";
            this.chon.IndeterminateValue = false;
            this.chon.Name = "chon";
            this.chon.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.chon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.chon.TrueValue = true;
            this.chon.Width = 50;
            // 
            // tencd
            // 
            this.tencd.DataPropertyName = "ten";
            this.tencd.HeaderText = "Chỉ định";
            this.tencd.Name = "tencd";
            this.tencd.Width = 179;
            // 
            // ngaycd
            // 
            this.ngaycd.DataPropertyName = "ngay";
            this.ngaycd.HeaderText = "ngay";
            this.ngaycd.Name = "ngaycd";
            this.ngaycd.Width = 120;
            // 
            // trangthaicd
            // 
            this.trangthaicd.DataPropertyName = "trangthai";
            this.trangthaicd.HeaderText = "Trạng thái";
            this.trangthaicd.Name = "trangthaicd";
            this.trangthaicd.ReadOnly = true;
            // 
            // tenkp
            // 
            this.tenkp.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.tenkp.DataPropertyName = "tenkp";
            this.tenkp.HeaderText = "Phòng khám";
            this.tenkp.Name = "tenkp";
            // 
            // makpcd
            // 
            this.makpcd.DataPropertyName = "makp";
            this.makpcd.HeaderText = "Mã KP";
            this.makpcd.Name = "makpcd";
            this.makpcd.Visible = false;
            // 
            // mavpcd
            // 
            this.mavpcd.DataPropertyName = "mavp";
            this.mavpcd.HeaderText = "Mã VP";
            this.mavpcd.Name = "mavpcd";
            this.mavpcd.Visible = false;
            // 
            // idcd
            // 
            this.idcd.DataPropertyName = "id";
            this.idcd.HeaderText = "ID";
            this.idcd.Name = "idcd";
            this.idcd.Visible = false;
            // 
            // donecd
            // 
            this.donecd.DataPropertyName = "done";
            this.donecd.HeaderText = "Done";
            this.donecd.Name = "donecd";
            this.donecd.Visible = false;
            // 
            // ngaylaymaucd
            // 
            this.ngaylaymaucd.DataPropertyName = "ngaylaymau";
            this.ngaylaymaucd.HeaderText = "Ngày lấy mẫu";
            this.ngaylaymaucd.Name = "ngaylaymaucd";
            this.ngaylaymaucd.Visible = false;
            // 
            // ngaykqcd
            // 
            this.ngaykqcd.DataPropertyName = "ngaykq";
            this.ngaykqcd.HeaderText = "Ngày kết quả";
            this.ngaykqcd.Name = "ngaykqcd";
            this.ngaykqcd.Visible = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Enabled = false;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnUpdate.Location = new System.Drawing.Point(128, 335);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(133, 42);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // frmXoaChiDinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1083, 600);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnKetThuc);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmXoaChiDinh";
            this.Text = "Chỉnh sửa chỉ định";
            this.Load += new System.EventHandler(this.frmXoaChiDinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Button btnKetThuc;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnKhoiPhuc;
        private System.Windows.Forms.Button btnIntatca;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chon;
        private System.Windows.Forms.DataGridViewTextBoxColumn tencd;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaycd;
        private System.Windows.Forms.DataGridViewTextBoxColumn trangthaicd;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenkp;
        private System.Windows.Forms.DataGridViewTextBoxColumn makpcd;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavpcd;
        private System.Windows.Forms.DataGridViewTextBoxColumn idcd;
        private System.Windows.Forms.DataGridViewTextBoxColumn donecd;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaylaymaucd;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaykqcd;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenvp;
        private System.Windows.Forms.DataGridViewTextBoxColumn trangthai;
        private DevComponents.DotNetBar.Controls.DataGridViewMaskedTextBoxAdvColumn ngay;
        private System.Windows.Forms.DataGridViewComboBoxColumn khoaphong;
        private System.Windows.Forms.DataGridViewComboBoxColumn doituong;
        private System.Windows.Forms.DataGridViewTextBoxColumn khoaphongcu;
        private DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn ngaychidinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavp;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaylaymau;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaykq;
        private System.Windows.Forms.DataGridViewTextBoxColumn done;
        private System.Windows.Forms.DataGridViewTextBoxColumn loaiba;
        private System.Windows.Forms.DataGridViewTextBoxColumn madoituong;
        private System.Windows.Forms.DataGridViewTextBoxColumn mabs;
        private System.Windows.Forms.DataGridViewTextBoxColumn makp;
        private System.Windows.Forms.DataGridViewTextBoxColumn mavaovien;
        private System.Windows.Forms.DataGridViewTextBoxColumn maql;
        private System.Windows.Forms.DataGridViewComboBoxColumn bs;
        private System.Windows.Forms.Button btnUpdate;
    }
}