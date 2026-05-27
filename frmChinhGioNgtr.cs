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
using System.Runtime.Remoting.Messaging;
using System.Globalization;

namespace MiniTool
{
    public partial class frmChinhGioNgtr : Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataTable thongtin = new DataTable();
        private string user = "", s_mabn = "", xxx="", s_ngaytiepdon="", s_ngaykham = "", s_ngayketthuc = "", s_ngaytiepdon_cu = "", s_ngaykham_cu = "", s_ngayketthuc_cu = "", s_maql_tiepdon="",s_mavaovien_tiepdon="", s_maql_kham = "", s_mavaovien_kham = "",s_ngay="", s_makp_kham="";

        private void btnTim_Click(object sender, EventArgs e)
        {
            s_mabn = txtMabn.Text.Trim();
            f_getBN(s_mabn);
        }

        private MaskedTextBox mask;
        
        public frmChinhGioNgtr()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmChinhGioNgtr_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtMabn;
            txtMabn.Focus();
            mask = new MaskedTextBox();
            mask.Visible = false;
            dataGridView1.Controls.Add(mask);
            dataGridView1.CellBeginEdit += new DataGridViewCellCancelEventHandler(dataGridView1_CellBeginEdit);
            //dataGridView1.CellEndEdit += new DataGridViewCellEventHandler(dataGridView1_CellEndEdit);
        }

        private void f_getData(String mabn, String ngay)
        {
            s_ngaytiepdon = "";
            s_ngaykham = "";
            s_ngayketthuc = "";
            s_ngaytiepdon_cu = "";
            s_ngaykham_cu = "";
            s_ngayketthuc_cu = "";
            s_makp_kham = "";
            DataTable dt = new DataTable();
            xxx = ngay.Substring(3, 2) + ngay.Substring(8, 2);
            String sql = "select to_char(b.ngay,'dd/mm/yyyy hh24:mi') as ngaytiepdon,to_char(a.ngay,'dd/mm/yyyy hh24:mi')  as ngaykham, to_char(a.ngayrv,'dd/mm/yyyy hh24:mi')  as ngayketthuc,b.maql as maql_td, b.mavaovien as mavaovien_td,a.maql as maql_pk,a.mavaovien as mavaovien_pk,a.makp,c.tenkp from " + user + xxx + ".benhanpk a inner join " + user + xxx + ".tiepdon b on a.mavaovien = b.mavaovien inner join "+ user +".btdkp_bv c on a.makp = c.makp where a.mabn=" + mabn;
            dt = m.get_data(sql).Tables[0];
            thongtin = dt;
            dataGridView1.DataSource = dt;
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
            
        {
            bool res = false, pk = false;
            if (!String.IsNullOrEmpty(s_ngaytiepdon_cu) && !String.IsNullOrEmpty(s_ngaytiepdon) & s_ngaytiepdon != s_ngaytiepdon_cu)
            {
              res = m.execute_data("update "+ user + xxx +".tiepdon set ngay = to_date('"+ f_changeDate(s_ngaytiepdon) +"','mm/dd/yyyy hh24:mi') where mavaovien="+ s_mavaovien_tiepdon +" and maql="+ s_maql_tiepdon);
            }
            if (!String.IsNullOrEmpty(s_ngaykham_cu) && !String.IsNullOrEmpty(s_ngaykham) & s_ngaykham != s_ngaykham_cu)
            {
                res = m.execute_data("update " + user + xxx + ".benhanpk set ngay = to_date('" + f_changeDate(s_ngaykham) + "','mm/dd/yyyy hh24:mi') where mavaovien=" + s_mavaovien_kham + " and maql=" + s_maql_kham);
                if (res)
                {
                    pk = true;
                }
            }
            if (!String.IsNullOrEmpty(s_ngayketthuc_cu) && !String.IsNullOrEmpty(s_ngayketthuc) & s_ngayketthuc != s_ngayketthuc_cu)
            {
                res = m.execute_data("update " + user + xxx + ".benhanpk set ngayrv = to_date('" + f_changeDate(s_ngayketthuc) + "','mm/dd/yyyy hh24:mi') where mavaovien=" + s_mavaovien_kham + " and maql=" + s_maql_kham);
                if (res)
                {
                    string mavp = f_congkham(s_makp_kham);
                    
                    if (!string.IsNullOrEmpty(mavp))
                    {
                        
                        m.execute_data("update " + user + xxx + ".v_chidinh set ngaykq = to_date('" + f_changeDate(s_ngayketthuc) + "','mm/dd/yyyy hh24:mi') where makp='" + s_makp_kham + "' and mavaovien=" + s_mavaovien_kham + " and mavp="+ mavp);
                    }
                    
                    pk = true;
                }
            }

            if (res)
            {
                if (pk)
                {
                    f_xoathongtindaycongBH(s_maql_kham,s_mavaovien_kham);
                }
                MessageBox.Show("Chỉnh sửa thành công");
            }else
            {
                MessageBox.Show("Chỉnh sửa không thành công");
                f_getData(s_mabn, s_ngay);
            }
            
        }

        private void f_kiemtrangaykq(string mabn,string maql, string mavaovien,string makp, String ngay)
        {
            string sql = "select to_char(a.ngaykq,'dd/mm/yyyy hh24:mi') as ngaykq,b.ten from " + user + xxx + ".v_chidinh a inner join "+ user +".v_giavp b on a.mavp = b.id where a.mabn=" + mabn + " and a.mavaovien=" + mavaovien + " and maql=" + maql + " and a.makp ='" + makp + "' and a.ngaykq is not null";
            DataSet dscls = new DataSet();
            dscls = m.get_data(sql);
            string msg = "";
            if(dscls != null)
            {
                foreach (DataRow r in dscls.Tables[0].Rows)
                {
                    string ngaykq = r["ngaykq"].ToString();
                    int result = DateTime.Compare(DateTime.ParseExact(ngay, "dd/MM/yyyy HH:ss", CultureInfo.InvariantCulture), DateTime.ParseExact(ngaykq, "dd/MM/yyyy HH:ss", CultureInfo.InvariantCulture));
                    if (result < 0)
                    {
                        if (string.IsNullOrEmpty(msg))
                        {
                            msg = r["ten"].ToString() + "(" + ngaykq + ")";
                        }
                        else
                        {
                            msg = msg + ";" + r["ten"].ToString() + "(" + ngaykq + ")";
                        }
                    }
                    
                }
            }

            if (!string.IsNullOrEmpty(msg))
            {
                MessageBox.Show("Giờ kết thúc nhỏ hơn giờ kết quả: " +msg);
                btnCapnhat.Enabled = false;
            }
        }

        private string f_congkham(string makp)
        {
            string mavp = "";
            string sql = "select mavp from " + user + ".btdkp_bv where makp='" + makp + "'";
            DataSet ds= new DataSet();
            ds = m.get_data(sql);
            if (ds != null)
            {
                mavp = ds.Tables[0].Rows[0][0].ToString();
            }
            return mavp;
        }
        private void txtMabn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) 
            {
                s_mabn = txtMabn.Text.Trim();
                f_getBN(s_mabn);
                
            }
        }

        private void f_getBN(String mabn)
        {
            cbNgay.Items.Clear();
            if (f_checkBN(mabn))
            {
                DataTable dt_bn = new DataTable();
                String slq = "select a.hoten, to_char(a.ngaysinh,'dd/mm/yyyy') as ngaysinh, a.namsinh, case a.phai when 0 then 'Nam' else 'Nữ' end as phai, a.thon, x.tenpxa as xa, q.tenquan as huyen,t.tentt as tinh from " + user + ".btdbn a inner join " + user + ".btdpxa x on a.maphuongxa = x.maphuongxa inner join " + user + ".btdquan q on a.maqu = q.maqu inner join " + user + ".btdtt t on a.matt = t.matt where a.mabn='" + mabn + "'";
                //MessageBox.Show(slq);
                String diachi = "";
                dt_bn = m.get_data(slq).Tables[0];
                if (dt_bn != null && dt_bn.Rows.Count > 0)
                {
                    if(dt_bn.Rows[0]["thon"].ToString().Trim().Length > 0)
                    {
                        diachi = diachi + dt_bn.Rows[0]["thon"].ToString().Trim() + ", ";
                    }
                    if (dt_bn.Rows[0]["xa"].ToString().Trim().Length > 0)
                    {
                        diachi = diachi + dt_bn.Rows[0]["xa"].ToString().Trim() + ", ";
                    }
                    if (dt_bn.Rows[0]["huyen"].ToString().Trim().Length > 0)
                    {
                        diachi = diachi + dt_bn.Rows[0]["huyen"].ToString().Trim() + ", ";
                    }
                    if (dt_bn.Rows[0]["tinh"].ToString().Trim().Length > 0)
                    {
                        diachi = diachi + dt_bn.Rows[0]["tinh"].ToString().Trim();
                    }
                    txtHoten.Text = dt_bn.Rows[0]["hoten"].ToString();
                    txtPhai.Text = dt_bn.Rows[0]["phai"].ToString();
                    txtDiachi.Text = diachi;
                    txtNamsinh.Text = dt_bn.Rows[0]["ngaysinh"].ToString().Trim().Length > 0 ? dt_bn.Rows[0]["ngaysinh"].ToString().Trim() : dt_bn.Rows[0]["namsinh"].ToString().Trim();
                    f_getNgayDT(mabn);
                }
            }
        }

        private void f_getNgayDT(String mabn)
        {
            String[] nams = m.get_data("select nam from " + user + ".btdbn where mabn='" + mabn + "'").Tables[0].Rows[0][0].ToString().Split('+');
            Array.Reverse(nams);
            int i = 0;
            foreach (var nam in nams)
            {
                if (!String.IsNullOrEmpty(nam))
                {
                    string sql_ngt = "select to_char(ngay,'dd/mm/yyyy hh24:mi') as ngay from " + user + nam + ".tiepdon where mabn=" + mabn;
                    DataSet ds_bnngtr = m.get_data(sql_ngt);
                    if (ds_bnngtr != null)
                    {
                        if (ds_bnngtr.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow d in ds_bnngtr.Tables[0].Rows)
                            {
                                cbNgay.Items.Add(d["ngay"]);
                            }
                            i = i + 1;
                        }
                    }

                }
            }
            if (i == 0)
            {
                MessageBox.Show("Bệnh nhân không có đợt khám ngoại trú nào");
            }
            if (cbNgay.Items.Count > 0)
            {
                cbNgay.SelectedIndex = 0;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            String name = dataGridView1.Columns[dataGridView1.CurrentCell.ColumnIndex].Name;
            String val = dataGridView1.CurrentCell.Value.ToString();
            s_ngaytiepdon_cu = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["ngaytiepdon"].Value.ToString().Substring(0, 16);
            s_ngaykham_cu = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["ngayKham"].Value.ToString().Substring(0, 16);
            s_ngayketthuc_cu = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["ngayKetthuc"].Value.ToString().Substring(0, 16);
            
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            String name = dataGridView1.Columns[dataGridView1.CurrentCell.ColumnIndex].Name;
            String val = dataGridView1.CurrentCell.Value.ToString();
            s_maql_tiepdon = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["maql_tiepdon"].Value.ToString();
            s_mavaovien_tiepdon = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["mavaovien_tiepdon"].Value.ToString();
            s_maql_kham = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["maql_pk"].Value.ToString();
            s_makp_kham = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["makp"].Value.ToString();
            s_mavaovien_kham = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["mavaovien_pk"].Value.ToString();
            switch (name) {
                case "ngaytiepdon":
                    
                    s_ngaytiepdon = val.Substring(0, 16);
                    break;
                case "ngayKham":
                    
                    s_ngaykham = val.Substring(0, 16);
                    break;
                default:
                    s_ngayketthuc = val.Substring(0, 16);
                    break;
            }
            
            if (s_ngaytiepdon != s_ngaytiepdon_cu || s_ngaykham != s_ngaykham_cu || s_ngayketthuc != s_ngayketthuc_cu)
            {

                btnCapnhat.Enabled = true;
                f_kiemtrangaykq(s_mabn, s_maql_kham, s_mavaovien_kham, s_makp_kham, s_ngayketthuc);
            }
            else
            {
                btnCapnhat.Enabled = false;
            }
        }

        private void cbNgay_SelectedValueChanged(object sender, EventArgs e)
        {
            string ngay = cbNgay.Text;
            s_ngay = ngay;
            f_getData(s_mabn,ngay);
        }

       

        private bool f_checkBN(String mabn)
        {
            bool res = false;
            DataTable dt_bn = new DataTable();
            String sql = "select * from " + user + ".btdbn where mabn='" + mabn + "'";
            dt_bn = m.get_data(sql).Tables[0];
            if (dt_bn != null && dt_bn.Rows.Count > 0)
            {
                res = true;
            }
            return res;
        }

        private string f_changeDate(String ngaygio)
        {
            String res = "";
            res = ngaygio.Substring(3, 2) + "/" + ngaygio.Substring(0, 2) + "/" + ngaygio.Substring(6, 4) + " " + ngaygio.Substring(11, 5);
            return res;
        }

        private void f_xoathongtindaycongBH(String maql, String mavaovien)
        {
            DataTable dt_vm38 = new DataTable();
            DataTable dt_xml = new DataTable();
            dt_vm38 = m.get_data("select * from "+ user + xxx +".v_m38ll where mabn="+ s_mabn +" and maql="+ maql + " and mavaovien="+ mavaovien).Tables[0];
            dt_xml = m.get_data("select * from " + user + xxx + ".m_xml1 where mabn=" + s_mabn + " and maql=" + maql + " and mavaovien=" + mavaovien).Tables[0];

            if (dt_vm38 != null && dt_vm38.Rows.Count > 0)
            {
                String id_m38 = dt_vm38.Rows[0]["id"].ToString();
                m.execute_data("delete "+ user + xxx +".v_m38ct where id="+ id_m38);
                m.execute_data("delete " + user + xxx + ".v_m38ll where id=" + id_m38);
                m.execute_data("delete " + user +"xml"+ xxx + ".bhytxml where id=" + id_m38);
            }
            if (dt_xml != null && dt_xml.Rows.Count > 0)
            {
                String ma_lk = dt_xml.Rows[0]["ma_lk"].ToString();
                m.execute_data("delete " + user + xxx + ".m_xml5 where ma_lk='" + ma_lk +"'");
                m.execute_data("delete " + user + xxx + ".m_xml4 where ma_lk='" + ma_lk + "'");
                m.execute_data("delete " + user + xxx + ".m_xml3 where ma_lk='" + ma_lk + "'");
                m.execute_data("delete " + user + xxx + ".m_xml2 where ma_lk='" + ma_lk + "'");
                m.execute_data("delete " + user + xxx + ".m_xml1 where ma_lk='" + ma_lk + "'");
            }
        }

    }
}
