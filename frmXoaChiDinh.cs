using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using OracleHelper;
using Oracle.ManagedDataAccess.Client;
using LibHIS;
using System.Globalization;


namespace MiniTool
{

    public partial class frmXoaChiDinh : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        private string user = "",xxx="",s_mabn="",s_mavaovien="",s_ngaychidinh="",s_ngaychidinhmoi="",s_idchidinh="",s_ids="",s_done="";
        private AutoCompleteStringCollection auto_kp = new AutoCompleteStringCollection();
        private MaskedTextBox mask;
        public frmXoaChiDinh()
        {
            InitializeComponent();
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            m = Program.dal;
            user = m.user;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            f_KiemtraMaBN(textBox1, textBox1.Text);
            LoadData();
            get_chidinh();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string day = dateTimePicker1.Value.ToString("dd");
            int index = dataGridView1.CurrentRow.Index;
            DataGridViewRow row = dataGridView1.Rows[index];            
            string id = row.Cells["id"].Value.ToString();
            string mavp = row.Cells["mavp"].Value.ToString();
            string loaiba = row.Cells["loaiba"].Value.ToString();
            string done = row.Cells["done"].Value.ToString();
            string mavaovien = row.Cells["mavaovien"].Value.ToString();
            string maql = row.Cells["maql"].Value.ToString();
            string ngay = dateTimePicker1.Value.ToString("dd/MM/yyyy");
            bool kethuc = check_kethuc(s_mabn, ngay, id, loaiba, mavaovien);
            if (kethuc)
            {
                MessageBox.Show("Bệnh nhân đã kết thúc");
                return;
            }
            else
            {
                if (done == "1")
                {
                    MessageBox.Show("Chỉ định đã có kết quả, không được phép xóa");
                    return;
                }
                else
                {
                    DialogResult result = MessageBox.Show("Xóa chỉ định  " + row.Cells["tenvp"].Value.ToString(), "", MessageBoxButtons.YesNo);
                    switch (result)
                    {

                        case DialogResult.Yes:
                            f_xoachidinh(mavaovien, maql, mavp, id, done);
                            break;
                        case DialogResult.No:
                            break;
                        default:
                            break;
                    }
                        
                }
            }

        }
        private void f_xoachidinh(String mavaovien, String maql , String mavp, String id, string done)
        {
            
            if (done == "2")
            {
                string id_xn = m.get_data("select id from " + user + xxx + ".xn_phieu_chitiet where maxn=" + mavp + " and idchidinh=" + id + " and maql=" + maql).Tables[0].Rows[0][0].ToString();

                DataTable dt_idten = new DataTable();
                dt_idten = m.get_data("select id from " + user + ".xn_bv_chitiet where id_bv_ten in (select id from " + user + ".xn_bv_ten where id_vienphi=" + mavp + ")").Tables[0];
                bool del_kq = false, del_chitiet = false;

                if (dt_idten != null && dt_idten.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt_idten.Rows)
                    {

                        del_kq = m.execute_data("delete " + user + xxx + ".xn_ketqua where id=" + id_xn + " and id_ten =" + dr[0].ToString());
                       
                    }
                }

                if (del_kq)
                {
                    del_chitiet = m.execute_data("delete " + user + xxx + ".xn_phieu_chitiet where id=" + id_xn + " and maxn =" + mavp);
                }

                if (del_chitiet)
                {
                    DataTable dt_sl = new DataTable();
                    dt_sl = m.get_data("select * from "+ user + xxx +".xn_phieu_chitiet where id="+ id_xn).Tables[0];
                    if(dt_sl == null || dt_sl.Rows.Count == 0)
                    {
                        m.execute_data("delete " + user + xxx + ".xn_phieu where id=" + id_xn);
                    }
                    m.execute_data("delete " + user + xxx + ".v_chidinh where id=" + id);
                }
            }else
            {
                m.execute_data("delete " + user + xxx + ".v_chidinh where id=" + id);
            }

