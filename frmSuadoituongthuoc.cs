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
    public partial class frmSuadoituongthuoc : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private string user = "",s_mavaovien="";
        public frmSuadoituongthuoc()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmSuadoituongthuoc_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtMabn;
            txtMabn.Focus();
        }

        private void label7_Click(object sender, EventArgs e)
        {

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
                f_thongtinbn(value);
            }
        }

        private void txtMabn_TextChanged(object sender, EventArgs e)
        {
            f_Kiemtraso(txtMabn,txtMabn.Text);
        }

        private void txtMabn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                f_KiemtraMaBN(txtMabn, txtMabn.Text);
                
            }
        }

        private void f_thongtinbn(String mabn)
        {
            DataTable ttbn = new DataTable();
            String sql = "select a.hoten, to_char(a.ngaysinh,'dd/mm/yyyy') as ngaysinh, a.namsinh, a.sonha,a.thon,x.tenpxa as xa, q.tenquan as huyen, t.tentt as tinh from " + user + ".btdbn a inner join " + user + ".btdpxa x on a.maphuongxa = x.maphuongxa inner join " + user + ".btdquan q on a.maqu = q.maqu inner join " + user + ".btdtt t on a.matt = t.matt where a.mabn = " + mabn;
            ttbn = m.get_data(sql).Tables[0];
            if (ttbn != null && ttbn.Rows.Count > 0)
            {
                String diachi = "",ngaysinh="";
                if (!String.IsNullOrEmpty(ttbn.Rows[0]["ngaysinh"].ToString()))
                {
                    ngaysinh = ttbn.Rows[0]["ngaysinh"].ToString();
                }
                else
                {
                    ngaysinh = ttbn.Rows[0]["namsinh"].ToString();
                }
                if (!String.IsNullOrEmpty(ttbn.Rows[0]["sonha"].ToString()))
                {
                    diachi = ttbn.Rows[0]["sonha"].ToString();
                }
                if (!String.IsNullOrEmpty(ttbn.Rows[0]["thon"].ToString()))
                {
                    if (String.IsNullOrEmpty(diachi))
                    {
                        diachi = ttbn.Rows[0]["thon"].ToString();
                    }
                    else
                    {
                        diachi += ","+ ttbn.Rows[0]["thon"].ToString();
                    }
                    
                }
                if (!String.IsNullOrEmpty(ttbn.Rows[0]["xa"].ToString()))
                {
                    if (String.IsNullOrEmpty(diachi))
                    {
                        diachi = ttbn.Rows[0]["xa"].ToString();
                    }
                    else
                    {
                        diachi += "," + ttbn.Rows[0]["xa"].ToString();
                    }

                }
                if (!String.IsNullOrEmpty(ttbn.Rows[0]["huyen"].ToString()))
                {
                    if (String.IsNullOrEmpty(diachi))
                    {
                        diachi = ttbn.Rows[0]["huyen"].ToString();
                    }
                    else
                    {
                        diachi += "," + ttbn.Rows[0]["huyen"].ToString();
                    }

                }
                if (!String.IsNullOrEmpty(ttbn.Rows[0]["tinh"].ToString()))
                {
                    if (String.IsNullOrEmpty(diachi))
                    {
                        diachi = ttbn.Rows[0]["tinh"].ToString();
                    }
                    else
                    {
                        diachi += "," + ttbn.Rows[0]["tinh"].ToString();
                    }

                }

                txtHoten.Text =  ttbn.Rows[0]["hoten"].ToString();
                txtNgaysinh.Text = ngaysinh;
                txtDiaChi.Text = diachi;
                f_Thongtinvaovien(mabn);
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin bệnh nhân. Kiểm tra lại mã bệnh nhân !");
            }
        }


        private void f_Thongtinvaovien(String mabn)
        {
            DataTable ttvv = new DataTable();
            String sql = "select to_char(a.ngayvv,'dd/mm/yyyy hh24:mi') as ngayvv,to_char(a.ngayvv,'mm/dd/yyyy hh24:mi') as tungay, a.makp,b.tenkp,a.maql,a.mavaovien from " + user + ".hiendien a inner join " + user + ".btdkp_bv b on a.makp = b.makp where mabn=" + mabn;
            
            ttvv = m.get_data(sql).Tables[0];
            if (ttvv != null && ttvv.Rows.Count > 0)
            {
                txtKhoa.Text = ttvv.Rows[0]["tenkp"].ToString();
                txtNgayvv.Text = ttvv.Rows[0]["ngayvv"].ToString();
                dtTungay.Text = ttvv.Rows[0]["tungay"].ToString();
                btnXem.Enabled = true;
                s_mavaovien = ttvv.Rows[0]["mavaovien"].ToString();
            }
            else
            {
                MessageBox.Show("Bệnh nhân đang không điều trị tại viện");
                btnXem.Enabled = false;
            }

        }

        private void f_danhsachthuoc(String mabn, String tungay, string denngay, string mavaovien)
        {
            DataSet dt = new DataSet();
            String sql = "";
            String tuthang = tungay.Substring(3, 2) + tungay.Substring(8, 2);
            String denthang = denngay.Substring(3, 2) + denngay.Substring(8, 2);
            tungay = tungay + " 00:00";
            denngay = denngay + " 23:59";
            if (tuthang== denthang)
            {
                sql = "select to_char(a.ngayylenh,'dd/mm/yyyy') as ngay,b.ten as tenbd,a.soluong, c.ten as tenkp,a.madoituong as madt , a.id, a.maql, a.mavaovien, a.mabd, a.sttt from " + user + tuthang + ".d_tienthuoc a inner join " + user + ".d_dmbd b on a.mabd = b.id inner join " + user + ".d_duockp c on a.makp = c.id  where a.mabn=" + mabn + " and mavaovien=" + mavaovien +" and a.ngayylenh >= to_date('"+ tungay + "','dd/mm/yyyy hh24:mi') and a.ngayylenh <= to_date('" + denngay + "','dd/mm/yyyy hh24:mi')";
            }else
            {
                sql = "select to_char(a.ngayylenh,'dd/mm/yyyy') as ngay,b.ten as tenbd,a.soluong, c.ten as tenkp,a.madoituong as madt, a.id, a.maql, a.mavaovien, a.mabd, a.sttt from " + user + tuthang + ".d_tienthuoc a inner join " + user + ".d_dmbd b on a.mabd = b.id inner join " + user + ".d_duockp c on a.makp = c.id where a.mabn=" + mabn + " and mavaovien=" + mavaovien + " and a.ngayylenh between to_date('" + tungay + "','dd/mm/yyyy hh24:mi') and to_date('" + denngay + "','dd/mm/yyyy hh24:mi') union all select to_char(a.ngayylenh,'dd/mm/yyyy') as ngay,b.ten as tenbd,a.soluong, c.ten as tenkp,a.madoituong as madt, a.id, a.maql, a.mavaovien, a.mabd, a.sttt from " + user + denthang + ".d_tienthuoc a inner join " + user + ".d_dmbd b on a.mabd = b.id inner join " + user + ".d_duockp c on a.makp = c.id where a.mabn=" + mabn + " and mavaovien=" + mavaovien + " and a.ngayylenh between to_date('" + tungay + "','dd/mm/yyyy hh24:mi') and to_date('" + denngay + "','dd/mm/yyyy hh24:mi')";
            }
            
            string sql_doituong = "select to_char(madoituong) as madoituong , doituong  from " + user + ".doituong";
            DataSet ds_doituong = m.get_data(sql_doituong);
            dt = m.get_data(sql);
            dataGridView1.DataSource = dt.Tables[0];
            
            cbdoituong.DataSource = ds_doituong.Tables[0];
            cbdoituong.DisplayMember = "doituong";
            cbdoituong.ValueMember = "madoituong";
            
            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                dataGridView1.Rows[r.Index].Cells["cbdoituong"].Value = r.Cells["madt"].Value.ToString();
            }


        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            f_danhsachthuoc(txtMabn.Text, dtTungay.Text, dtDenngay.Text,s_mavaovien);
        }



        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                string mavaovien = r.Cells["mavaovien"].Value.ToString();
                string id = r.Cells["id"].Value.ToString();
                string mabd = r.Cells["mabd"].Value.ToString();
                string sttt = r.Cells["sttt"].Value.ToString();
                string madt_cu = r.Cells["madt"].Value.ToString();
                string madt_moi = r.Cells["cbdoituong"].Value.ToString();
                string ngay = r.Cells["ngay"].Value.ToString();
                if (madt_moi != madt_cu)
                {
                    f_capnhat(id,mabd,sttt,mavaovien,ngay,madt_moi);
                }
            }
        }

        private void f_capnhat(String id, string mabd, string sttt, string mavaovien, string ngay, string madoituong)
        {
            string xxx = ngay.Substring(3, 2) + ngay.Substring(8, 2);
            DataTable dt = new DataTable();
            string sql = "select loai,idduyet from " + user + xxx + ".d_xuatsdll where id=" + id;
            dt = m.get_data(sql).Tables[0];
            bool done = false;
            if (dt != null && dt.Rows.Count >0)
            {

                string loai = dt.Rows[0]["loai"].ToString();
                string idduyet = dt.Rows[0]["idduyet"].ToString();
                
                done = m.execute_data("update "+ user + xxx + ".d_xuatsdct set madoituong=" + madoituong + " where id=" + id +" and mabd="+ mabd +" and sttt="+ sttt);
                done = m.execute_data("update " + user + xxx + ".d_thucxuat set madoituong=" + madoituong + " where id=" + id + " and mabd=" + mabd + " and sttt=" + sttt);
                done = m.execute_data("update " + user + xxx + ".d_tienthuoc set madoituong=" + madoituong + " where id=" + id + " and mabd=" + mabd + " and sttt=" + sttt);
                switch (loai)
                {
                    case "1":
                        done = m.execute_data("update " + user + xxx + ".d_dutruct set madoituong=" + madoituong + " where id=" + idduyet + " and mabd=" + mabd );
                        break;
                    case "2":
                        done = m.execute_data("update " + user + xxx + ".d_xtutrucct set madoituong=" + madoituong + " where id=" + idduyet + " and mabd=" + mabd );
                        break;
                    default:
                        break;
                }
            }

            if (done)
            {
                MessageBox.Show("Cập nhật thành công");
                btnCapnhat.Enabled = false;
            }
        }

        private void dataGridView1_EditingControlShowing_1(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            ComboBox combo = e.Control as ComboBox;
            combo.SelectedIndexChanged -= new EventHandler(ComboBox_SelectedIndexChanged);
            combo.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
        }

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                ComboBox cb = (ComboBox)sender;
                if (cb != null && cb.SelectedValue != null)
                {
                    
                    string name = dataGridView1.Columns[dataGridView1.CurrentCell.ColumnIndex].Name.ToString().ToLower();
                    string _dtcu = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["madt"].Value.ToString();

                    string  _dt = _dtcu;
                    if (name == "cbdoituong" && !string.IsNullOrEmpty(cb.SelectedValue.ToString()))
                    {

                        _dt = cb.SelectedValue.ToString();
                    }
                    if ( _dt != _dtcu)
                    {
                        btnCapnhat.Enabled = true;
                    }
                }
            }
            catch { }
        }
    }


}
