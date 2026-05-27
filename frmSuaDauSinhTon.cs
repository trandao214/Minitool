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
using DevExpress.Utils.DirectXPaint;
using System.Net.Sockets;
namespace MiniTool
{
    public partial class frmSuaDauSinhTon : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private string user = "", s_maql = "", s_ngay = "", s_idtodieutri = "",s_mabn="", s_chieucao="",s_cannang="",s_nhiptho="",s_huyetap="",s_nhietdo="",s_mach="", xxx="";
        long l_maql = 0;
        public frmSuaDauSinhTon()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmSuaDauSinhTon_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtMaBn;
            txtMaBn.Focus();
        }

        private void txtNhietDo_TextChanged(object sender, EventArgs e)
        {
            if (txtNhietDo.Text != s_nhietdo)
            {
                btnCapNhay.Enabled = true;
            }
            else
            {
                btnCapNhay.Enabled = false;
            }
        }

        private void txtHyetAp_TextChanged(object sender, EventArgs e)
        {
            if (txtHyetAp.Text != s_huyetap)
            {
                btnCapNhay.Enabled = true;
            }
            else
            {
                btnCapNhay.Enabled = false;
            }
        }

        private void txtNhipTho_TextChanged(object sender, EventArgs e)
        {
            if (txtNhipTho.Text != s_nhiptho)
            {
                btnCapNhay.Enabled = true;
            }
            else
            {
                btnCapNhay.Enabled = false;
            }
        }

        private void txtChieuCao_TextChanged(object sender, EventArgs e)
        {
            if (txtChieuCao.Text != s_chieucao)
            {
                btnCapNhay.Enabled = true;
            }
            else
            {
                btnCapNhay.Enabled = false;
            }
        }

        private void txtCanNang_TextChanged(object sender, EventArgs e)
        {
            if (txtCanNang.Text != s_cannang)
            {
                btnCapNhay.Enabled = true;
            }
            else
            {
                btnCapNhay.Enabled = false;
            }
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

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Action == TreeViewAction.ByMouse)
            {
                try
                {
                    string s = e.Node.FullPath.Trim();
                    int iPos = s.IndexOf("/");
                    string strNgay = s.Substring(iPos - 2, 16);
                    l_maql = long.Parse(e.Node.Tag.ToString());
                    xxx = strNgay.Substring(3, 2) + strNgay.Substring(8, 2);
                    f_getDauSinhTon(strNgay);
                }
                catch { }
            }
        }

        private void f_getDauSinhTon(string ngay)
        {

            string sql_dausinton = "select * from "+ user + xxx +".dausinhton where maql="+ l_maql;
            DataSet dt_dausinhton = new DataSet();
            dt_dausinhton = m.get_data(sql_dausinton);
            if (dt_dausinhton != null)
            {
                s_cannang = dt_dausinhton.Tables[0].Rows[0]["cannang"].ToString();
                s_chieucao = dt_dausinhton.Tables[0].Rows[0]["chieucao"].ToString();
                s_huyetap = dt_dausinhton.Tables[0].Rows[0]["huyetap"].ToString();
                s_mach = dt_dausinhton.Tables[0].Rows[0]["mach"].ToString();
                s_nhietdo = dt_dausinhton.Tables[0].Rows[0]["nhietdo"].ToString();
                s_nhiptho = dt_dausinhton.Tables[0].Rows[0]["nhiptho"].ToString();

                txtCanNang.Text = dt_dausinhton.Tables[0].Rows[0]["cannang"].ToString();
                txtChieuCao.Text = dt_dausinhton.Tables[0].Rows[0]["chieucao"].ToString();
                txtHyetAp.Text = dt_dausinhton.Tables[0].Rows[0]["huyetap"].ToString();
                txtMach.Text = dt_dausinhton.Tables[0].Rows[0]["mach"].ToString();
                txtNhietDo.Text = dt_dausinhton.Tables[0].Rows[0]["nhietdo"].ToString();
                txtNhipTho.Text = dt_dausinhton.Tables[0].Rows[0]["nhiptho"].ToString();

            }
        }

        private void btnCapNhay_Click(object sender, EventArgs e)
        {
            string upd = "";
            if ( txtCanNang.Text != s_cannang)
            {
                if (String.IsNullOrEmpty(upd))
                {
                    upd = "cannang='" + txtCanNang.Text + "'";
                }
                else
                {
                    upd = ",cannang='" + txtCanNang.Text + "'";
                }
            }
            if (txtChieuCao.Text != s_chieucao)
            {
                if (String.IsNullOrEmpty(upd))
                {
                    upd = "chieucao='" + txtChieuCao.Text + "'";
                }
                else
                {
                    upd = ",chieucao='" + txtChieuCao.Text + "'";
                }
            }
            if (txtHyetAp.Text != s_huyetap)
            {
                if (String.IsNullOrEmpty(upd))
                {
                    upd = "huyetap='" + txtHyetAp.Text + "'";
                }
                else
                {
                    upd = ",huyetap='" + txtHyetAp.Text + "'";
                }
            }
            if (txtMach.Text != s_mach)
            {
                if (String.IsNullOrEmpty(upd))
                {
                    upd = "mach='" + txtMach.Text + "'";
                }
                else
                {
                    upd = ",mach='" + txtMach.Text + "'";
                }
            }
            if (txtNhietDo.Text != s_nhietdo)
            {
                if (String.IsNullOrEmpty(upd))
                {
                    upd = "nhietdo='" + txtNhietDo.Text + "'";
                }
                else
                {
                    upd = ",nhietdo='" + txtNhietDo.Text + "'";
                }
            }
            if (txtNhipTho.Text != s_nhiptho)
            {
                if (String.IsNullOrEmpty(upd))
                {
                    upd = "nhiptho='" + txtNhipTho.Text + "'";
                }
                else
                {
                    upd = ",nhiptho='" + txtNhipTho.Text + "'";
                }
            }

            if (!string.IsNullOrEmpty(upd))
            {
               bool done =  m.execute_data("update "+ user + xxx +".dausinhton set "+ upd +" where maql="+ l_maql);
                if (done)
                {
                    MessageBox.Show("Cập nhật thành công");
                    btnCapNhay.Enabled = false;
                }
            }
        }

        private void txtMach_TextChanged(object sender, EventArgs e)
        {
            if(txtMach.Text != s_mach)
            {
                btnCapNhay.Enabled = true;
            }
            else
            {
                btnCapNhay.Enabled = false;
            }
            
        }

        private void f_thongtinbn(String mabn)
        {
            
            DataTable ttbn = new DataTable();
            String sql = "select a.hoten, to_char(a.ngaysinh,'dd/mm/yyyy') as ngaysinh, a.namsinh, a.sonha,a.thon,x.tenpxa as xa, q.tenquan as huyen, t.tentt as tinh, case phai when 0  then 'Nam' when 1 then 'Nữ' end as gioitinh from " + user + ".btdbn a inner join " + user + ".btdpxa x on a.maphuongxa = x.maphuongxa inner join " + user + ".btdquan q on a.maqu = q.maqu inner join " + user + ".btdtt t on a.matt = t.matt where a.mabn = " + mabn;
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

                txtHoTen.Text = ttbn.Rows[0]["hoten"].ToString();
                txtNgaySinh.Text = ngaysinh;
                txtDiaChi.Text = diachi;
                txtGioi.Text = ttbn.Rows[0]["gioitinh"].ToString();
                load_treeView();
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
                s_mabn = txtMaBn.Text;
                f_KiemtraMaBN(txtMaBn, txtMaBn.Text);

            }
        }

        private void txtMabn_TextChanged(object sender, EventArgs e)
        {
            f_Kiemtraso(txtMaBn, txtMaBn.Text);
        }

        private void load_treeView()
        {
            DataSet _dsPttt = new DataSet();
            treeView1.Nodes.Clear();
            string sql = "";
            sql = "select a.maql,a.ngay,to_char(a.ngay, 'yyyymmdd hh24:mi') as yyyymmdd,b.tenkp from  xxx.benhanpk a inner join " + user + ".btdkp_bv b on a.makp = b.makp where a.mabn = '" + s_mabn + "' order by a.ngay ASC";
            string[] nams = m.get_data("select nam from " + user + ".btdbn where mabn='" + s_mabn + "'").Tables[0].Rows[0]["nam"].ToString().Split('+');
            //Array.Reverse(nams);
            
            foreach (var nam in nams)
            {
                
                if (!String.IsNullOrEmpty(nam))
                {
                    string struser = "";
                    struser = m.user + nam;
                    _dsPttt.Merge(m.get_data(sql.Replace("xxx.", struser + ".")));
                }
            }
            TreeNode node, node1;
            _dsPttt.Tables[0].DefaultView.Sort = "maql DESC";
            foreach (DataRow r in _dsPttt.Tables[0].Select("", "yyyymmdd"))
            {
                node = treeView1.Nodes.Add(Utility.DateToString("dd/MM/yyyy HH:mm", DateTime.Parse(r["ngay"].ToString())) );
                node.Tag = r["maql"].ToString();
                node1 = new TreeNode(r["tenkp"].ToString());
                node.Nodes.Add(node1);

            }
        }
    }
}