            LoadData();
        }
        private void frmXoaChiDinh_Load(object sender, EventArgs e)
        {
            this.ActiveControl = textBox1;
            textBox1.Focus();
            mask = new MaskedTextBox();
            mask.Visible = false;
            dataGridView1.Controls.Add(mask);
            dataGridView1.CellBeginEdit += new DataGridViewCellCancelEventHandler(dataGridView1_CellBeginEdit);
            //auto_khoaphong();
        }

        private void LoadData()
        {
            xxx = dateTimePicker1.Value.ToString("MMyy");
            s_mabn = textBox1.Text.Trim();
            string day = dateTimePicker1.Value.ToString("dd");
            //btnUpdate.Enabled = false;
            btnXoa.Enabled = false;

            if (!String.IsNullOrEmpty(s_mabn))
            {
                string sql = "select b.ten as tenvp,to_char(a.ngay,'dd/mm/yyyy hh24:mi') as ngay, Case when a.done = 1 then 'Đã có kết quả'  when a.done = 2 then 'Đã lấy mẫu' else 'Chưa có kết quả' end as trangthai,c.tenkp as tenkp,a.makp as makp,a.mavp as mavp,a.id as id, a.done as done, a.ngaylaymau as ngaylaymau, a.ngaykq as ngaykq, a.loaiba as loaiba, a.mavaovien as mavaovien, a.madoituong as madoituong, a.maql as maql,a.mabs from " + user + xxx + ".v_chidinh a inner join " + user + ".v_giavp b on b.id = a.mavp inner join " + user + ".btdkp_bv c on c.makp = a.makp where a.mabn=" + s_mabn + " and to_char(ngay,'dd')='" + day + "' order by a.done";
                DataSet ttbn = m.get_data("select a.mabn as mabn, a.hoten as hoten, a.nam as nam,a.thon as thon,x.tenpxa as xa,q.tenquan as quan,t.tentt as tinh from " + user + ".btdbn a inner join " + user + ".btdpxa x on a.maphuongxa = x.maphuongxa inner join " + user + ".btdquan q on a.maqu = q.maqu  inner join " + user + ".btdtt t on a.matt = t.matt where a.mabn=" + s_mabn);
                if(ttbn != null && ttbn.Tables[0].Rows.Count > 0)
                {
                    textBox2.Text = ttbn.Tables[0].Rows[0]["hoten"].ToString();
                    string thon = ttbn.Tables[0].Rows[0]["thon"].ToString();
                    string pxa = ttbn.Tables[0].Rows[0]["xa"].ToString();
                    string quan = ttbn.Tables[0].Rows[0]["quan"].ToString();
                    string tinh = ttbn.Tables[0].Rows[0]["tinh"].ToString();
                    string diachi = "";
                    if (!String.IsNullOrEmpty(thon))
                    {
                        diachi = thon + ", " + pxa + ", " + quan + ", " + tinh;
                    }
                    else
                    {
                        diachi = pxa + ", " + quan + ", " + tinh;
                    }
                    textBox5.Text = diachi;
                    DataSet ds = new DataSet();
                    ds = m.get_data(sql);
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        String[] mavvs = new String[10];
                        int i = 0;
                        String s_mavv = "";
                        foreach(DataRow r in ds.Tables[0].Rows)
                        {
                            //MessageBox.Show(r["mavaovien"].ToString());
                            if (!mavvs.Contains(r["mavaovien"].ToString()))
                            {
                                if (!String.IsNullOrEmpty(s_mavv))
                                {
                                    s_mavv += "," + r["mavaovien"].ToString();
                                }
                                else
                                {
                                    s_mavv +=  r["mavaovien"].ToString();
                                }
                                mavvs[i] = r["mavaovien"].ToString();
                                i++;
                            }
                            
                        }
                        //MessageBox.Show(mavvs.Count().ToString());
                        s_mavaovien = ds.Tables[0].Rows[0]["mavaovien"].ToString();
                        string sql1 = "select makp,tenkp from " + user + ".btdkp_bv where makp in (select makp from " + user + xxx + ".benhanpk where mabn=" + s_mabn + " and mavaovien in (" + s_mavv + ") and mavaovien not in (select mavaovien from " + user + xxx + ".inchiphipk where mabn=" + s_mabn + " and to_char(ngay,'dd')='" + day + "' ) union all select makp from " + user + ".hiendien where mabn=" + s_mabn + " union all select makp from " + user + xxx + ".v_chidinh where mavaovien in (" + s_mavv +")) ";

                        string sql_doituong = "select to_char(madoituong) as madoituong , doituong  from " + user + ".doituong";
                        DataSet ds1 = m.get_data(sql1);
                        
                        DataSet ds_doituong = m.get_data(sql_doituong);

                        DataSet ds_bs = new DataSet();
                        string sql_bs = "select to_char(ma) as mabs , hoten  from " + user + ".dmbs where nhom in (1,3,2) and hide=0";
                        ds_bs = m.get_data(sql_bs);
                        dataGridView1.DataSource = ds.Tables[0];
                        khoaphong.DataSource = ds1.Tables[0];
                        khoaphong.DisplayMember = "tenkp";
                        khoaphong.ValueMember = "makp";

                        bs.DataSource = ds_bs.Tables[0];
                        bs.DisplayMember = "hoten";
                        bs.ValueMember = "mabs";

                        doituong.DataSource = ds_doituong.Tables[0];
                        doituong.DisplayMember = "doituong";
                        doituong.ValueMember = "madoituong";

                        foreach (DataGridViewRow r in dataGridView1.Rows)
                        {
                            //MessageBox.Show(r.Cells["makp"].Value.ToString());
                            dataGridView1.Rows[r.Index].Cells["khoaphong"].Value = r.Cells["makp"].Value.ToString();
                            dataGridView1.Rows[r.Index].Cells["doituong"].Value = r.Cells["madoituong"].Value.ToString();
                            dataGridView1.Rows[r.Index].Cells["bs"].Value = r.Cells["mabs"].Value.ToString();
                        }


                    }
                    else
                    {

                        MessageBox.Show("Không có chỉ định nào");
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy bệnh nhân");
                }
                

            }
            else
            {
                MessageBox.Show("Chưa nhập mã bệnh nhân");
            }
        }

        public bool check_kethuc(string mabn, string ngay, string id, string loaiba, string mavaovien)
        {
            bool kethuc = false;
            if (loaiba == "1")
            {

                string sql = "select * from " + user + ".benhandt  where mabn=" + mabn + " and mavaovien=" + mavaovien + " and ngayrv is not null";
                if (m.get_data(sql).Tables[0].Rows.Count > 0)
                {
                    kethuc = true;
                }
                else
                {
                    kethuc = false;
                }
            }
            else
            {
                
               
                 string sql1 = "select a.* from " + user + xxx + ".inchiphipk  a inner join " + user + xxx + ".benhanpk b on b.mavaovien = a.mavaovien where a.mabn=" + mabn;
                
                if (m.get_data(sql1).Tables[0].Rows.Count > 0)
                {
                    kethuc = true;
                }
                else
                {
                    kethuc = false;
                }
            }
            return kethuc;
        }

        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            ComboBox combo = e.Control as ComboBox;
            combo.SelectedIndexChanged -= new EventHandler(ComboBox_SelectedIndexChanged);
            combo.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);

        }
        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

                ComboBox cb = (ComboBox)sender;
                if (cb != null && cb.SelectedValue != null)
                {
                    string name = dataGridView1.Columns[dataGridView1.CurrentCell.ColumnIndex].Name.ToString().ToLower();
                    string _pkcu = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["makp"].Value.ToString();
                    string _dtcu = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["madoituong"].Value.ToString();
                    string _bscu = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["mabs"].Value.ToString();

                    string _pk = _pkcu, _dt = _dtcu,_bs=_bscu;
                    if (name == "khoaphong" && !string.IsNullOrEmpty(cb.SelectedValue.ToString()))
                    {
                        _pk = cb.SelectedValue.ToString();
                    }
                    if (name == "doituong" && !string.IsNullOrEmpty(cb.SelectedValue.ToString()))
                    {
                        
                        _dt = cb.SelectedValue.ToString();
                    }
                    if (name == "bs" && !string.IsNullOrEmpty(cb.SelectedValue.ToString()))
                    {

                        _bs = cb.SelectedValue.ToString();
                    }
                    if (_pk != _pkcu || _dt != _dtcu || _bs != _bscu)
                    {
                        btnUpdate.Enabled = true;
                    }
                }
            }
            catch { }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                f_KiemtraMaBN(textBox1, textBox1.Text);
                LoadData();
                get_chidinh();
            }
        }



        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            DataGridViewRow row = dataGridView1.Rows[index];
            String done = row.Cells["donecd"].Value.ToString();

            if(done !="Đã có kết quả")
            {
                btnXoa.Enabled = true;
            }
        }

        private void btnIntatca_Click(object sender, EventArgs e)
        {
            string xxx = dateTimePicker1.Value.ToString("MMyy");
            string day = dateTimePicker1.Value.ToString("dd");
            string ids = "", done = "";


            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (String.IsNullOrEmpty(ids))
                {
                    ids += row.Cells["idcd"].Value.ToString();
                }
                else
                {
                    ids += "," + row.Cells["idcd"].Value.ToString();
                }
            }
            if (!string.IsNullOrEmpty(ids))
            {
                string upd_cd = "update " + user + xxx + ".v_chidinh set done=0 where id in (" + ids + ")";
                bool cd = m.execute_data(upd_cd);
                if (cd)
                {
                    MessageBox.Show("Thành công");
                    s_ids = ids;
                    s_done = done;
                    get_chidinh();
                }
                else
                {
                    MessageBox.Show("Không thành công");
                }
            }
        }

        private void btnKhoiPhuc_Click(object sender, EventArgs e)
        {
            string xxx = dateTimePicker1.Value.ToString("MMyy");
            string day = dateTimePicker1.Value.ToString("dd");
            bool sucssec = false;
            if (!String.IsNullOrEmpty(s_mabn))
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {

                    string id = row.Cells["idcd"].Value.ToString();
                    string mavp = row.Cells["mavpcd"].Value.ToString();
                    string ngaykq = row.Cells["ngaykqcd"].Value.ToString();
                    string ngaylaymau = row.Cells["ngaylaymaucd"].Value.ToString();
                    int done = Convert.ToInt32(row.Cells["donecd"].Value);
                    int nhom = get_nhomvp(mavp);
                    if (done == 0)
                    {
                        if (nhom == 3)
                        {
                            if (!String.IsNullOrEmpty(ngaylaymau))
                            {
                                if (!String.IsNullOrEmpty(ngaykq))
                                {
                                    sucssec = m.execute_data("update " + user + xxx + ".v_chidinh set done = 1 where id=" + id);
                                }
                                else
                                {
                                    sucssec = m.execute_data("update " + user + xxx + ".v_chidinh set done = 2 where id=" + id);
                                }
                            }
                        }
                        else
                        {
                            if (!String.IsNullOrEmpty(ngaykq))
                            {
                                sucssec = m.execute_data("update " + user + xxx + ".v_chidinh set done = 1 where id=" + id);
                            }
                        }
                    }


                }

                if (sucssec)
                {
                    MessageBox.Show("Khôi phục thành công");
                    get_chidinh();
                }
                else
                {
                    MessageBox.Show("Khôi phục không thành công");
                    get_chidinh();
                }
            }
            else
            {
                MessageBox.Show("Nhập mã bệnh nhân");
            }
        }

        private int get_nhomvp(string mavp)
        {
            int id_nhom = 0;
            string sql = "select a.id_nhom from " + user + ".v_loaivp a inner join " + user + ".v_giavp b on b.id_loai = a.id where b.id = " + mavp;
            DataSet dsn = m.get_data(sql);
            id_nhom = Convert.ToInt32(dsn.Tables[0].Rows[0][0]);
            return id_nhom;
        }




        private void btnUpdate_Click(object sender, EventArgs e)
        {
            bool done = false;
            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                string id = r.Cells["id"].Value.ToString();
                string pk_cu = r.Cells["makp"].Value.ToString();
                string pk_moi = r.Cells["khoaphong"].Value.ToString();
                string bs_cu = r.Cells["mabs"].Value.ToString();
                string bs_moi = r.Cells["bs"].Value.ToString();
                string dt_cu = r.Cells["madoituong"].Value.ToString();
                string dt_moi = r.Cells["doituong"].Value.ToString();
                string sql_pkmoi = "select mavaovien,maql from " + user + xxx + ".benhanpk where mabn=" + s_mabn + " and makp='" + pk_moi + "' union all select mavaovien,maql from " + user + ".hiendien where mabn=" + s_mabn + " and makp='" + pk_moi + "'";
                DataSet ds_pkmoi = new DataSet();
                ds_pkmoi = m.get_data(sql_pkmoi);
                if (ds_pkmoi != null && ds_pkmoi.Tables[0].Rows.Count > 0)
                {
                    string maql = ds_pkmoi.Tables[0].Rows[0]["maql"].ToString();
                    string mavaovien = ds_pkmoi.Tables[0].Rows[0]["mavaovien"].ToString();
                    if (pk_moi != pk_cu)
                    {
                        
                        done = m.execute_data("update " + user + xxx + ".v_chidinh set makp='" + pk_moi + "',maql=" + maql + ",mavaovien=" + mavaovien + " where id=" + id);
                    }

                }
                if (dt_moi != dt_cu)
                {

                    done = m.execute_data("update " + user + xxx + ".v_chidinh set madoituong=" + dt_moi + " where id=" + id);
                }
                if (bs_moi != bs_cu)
                {

                    done = m.execute_data("update " + user + xxx + ".v_chidinh set mabs='" + bs_moi + "' where id=" + id);
                }

            }

            if (done)
            {
                MessageBox.Show("Cập nhật thành công");
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật không thành công");
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            s_mabn = textBox1.Text;

            string xxx = dateTimePicker1.Value.ToString("MMyy");
            string day = dateTimePicker1.Value.ToString("dd");
            string ids = "", done = "";


            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                bool selected = Convert.ToBoolean(row.Cells["chon"].Value);
                if (selected)
                {
                    if (String.IsNullOrEmpty(ids))
                    {
                        ids += row.Cells["idcd"].Value.ToString();
                    }
                    else
                    {
                        ids += "," + row.Cells["idcd"].Value.ToString();
                    }

                }

            }
            if (!string.IsNullOrEmpty(ids))
            {
                string upd_cd = "update " + user + xxx + ".v_chidinh set done=0 where id in (" + ids + ")";
                bool cd = m.execute_data(upd_cd);
                if (cd)
                {
                    MessageBox.Show("Thành công");
                    s_ids = ids;
                    s_done = done;
                    ids = "";
                    get_chidinh();
                }
                else
                {
                    MessageBox.Show("Không thành công");
                }
            }
        }

        private void get_chidinh()
        {
            string xxx = dateTimePicker1.Value.ToString("MMyy");
            string day = dateTimePicker1.Value.ToString("dd");


            if (!String.IsNullOrEmpty(s_mabn))
            {
                bool ena = false;
                string sql = "select b.ten as ten,a.ngay as ngay, Case when a.done = 1 then 'Đã có kết quả'  when a.done = 2 then 'Đã lấy mẫu' else 'Chưa có kết quả' end as trangthai,c.tenkp as tenkp,a.mavp as mavp,a.makp as makp,a.id as id, a.done as done, a.ngaylaymau as ngaylaymau, a.ngaykq as ngaykq from " + user + xxx + ".v_chidinh a inner join " + user + ".v_giavp b on b.id = a.mavp inner join " + user + ".btdkp_bv c on c.makp = a.makp where a.mabn=" + s_mabn + " and to_char(ngay,'dd')='" + day + "' and a.mavp in (select id from " + user + ".v_giavp where id_loai in (select id from " + user + ".v_loaivp where id_nhom in (3,5,12)))";
                string sql1 = "select b.ten as ten,a.ngay as ngay, Case when a.done = 1 then 'Đã có kết quả'  when a.done = 2 then 'Đã lấy mẫu' else '' end as trangthai,c.tenkp as tenkp,a.mavp as mavp,a.makp as makp,a.id as id, a.done as done from " + user + xxx + ".v_chidinh a inner join " + user + ".v_giavp b on b.id = a.mavp inner join " + user + ".btdkp_bv c on c.makp = a.makp where a.mabn=" + s_mabn + " and to_char(ngay,'dd')='" + day + "' and a.mavp in (select id from " + user + ".v_giavp where id_loai in (select id from " + user + ".v_loaivp where id_nhom in (3,5,12))) and done in (1,2)";
                string tenbn = m.get_data("select hoten from " + user + ".btdbn where mabn=" + s_mabn).Tables[0].Rows[0][0].ToString();
                textBox2.Text = tenbn;
                if (m.get_data(sql).Tables[0].Rows.Count > 0)
                {
                    DataSet ds = m.get_data(sql);
                    dataGridView2.DataSource = ds.Tables[0];
                    if (m.get_data(sql1).Tables[0].Rows.Count > 0)
                    {
                        btnIn.Enabled = true;
                        btnIntatca.Enabled = true;
                    }
                    else
                    {
                        btnIn.Enabled = false;
                        btnIntatca.Enabled = false;
                    }
                    foreach (DataGridViewRow dr in dataGridView2.Rows)
                    {
                        if (dr.Cells["donecd"].Value.ToString() == "0" && !String.IsNullOrEmpty(dr.Cells["donecd"].Value.ToString()))
                        {
                            ena = true;
                        }

                    }
                    btnKhoiPhuc.Enabled = ena;

                }
                else
                {

                    MessageBox.Show("Không có chỉ định nào");
                }

            }
            else
            {
                MessageBox.Show("Chưa nhập mã bệnh nhân");
            }
        }
        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            //String name = dataGridView1.Columns[dataGridView1.CurrentCell.ColumnIndex].Name;
            //String val = dataGridView1.CurrentCell.Value.ToString();
            //s_ngaychidinh = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["ngay"].Value.ToString().Substring(0, 16);
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            String name = dataGridView1.Columns[dataGridView1.CurrentCell.ColumnIndex].Name;
            String val = dataGridView1.CurrentCell.Value.ToString();
            s_idchidinh = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["id"].Value.ToString();
            
            
            switch (name)
            {
                case "ngay":

                    s_ngaychidinhmoi = val.Substring(0, 16);
                    break;
                default:
                    break;
            }

            if (s_ngaychidinhmoi != s_ngaychidinh)
            {

                //btnUpdate.Enabled = true;
            }
            else
            {
                //btnUpdate.Enabled = false;
            }
        }
        
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            f_Kiemtraso(textBox1, textBox1.Text);
        }

        private void f_Kiemtraso(TextBox txt, String value)
        {
            try
            {
                decimal dc = decimal.Parse(value);
            }
            catch
            {
                txt.Text = "";
            }
        }
        private void f_KiemtraMaBN(TextBox txt, String value)
        {
            if (!String.IsNullOrEmpty(value))
            {
                if (value.Trim().Length > 8)
                {
                    MessageBox.Show("Mã bệnh nhân không chính xác");
                    txt.Text = value.Substring(0, 8);
                }
                else if (value.Trim().Length < 8)
                {

                    int l = 8 - value.Trim().Length;
                    for (int i = 0; i < l; i++)
                    {
                        value = value + "0";
                    }

                    txt.Text = value;
                }
            }
        }
    }
}
