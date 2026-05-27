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

    public partial class frmTomTatBenhAn : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private string user = "", s_maql = "", s_ngay = "", s_mabn = "",s_id="", s_dienbien ="",s_phuongphap="",s_tomtat="";

        private void label10_Click(object sender, EventArgs e)
        {

        }

        public frmTomTatBenhAn()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmTomTatBenhAn_Load(object sender, EventArgs e)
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

        private void btnXoa_Click(object sender, EventArgs e)
        {
            bool res = m.execute_data("delete "+ user +".tomtatbenhan where id="+ s_id);
            if (res) {
                MessageBox.Show("Xóa thành công");
            }else
            {
                MessageBox.Show("Xóa không thành công");
            }
            btnXoa.Enabled = false;
            f_empty();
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
                s_mabn = value;
                f_thongtinbn(s_mabn);
                load_treeView(s_mabn);
            }
        }

        private void txtdienbien_TextChanged(object sender, EventArgs e)
        {
            string dienbien = txtdienbien.Text;
            if (dienbien != s_dienbien)
            {
                btnCapNhat.Enabled = true;
            }else
            {
                btnCapNhat.Enabled = false;
            }
        }

        private void txtTomtat_TextChanged(object sender, EventArgs e)
        {
            string tomtat = txtTomtat.Text;
            if (tomtat != s_tomtat)
            {
                btnCapNhat.Enabled = true;
            }
            else
            {
                btnCapNhat.Enabled = false;
            }
        }

        private void txtPhuongphap_TextChanged(object sender, EventArgs e)
        {
            string phuongphap = txtPhuongphap.Text;
            if (phuongphap != s_phuongphap)
            {
                btnCapNhat.Enabled = true;
            }
            else
            {
                btnCapNhat.Enabled = false;
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string phuongphap = txtPhuongphap.Text.Trim();
            string tomtat = txtTomtat.Text.Trim();
            string dienbien = txtdienbien.Text.Trim();
            string str_upd = "";
            if(dienbien != s_dienbien)
            {
                if (String.IsNullOrEmpty(str_upd))
                {
                    str_upd = "benhly=N'" + dienbien + "'";
                }else
                {
                    str_upd = str_upd +",benhly=N'" + dienbien + "'";
                }
            }
            if (phuongphap != s_phuongphap)
            {
                if (String.IsNullOrEmpty(str_upd))
                {
                    str_upd = "dieutri=N'" + phuongphap + "'";
                }
                else
                {
                    str_upd = str_upd + ",dieutri=N'" + phuongphap + "'";
                }
            }
            if (tomtat != s_tomtat)
            {
                if (String.IsNullOrEmpty(str_upd))
                {
                    str_upd = "ketqua=N'" + tomtat + "'";
                }
                else
                {
                    str_upd = str_upd + ",ketqua=N'" + tomtat + "'";
                }
            }

            if (!String.IsNullOrEmpty(str_upd))
            {
                bool res = m.execute_data("update "+ user +".tomtatbenhan set "+ str_upd +" where id="+ s_id);
                if (res)
                {
                    MessageBox.Show("Cập nhật thành công");
                    load_treeView(s_mabn);
                }else
                {
                    MessageBox.Show("Cập nhật không thành công");
                }
                btnCapNhat.Enabled = false;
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
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin bệnh nhân. Kiểm tra lại mã bệnh nhân !");
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

            if (e.Action == TreeViewAction.ByMouse)
            {
                
                try
                {
                    s_ngay = e.Node.FullPath.Trim();
                    string[] val = e.Node.Tag.ToString().Split(new char[] { ',' });
                    s_id = val[0];
                    s_maql = val[1];                    
                    f_thongtin(s_id);
                    btnXoa.Enabled = true;
                }
                catch { }
            }
        }

        private void f_thongtin(string id)
        {
            DataSet dt = new DataSet();
            String sql = "select * from " + user + ".tomtatbenhan where id=" + id;
            dt = m.get_data(sql);
            if (dt != null && dt.Tables[0].Rows.Count > 0)
            {
                s_dienbien = dt.Tables[0].Rows[0]["benhly"].ToString();
                s_phuongphap = dt.Tables[0].Rows[0]["ketqua"].ToString();
                s_tomtat = dt.Tables[0].Rows[0]["dieutri"].ToString();
                txtdienbien.Text = s_dienbien;
                txtPhuongphap.Text = s_phuongphap;
                txtTomtat.Text = s_tomtat;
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
        private void load_treeView(String mabn)
        {
            DataSet ds = new DataSet();
            treeView1.Nodes.Clear();
            string now = DateTime.Now.ToString("MMyy");
            string sql = "";

           sql = "select a.id,a.den,to_char(a.den, 'yyyymmdd hh24:mi') as yyyymmdd,a.maql,b.tenkp from " + user + ".tomtatbenhan a inner join "+ user +".btdkp_bv b on a.makp = b.makp where a.mabn=" + mabn;
            ds = m.get_data(sql);

            TreeNode node,node1;
            ds.Tables[0].DefaultView.Sort = "den DESC";
            foreach (DataRow r in ds.Tables[0].Select("", "yyyymmdd"))
            {
                node = treeView1.Nodes.Add(Utility.DateToString("dd/MM/yyyy HH:mm", DateTime.Parse(r["den"].ToString())));
                node.Tag = r["id"].ToString() + "," + r["maql"].ToString();
                node1 = new TreeNode(r["tenkp"].ToString());
                node.Nodes.Add(node1);

            }
        }

        private void f_empty()
        {
            txtdienbien.Text = "";
            txtPhuongphap.Text = "";
            txtTomtat.Text = "";
            load_treeView(s_mabn);
        }
    }
}
