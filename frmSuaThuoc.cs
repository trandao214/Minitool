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
namespace MiniTool
{
    public partial class frmSuaThuoc : Office2007Form
    {
        private static LibHIS.AccessData m;
        private string user = "",s_mabn="", s_maql="", s_mavaovien="";
        public frmSuaThuoc()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmSuaThuoc_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtMabn;
            txtMabn.Focus();
            
        }

        private void btnKethuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            f_ThongTinThuoc(s_mavaovien, msTungay.Text.Trim(), msDenngay.Text.Trim());
        }

        private void f_ThongTinBN(string mabn)
        {
            string sql = "select a.hoten,a.thon,a.namsinh,case a.ngaysinh when null then '' else to_char(a.ngaysinh,'dd/mm/yyyy') end as ngaysinh, case a.phai when 0 then 'Nam' else 'Nữ' end as gioitinh, x.tenpxa as xa,q.tenquan as huyen, t.tentt as tinh, h.maql, h.mavaovien, to_char(h.ngayvv,'dd/mm/yyyy hh24:mi') as ngayvv, k.tenkp, to_char(h.ngay,'dd/mm/yyyy') as tungay from " + user + ".btdbn a inner join " + user + ".btdpxa x on a.maphuongxa = x.maphuongxa inner join " + user + ".btdquan q on a.maqu = q.maqu inner join " + user + ".btdtt t on a.matt = t.matt inner join "+ user + ".hiendien h on a.mabn = h.mabn inner join " + user + ".btdkp_bv k on h.makp = k.makp where a.mabn = '" + mabn + "'";
            String sql_hd = "select  h.maql, h.mavaovien, to_char(h.ngayvv, 'dd/mm/yyyy hh24:mi') as ngayvv, k.tenkp, to_char(h.ngay, 'dd/mm/yyyy') as tungay from " + user + ".hiendien h inner join " + user + ".btdkp_bv k on h.makp = k.makp where h.mabn = '" + mabn + "'";
            DataTable dtbn = new DataTable();
            DataTable dthd = new DataTable();
            dtbn = m.get_data(sql).Tables[0];
            if (dtbn != null && dtbn.Rows.Count > 0)
            {
                string diachi = "";
                txtHoten.Text = dtbn.Rows[0]["HOTEN"].ToString();
                if (!String.IsNullOrEmpty(dtbn.Rows[0]["NGAYSINH"].ToString()))
                {
                    txtNgaysinh.Text = dtbn.Rows[0]["NGAYSINH"].ToString();
                }
                else
                {
                    txtNgaysinh.Text = dtbn.Rows[0]["NAMSINH"].ToString();
                }
                if (!String.IsNullOrEmpty(dtbn.Rows[0]["THON"].ToString()))
                {
                    if (String.IsNullOrEmpty(diachi))
                    {
                        diachi += dtbn.Rows[0]["THON"].ToString().Trim();
                    }
                    else
                    {
                        diachi += ", "+ dtbn.Rows[0]["THON"].ToString().Trim();
                    }
                }
                if (!String.IsNullOrEmpty(dtbn.Rows[0]["XA"].ToString()))
                {
                    if (String.IsNullOrEmpty(diachi))
                    {
                        diachi += dtbn.Rows[0]["XA"].ToString().Trim();
                    }
                    else
                    {
                        diachi += ", " + dtbn.Rows[0]["XA"].ToString().Trim();
                    }
                }
                if (!String.IsNullOrEmpty(dtbn.Rows[0]["HUYEN"].ToString()))
                {
                    if (String.IsNullOrEmpty(diachi))
                    {
                        diachi += dtbn.Rows[0]["HUYEN"].ToString().Trim();
                    }
                    else
                    {
                        diachi += ", " + dtbn.Rows[0]["HUYEN"].ToString().Trim();
                    }
                }
                if (!String.IsNullOrEmpty(dtbn.Rows[0]["TINH"].ToString()))
                {
                    if (String.IsNullOrEmpty(diachi))
                    {
                        diachi += dtbn.Rows[0]["TINH"].ToString().Trim();
                    }
                    else
                    {
                        diachi += ", " + dtbn.Rows[0]["TINH"].ToString().Trim();
                    }
                }

                txtDiachi.Text = diachi;
                dthd = m.get_data(sql_hd).Tables[0];
                if (dthd != null && dthd.Rows.Count > 0 )
                {
                    txtNgayvv.Text = dtbn.Rows[0]["NGAYVV"].ToString().Trim();
                    txtKhoaphong.Text = dtbn.Rows[0]["TENKP"].ToString().Trim();
                    msTungay.Text = dtbn.Rows[0]["TUNGAY"].ToString().Trim();
                    msDenngay.Text = DateTime.Now.ToString("dd/MM/yyyy");
                    btnXem.Enabled = true;
                    s_maql = dtbn.Rows[0]["MAQL"].ToString().Trim();
                    s_mavaovien = dtbn.Rows[0]["MAVAOVIEN"].ToString().Trim();
                }
                else
                {
                    MessageBox.Show("Bệnh nhân '"+ dtbn.Rows[0]["HOTEN"].ToString() +"' đã kết thúc điều trị!");
                    btnXem.Enabled = false;
                }
                
            }
        }

        private void f_ThongTinThuoc(string mavaovien, string tungay, string denngay)
        {
            string sql = "";
            string tungay_thang = tungay.Substring(3, 2);
            string tungay_nam = tungay.Substring(8, 2);
            string denngay_thang = denngay.Substring(3, 2);
            string denngay_nam = denngay.Substring(8, 2);
            DataTable dtthuoc = new DataTable();
            if(tungay_nam == denngay_nam)
            {
                if(tungay_thang == denngay_thang)
                {
                    sql = "select a.id,a.mabd,b.ten,to_char(a.ngayylenh,'dd/mm/yyyy') as ngayylenh,a.soluong,a.madoituong,c.ten as khoaphong,to_char(a.ngay,'mmyy') as thangud from " + user + tungay_thang + tungay_nam + ".d_tienthuoc a inner join "+ user +".d_dmbd b on a.mabd = b.id inner join "+ user +".d_duockp c on a.makp= c.id where a.mabn = " + s_mabn + " and a.mavaovien =" + mavaovien;
                }else{
                    sql = "select a.id,a.mabd,b.ten,to_char(a.ngayylenh,'dd/mm/yyyy') as ngayylenh,a.soluong,a.madoituong,c.ten as khoaphong,to_char(a.ngay,'mmyy') as thangud from " + user + tungay_thang + tungay_nam + ".d_tienthuoc a inner join " + user + ".d_dmbd b on a.mabd = b.id inner join " + user + ".d_duockp c on a.makp= c.id where a.mabn = " + s_mabn + " and a.mavaovien =" + mavaovien + " union all select a.id,a.mabd,b.ten,to_char(a.ngayylenh,'dd/mm/yyyy') as ngayylenh,a.soluong,a.madoituong,c.ten as khoaphong,to_char(a.ngay,'mmyy') as thangud from " + user + denngay_thang + denngay_nam + ".d_tienthuoc a inner join " + user + ".d_dmbd b on a.mabd = b.id inner join " + user + ".d_duockp c on a.makp= c.id where a.mabn = " + s_mabn + " and a.mavaovien =" + mavaovien;
                }
            }else
            {
                sql = "select a.id,a.mabd,b.ten,to_char(a.ngayylenh,'dd/mm/yyyy') as ngayylenh,a.soluong,a.madoituong,c.ten as khoaphong,to_char(a.ngay,'mmyy') as thangud from " + user + tungay_thang + tungay_nam + ".d_tienthuoc a inner join " + user + ".d_dmbd b on a.mabd = b.id inner join " + user + ".d_duockp c on a.makp= c.id where a.mabn = " + s_mabn + " and a.mavaovien =" + mavaovien + " union all select a.id,a.mabd,b.ten,to_char(a.ngayylenh,'dd/mm/yyyy') as ngayylenh,a.soluong,a.madoituong,c.ten as khoaphong,to_char(a.ngay,'mmyy') as thangud from " + user + denngay_thang + denngay_nam + ".d_tienthuoc a inner join " + user + ".d_dmbd b on a.mabd = b.id inner join " + user + ".d_duockp c on a.makp= c.id where a.mabn = " + s_mabn + " and a.mavaovien =" + mavaovien;
            } 
            dtthuoc = m.get_data(sql).Tables[0];
            if (dtthuoc != null && dtthuoc.Rows.Count >0 )
            {
                dataGridView1.DataSource = dtthuoc;
                string sql_doituong = "select to_char(madoituong) as madoituong , doituong  from " + user + ".doituong";
                DataSet ds_doituong = m.get_data(sql_doituong);

                doituong.DataSource = ds_doituong.Tables[0];
                doituong.DisplayMember = "doituong";
                doituong.ValueMember = "madoituong";

                foreach (DataGridViewRow r in dataGridView1.Rows)
                {
                    dataGridView1.Rows[r.Index].Cells["doituong"].Value = r.Cells["madoituong"].Value.ToString();
                }
            }
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                if(dataGridView1.Rows[r.Index].Cells["doituong"].Value.ToString() != r.Cells["madoituong"].Value.ToString())
                {
                    string xxx = r.Cells["xxx"].Value.ToString();
                    string id = r.Cells["id"].Value.ToString();
                    string mabd = r.Cells["mabd"].Value.ToString();
                    string madt = dataGridView1.Rows[r.Index].Cells["doituong"].Value.ToString();
                    m.execute_data("update "+ user + xxx +".d_tienthuoc set madoituong="+ madt +" where mabn="+ s_mabn +" and id="+ id +" and mabd="+ mabd);
                }
            }
        }

        private void txtMabn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!String.IsNullOrEmpty(txtMabn.Text))
                {
                    s_mabn = txtMabn.Text.Trim();
                    f_ThongTinBN(s_mabn);
                }
            }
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
                    string _dtcu = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["madoituong"].Value.ToString();

                    string _dt = _dtcu;
                    if (name == "doituong" && !string.IsNullOrEmpty(cb.SelectedValue.ToString()))
                    {
                        _dt = cb.SelectedValue.ToString();
                    }
                    if ( _dt != _dtcu)
                    {
                        btnCapnhat.Enabled = true;
                    }else
                    {
                        int i = 0;
                        foreach (DataGridViewRow r in dataGridView1.Rows)
                        {
                           if( dataGridView1.Rows[r.Index].Cells["doituong"].Value.ToString() != r.Cells["madoituong"].Value.ToString())
                            {
                                i += 1;
                            }
                        }

                        if (i > 0) {
                            btnCapnhat.Enabled = true;
                        }
                        else
                        {
                            btnCapnhat.Enabled = false;
                        }
                    }
                }
            }
            catch { }
        }

        private void f_updateDxuatsd(string id, string mabd, string madoituong, string xxx)
        {
            if(!String.IsNullOrEmpty(id) && !String.IsNullOrEmpty(mabd))
            {
                m.execute_data("update "+ user + xxx +".d_xuatsdct set madoituong="+ madoituong +" where id="+ id +" and mabd="+ mabd);
                m.execute_data("update " + user + xxx + ".d_thucxuat set madoituong=" + madoituong + " where id=" + id + " and mabd=" + mabd);

            }
        }
    }
}
