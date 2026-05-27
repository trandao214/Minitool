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
    public partial class frmKhoiPhucThuocToDieuTri : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private string user = "", s_maql = "", s_ngay = "", s_idtodieutri = "", s_idduyet="", s_mabn="";
        public frmKhoiPhucThuocToDieuTri()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmKhoiPhucThuocToDieuTri_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtMabn;
            txtMabn.Focus();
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

        private void txtMabn_TextChanged(object sender, EventArgs e)
        {
            f_Kiemtraso(txtMabn, txtMabn.Text);
        }

        private void txtMabn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                s_mabn = txtMabn.Text;
                f_KiemtraMaBN(txtMabn, txtMabn.Text);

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
                    
                    string[] val = e.Node.Tag.ToString().Split(new char[] { ','});
                    s_idtodieutri = val[0];
                    s_idduyet = val[1];
                    
                    f_thuoc_todieutri(s_idtodieutri, s_ngay);
                    f_thuoc_bangke(txtMabn.Text.Trim(), s_maql, s_idtodieutri, s_ngay.Substring(0,10),s_idduyet);
                }
                catch { }
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            bool ins = false;
            foreach (DataGridViewRow r in dataGridView2.Rows)
            {
                String idcd = r.Cells["idcd"].Value.ToString();
                String mabd = r.Cells["mabdcd"].Value.ToString();
                String ngay = r.Cells["ngaycd"].Value.ToString();
                string thang = ngay.Substring(3, 2) + ngay.Substring(8, 2);
                DataTable huy = f_checkTodieutri_huy(s_idtodieutri, mabd, idcd, ngay);

                if (huy != null && huy.Rows.Count > 0)
                {

                    ins = m.execute_data("insert into " + user + thang + ".ba_dieutrict (id,stt,loai,noidung,ghichu,thuchien,ngayud,mabd,ten,soluong,dang,sott,idct,loaiylenh,idduyet,tenhc) values ('" + huy.Rows[0]["id"].ToString() + "','" + huy.Rows[0]["stt"].ToString() + "','" + huy.Rows[0]["loai"].ToString() + "',N'" + huy.Rows[0]["noidung"].ToString() + "',N'" + huy.Rows[0]["ghichu"].ToString() + "','" + huy.Rows[0]["thuchien"].ToString() + "',to_date('" + huy.Rows[0]["ngayud"].ToString() + "','mm/dd/yyyy hh24:mi'),'" + huy.Rows[0]["mabd"].ToString() + "',N'" + huy.Rows[0]["ten"].ToString() + "','" + huy.Rows[0]["soluong"].ToString() + "',N'" + huy.Rows[0]["dang"].ToString() + "','" + huy.Rows[0]["sott"].ToString() + "','" + huy.Rows[0]["idct"].ToString() + "','" + huy.Rows[0]["loaiylenh"].ToString() + "','" + huy.Rows[0]["idduyet"].ToString() + "',N'" + huy.Rows[0]["tenhc"].ToString() + "')");
                }
                
            }
            if (ins)
            {
                MessageBox.Show("Insert thành công!");
                f_thuoc_todieutri(s_idtodieutri, s_ngay);
                f_thuoc_bangke(txtMabn.Text.Trim(), s_maql, s_idtodieutri, s_ngay, s_idduyet);
            }
        }

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            string idd = dataGridView1.Rows[index].Cells["idduyet"].Value.ToString();
            string mabd = dataGridView1.Rows[index].Cells["mavp"].Value.ToString();
            bool phieu = f_checkthuocphieu(s_mabn, idd, mabd);
            if (phieu)
            {
                btnXoa.Enabled = true;
            }else
            {
                btnXoa.Enabled = false;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string xxx = s_ngay.Substring(3, 2) + s_ngay.Substring(8, 2);
            int index = dataGridView1.CurrentRow.Index;
            string mabd = dataGridView1.Rows[index].Cells["mavp"].Value.ToString();
            string idduyet = dataGridView1.Rows[index].Cells["idduyet"].Value.ToString();
            string stt = dataGridView1.Rows[index].Cells["stt"].Value.ToString();
            bool res = m.execute_data("delete "+ user + xxx +".ba_dieutrict where id="+ s_idtodieutri +" and mabd="+ mabd +" and idduyet="+ idduyet +" and stt="+ stt);
            if (res)
            {
                MessageBox.Show("Thành công");
                btnXoa.Enabled = false;
                f_thuoc_todieutri(s_idtodieutri, s_ngay);
            }
            else
            {
                MessageBox.Show("Không thành công");
            }
        }

        private void f_thuoc_todieutri(String id, string ngay)
        {
            string xxx = ngay.Substring(3, 2) + ngay.Substring(8, 2);
            DataSet ds = new DataSet();
            String sql = "Select stt as stt,noidung as ten, ghichu,soluong, dang as dvt,  mabd as mavp, idduyet from " + user + xxx + ".ba_dieutrict where id=" + id + " and stt > 0 order by sott ASC";
            ds = m.get_data(sql);
            dataGridView1.DataSource = ds.Tables[0];
        }

        private void f_thuoc_bangke(String mabn, String maql, String idtodieutri, String ngay, string idduyet)
        {
            string xxx = ngay.Substring(3, 2) + ngay.Substring(8, 2);
            DataSet ds = new DataSet();
            string loaiphieu = m.get_data("select loai from " + user + xxx + ".d_duyet where id=" + idduyet).Tables[0].Rows[0][0].ToString();
            String sql = "";
            if (loaiphieu=="2")
            {
                sql = "select concat(b.ten,concat(' ', b.hamluong )) as tencd,to_char(a.ngay,'dd/mm/yyyy') as ngaycd,a.soluong as soluongcd,b.dang as dvtcd, a.mabd as mabdcd,a.id as idcd,concat(concat(b.tenhc,concat(concat( '( ', b.ten ), ' ) ')),b.hamluong) as tenf  from " + user + xxx + ".d_xuatsdct a inner join mqsoftvonhai.d_dmbd b on a.mabd = b.id  where a.id in (select id from " + user + xxx + ".d_xuatsdll where idduyet in (select id from " + user + xxx + ".d_xtutrucll where idduyet="+ idduyet +" and to_char(ngayylenh,'dd/mm/yyyy')='"+ ngay +"' and mabn="+ mabn +")) and a.mabd not in (select mabd from "+ user + xxx +".ba_dieutrict where id="+ idtodieutri +"and stt > 0)";
            }else if (loaiphieu == "1")
            {
                sql = "select concat(b.ten,concat(' ', b.hamluong )) as tencd,to_char(a.ngay,'dd/mm/yyyy') as ngaycd,a.soluong as soluongcd,b.dang as dvtcd, a.mabd as mabdcd,a.id as idcd,concat(concat(b.tenhc,concat(concat( '( ', b.ten ), ' ) ')),b.hamluong) as tenf  from " + user + xxx + ".d_xuatsdct a inner join mqsoftvonhai.d_dmbd b on a.mabd = b.id where a.id in (select id from " + user + xxx + ".d_xuatsdll where idduyet in (select id from " + user + xxx + ".d_dutrull where idduyet=" + idduyet + " and to_char(ngayylenh,'dd/mm/yyyy')='" + ngay + "' and mabn=" + mabn + ")) and a.mabd not in (select mabd from " + user + xxx + ".ba_dieutrict where id=" + idtodieutri + "and stt > 0)";
            }
            MessageBox.Show(sql);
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
                sql = "select id,ngay,to_char(ngay, 'yyyymmdd hh24:mi') as yyyymmdd,idduyet from " + user + thangvv + ".ba_dieutri where idthuchien in (select id from " + user + thangvv + ".ba_thuchien where mabn=" + mabn + " and maql=" + maql + ")";
            }
            else
            {
                sql = "select id,ngay,to_char(ngay, 'yyyymmdd hh24:mi') as yyyymmdd,idduyet from " + user + thangvv + ".ba_dieutri where idthuchien in (select id from " + user + thangvv + ".ba_thuchien where mabn=" + mabn + " and maql=" + maql + ") union all select id,ngay,to_char(ngay, 'yyyymmdd hh24:mi') as yyyymmdd,idduyet from " + user + now + ".ba_dieutri where idthuchien in (select id from " + user + now + ".ba_thuchien where mabn=" + mabn + " and maql=" + maql + ")";
            }
            ds = m.get_data(sql);

            TreeNode node;
            ds.Tables[0].DefaultView.Sort = "NGAY DESC";
            foreach (DataRow r in ds.Tables[0].Select("", "yyyymmdd"))
            {
                node = treeView1.Nodes.Add(Utility.DateToString("dd/MM/yyyy HH:mm", DateTime.Parse(r["ngay"].ToString())));
                node.Tag = r["id"].ToString()+","+ r["idduyet"].ToString();

            }
        }

        private DataTable f_checkTodieutri_huy(String idtodieutri, string mabd, String idcd, string ngay)
        {
            DataTable result = new DataTable();
            String xxx = ngay.Substring(3, 2) + ngay.Substring(8, 2);
            String sql = "select id,stt,loai,noidung,ghichu,thuchien,to_char(ngayud,'mm/dd/yyyy hh24:mi') as ngayud,mabd,ten,soluong,dang,sott,idct,loaiylenh,idduyet,tenhc from " + user + xxx + ".ba_dieutrict_huy where id=" + idtodieutri + " and mabd= " + mabd + " and idct=" + idcd;
            MessageBox.Show(sql);
            result = m.get_data(sql).Tables[0];
            return result;
        }

        private bool f_checkthuocphieu (string mabn,string idduyet, string mabd)
        {
            bool res = false;
            DataSet dt_loai = new DataSet();
            string xxx = s_ngay.Substring(3,2) + s_ngay.Substring(8, 2);
            
            string sql_loai = "select loai from " + user + xxx + ".d_duyet where id =" + idduyet;
            dt_loai = m.get_data(sql_loai);
            if (dt_loai != null && dt_loai.Tables[0].Rows.Count > 0)
            {
                String loai = dt_loai.Tables[0].Rows[0][0].ToString();
                switch (loai)
                {
                    case "1":
                        DataSet dutru = new DataSet();
                        string sql_dutru = "select * from " + user + xxx + ".d_dutruct where id in (select id from " + user + xxx + ".d_dutrull where mabn=" + mabn + " and idduyet=" + idduyet + ") and mabd=" + mabd;
                        dutru = m.get_data(sql_dutru);
                        if(dutru != null && dutru.Tables[0].Rows.Count > 0)
                        {
                            res = true;
                        }
                        break;
                    case "2":
                        DataSet tutruc = new DataSet();
                        string sql_tutruc = "select * from " + user + xxx + ".d_xtutrucct where id in (select id from " + user + xxx + ".d_xtutrucll where mabn=" + mabn + " and idduyet=" + idduyet + ") and mabd=" + mabd;
                        tutruc = m.get_data(sql_tutruc);
                        if (tutruc != null && tutruc.Tables[0].Rows.Count > 0)
                        {
                            res = true;
                        }
                        break;

                }
                MessageBox.Show(loai);
            }
            return res;
        }
       
    }
}
