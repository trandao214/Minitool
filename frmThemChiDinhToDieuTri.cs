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
using LibUtility;

namespace MiniTool
{
    public partial class frmThemChiDinhToDieuTri : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private string user = "", s_maql = "", s_ngay = "", s_idtodieutri = "";

        private void frmThemChiDinhToDieuTri_Load_1(object sender, EventArgs e)
        {

        }

        public frmThemChiDinhToDieuTri()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmThemChiDinhToDieuTri_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtMabn;
            txtMabn.Focus();
        }
        private void label1_Click(object sender, EventArgs e)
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

        private void f_thongtinbn(String mabn)
        {
            DataTable ttbn = new DataTable();
            String sql = "select a.hoten, to_char(a.ngaysinh,'dd/mm/yyyy') as ngaysinh, a.namsinh, a.sonha,a.thon,x.tenpxa as xa, q.tenquan as huyen, t.tentt as tinh from " + user + ".btdbn a inner join " + user + ".btdpxa x on a.maphuongxa = x.maphuongxa inner join " + user + ".btdquan q on a.maqu = q.maqu inner join " + user + ".btdtt t on a.matt = t.matt where a.mabn = " + mabn;
            ttbn = m.get_data(sql).Tables[0];
            if (ttbn != null && ttbn.Rows.Count > 0)
            {
                String diachi = "", ngaysinh = "";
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
                        diachi += "," + ttbn.Rows[0]["thon"].ToString();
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

                txtHoten.Text = ttbn.Rows[0]["hoten"].ToString();
                txtNgaysinh.Text = ngaysinh;
                txtDiachi.Text = diachi;
                f_Thongtinvaovien(mabn);
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin bệnh nhân. Kiểm tra lại mã bệnh nhân !");
            }
        }

        private void txtMabn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                f_KiemtraMaBN(txtMabn, txtMabn.Text);

            }
        }

        private void txtMabn_TextChanged(object sender, EventArgs e)
        {
            f_Kiemtraso(txtMabn, txtMabn.Text);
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
                s_maql = ttvv.Rows[0]["maql"].ToString();
                load_treeView(mabn, ttvv.Rows[0]["ngayvv"].ToString(), s_maql);
            }
            else
            {
                MessageBox.Show("Bệnh nhân đang không điều trị tại viện");
            }

        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Action == TreeViewAction.ByMouse)
            {
                try
                {
                    s_ngay = e.Node.FullPath.Trim();
                    s_idtodieutri = e.Node.Tag.ToString();
                    f_chidinh_todieutri(s_idtodieutri, s_ngay);
                    f_chidinh_bangke(txtMabn.Text.Trim(), s_maql, s_idtodieutri, s_ngay);
                }
                catch { }
            }
        }

        private void f_chidinh_todieutri(String id, string ngay)
        {
            string xxx = ngay.Substring(3, 2) + ngay.Substring(8, 2);
            DataSet ds = new DataSet();
            String sql = "Select sott as stt,noidung as ten, soluong, dang as dvt, 0 - mabd as mavp from " + user + xxx + ".ba_dieutrict where id=" + id + " and stt < 0 order by sott ASC";
            ds = m.get_data(sql);
            dataGridView1.DataSource = ds.Tables[0];
        }

        private void f_chidinh_bangke(String mabn, String maql, String idtodieutri, String ngay)
        {
            string xxx = ngay.Substring(3, 2) + ngay.Substring(8, 2);
            DataSet ds = new DataSet();
            String sql = "Select b.ten as tencd , a.soluong as soluongcd, b.dvt as dvtcd, a.mavp as mavpcd,a.id as idcd,a.idtodieutri, to_char(a.ngay,'dd/mm/yyyy hh24:mi') as ngaycd from " + user + xxx + ".v_chidinh a inner join " + user + ".v_giavp b on a.mavp = b.id where a.mabn=" + mabn + " and a.maql=" + maql + " and a.idtodieutri=0 and to_char(a.ngay,'dd/mm/yyyy') = '"+ ngay.Substring(0, 10) + "'";

            ds = m.get_data(sql);

            dataGridView2.DataSource = ds.Tables[0];
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                btnInsert.Enabled = true;
            }
            else
            {
                btnInsert.Enabled = false;
            }
        }
        private void load_treeView(String mabn, string ngayvv, string maql)
        {
            DataSet ds = new DataSet();
            treeView1.Nodes.Clear();
            string now = DateTime.Now.ToString("MMyy");
            string thangvv = ngayvv.Substring(3, 2) + ngayvv.Substring(8, 2);
            string sql = "";

            if (now == thangvv)
            {
                sql = "select id,ngay,to_char(ngay, 'yyyymmdd hh24:mi') as yyyymmdd from " + user + thangvv + ".ba_dieutri where idthuchien in (select id from " + user + thangvv + ".ba_thuchien where mabn=" + mabn + " and maql=" + maql + ")";
            }
            else
            {
                sql = "select id,ngay,to_char(ngay, 'yyyymmdd hh24:mi') as yyyymmdd from " + user + thangvv + ".ba_dieutri where idthuchien in (select id from " + user + thangvv + ".ba_thuchien where mabn=" + mabn + " and maql=" + maql + ") union all select id,ngay,to_char(ngay, 'yyyymmdd hh24:mi') as yyyymmdd from " + user + now + ".ba_dieutri where idthuchien in (select id from " + user + now + ".ba_thuchien where mabn=" + mabn + " and maql=" + maql + ")";
            }
            ds = m.get_data(sql);

            TreeNode node;
            ds.Tables[0].DefaultView.Sort = "NGAY DESC";
            foreach (DataRow r in ds.Tables[0].Select("", "yyyymmdd"))
            {
                node = treeView1.Nodes.Add(Utility.DateToString("dd/MM/yyyy HH:mm", DateTime.Parse(r["ngay"].ToString())));
                node.Tag = r["id"].ToString();

            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            bool ins = false;
            foreach (DataGridViewRow r in dataGridView2.Rows)
            {
                String idcd = r.Cells["idcd"].Value.ToString();
                String mavp = r.Cells["mavpcd"].Value.ToString();
                String idtodieutri = r.Cells["idtodieutri"].Value.ToString();
                String ngay = r.Cells["ngaycd"].Value.ToString();
                string thang = ngay.Substring(3, 2) + ngay.Substring(8, 2);
                DataTable huy = f_checkTodieutri_huy(idtodieutri, mavp, idcd, ngay);

                if (huy != null && huy.Rows.Count > 0)
                {

                    ins = m.execute_data("insert into " + user + thang + ".ba_dieutrict (id,stt,loai,noidung,ghichu,thuchien,ngayud,mabd,ten,soluong,dang,sott,idct,loaiylenh,idduyet,tenhc) values ('" + huy.Rows[0]["id"].ToString() + "','" + huy.Rows[0]["stt"].ToString() + "','" + huy.Rows[0]["loai"].ToString() + "',N'" + huy.Rows[0]["noidung"].ToString() + "',N'" + huy.Rows[0]["ghichu"].ToString() + "','" + huy.Rows[0]["thuchien"].ToString() + "',to_date('" + huy.Rows[0]["ngayud"].ToString() + "','mm/dd/yyyy hh24:mi'),'" + huy.Rows[0]["mabd"].ToString() + "',N'" + huy.Rows[0]["ten"].ToString() + "','" + huy.Rows[0]["soluong"].ToString() + "',N'" + huy.Rows[0]["dang"].ToString() + "','" + huy.Rows[0]["sott"].ToString() + "','" + huy.Rows[0]["idct"].ToString() + "','" + huy.Rows[0]["loaiylenh"].ToString() + "','" + huy.Rows[0]["idduyet"].ToString() + "',N'" + huy.Rows[0]["tenhc"].ToString() + "')");
                }
                else
                {

                    ins = f_insert_from_chidinh(idcd, mavp, idtodieutri, thang);
                }
            }
            if (ins)
            {
                MessageBox.Show("Insert thành công!");
                f_chidinh_todieutri(s_idtodieutri, s_ngay);
                f_chidinh_bangke(txtMabn.Text.Trim(), s_maql, s_idtodieutri, s_ngay);
            }
        }

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView2_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private DataTable f_checkTodieutri_huy(String idtodieutri, string mavp, String idcd, string ngay)
        {
            DataTable result = new DataTable();
            String xxx = ngay.Substring(3, 2) + ngay.Substring(8, 2);
            String sql = "select id,stt,loai,noidung,ghichu,thuchien,to_char(ngayud,'mm/dd/yyyy hh24:mi') as ngayud,mabd,ten,soluong,dang,sott,idct,loaiylenh,idduyet,tenhc from " + user + xxx + ".ba_dieutrict_huy where id=" + idtodieutri + " and mabd= -" + mavp + " and idct=" + idcd;
            result = m.get_data(sql).Tables[0];
            return result;
        }

        private bool f_insert_from_chidinh(String id, String mavp, String idtodieutri, String thang)
        {
            bool ins = false;
            string stt = "", loai = "0", noidung = "", ghichu = "", thuchien = "", ten = "", soluong = "", dang = "", sott = "", loaiylenh = "0", idduyet = "0", tenhc = "", ngayud = "";
            DataTable dt = new DataTable();
            DataTable dtstt = new DataTable();
            DataTable dtcd = new DataTable();
            DataTable dtdt = new DataTable();
            String sql = "select ten,dvt from " + user + ".v_giavp where id=" + mavp;
            String sql_stt = "select MAX(sott) + 1 as  stt  from " + user + thang + ".ba_dieutrict where id=" + idtodieutri + " and stt < 0";
            String sql_dt = "select *  from " + user + thang + ".ba_dieutri where id=" + idtodieutri;
            String sql_chidinh = "select soluong,to_char(ngay,'mm/dd/yyyy hh24:mi') as ngay from " + user + thang + ".v_chidinh where id=" + id + " and mavp=" + mavp + " and idtodieutri=" + idtodieutri;
            MessageBox.Show(sql_stt);
            dt = m.get_data(sql).Tables[0];

            dtcd = m.get_data(sql_chidinh).Tables[0];
            dtdt = m.get_data(sql_dt).Tables[0];

            if (dt != null && dt.Rows.Count > 0)
            {
                noidung = dt.Rows[0]["ten"].ToString();
                ten = dt.Rows[0]["ten"].ToString();
                dang = dt.Rows[0]["dvt"].ToString();
            }
            if (dtdt != null && dtdt.Rows.Count > 0)
            {
                dtstt = m.get_data(sql_stt).Tables[0];
                if (dtstt != null && dtstt.Rows.Count > 0)
                {
                    //int maxstt = Int32.Parse(dt.Rows[0]["stt"].ToString()) + 1;
                    stt = "-" + dtstt.Rows[0]["stt"].ToString();
                    sott = dtstt.Rows[0]["stt"].ToString();
                }
                else
                {
                    stt = "-1"; ;
                    sott = "1";
                }
            }

            if (dtcd != null && dtcd.Rows.Count > 0)
            {
                soluong = dtcd.Rows[0]["soluong"].ToString();
                ngayud = dtcd.Rows[0]["ngay"].ToString();
            }
            ghichu = soluong + " " + dang;
            MessageBox.Show("insert into " + user + thang + ".ba_dieutrict (id,stt,loai,noidung,ghichu,thuchien,ngayud,mabd,ten,soluong,dang,sott,idct,loaiylenh,idduyet,tenhc) values ('" + idtodieutri + "','" + stt + "','" + loai + "',N'" + noidung + "',N'" + ghichu + "','" + thuchien + "',to_date('" + ngayud + "','mm/dd/yyyy hh24:mi'),'-" + mavp + "',N'" + ten + "','" + soluong + "',N'" + dang + "','" + sott + "','" + id + "','" + loaiylenh + "','" + idduyet + "',N'" + tenhc + "')");
            ins = m.execute_data("insert into " + user + thang + ".ba_dieutrict (id,stt,loai,noidung,ghichu,thuchien,ngayud,mabd,ten,soluong,dang,sott,idct,loaiylenh,idduyet,tenhc) values ('" + idtodieutri + "','" + stt + "','" + loai + "',N'" + noidung + "',N'" + ghichu + "','" + thuchien + "',to_date('" + ngayud + "','mm/dd/yyyy hh24:mi'),'-" + mavp + "',N'" + ten + "','" + soluong + "',N'" + dang + "','" + sott + "','" + id + "','" + loaiylenh + "','" + idduyet + "',N'" + tenhc + "')");
            return ins;
        }
    }
}
