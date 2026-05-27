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
    public partial class frmChuyenKhoa : Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        private string  user = "", s_mabn = "",s_mavaovien="",s_makp="",s_maql="";

        private void txtmabn_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                s_mabn = txtmabn.Text;
                f_loadData(s_mabn);
            }
        }

        public frmChuyenKhoa()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmChuyenKhoa_Load(object sender, EventArgs e)
        {
            cbkhoaphongmoi.ValueMember = "makp";
            cbkhoaphongmoi.DisplayMember = "tenkp";
        }

        private void btcapnhat_Click(object sender, EventArgs e)
        {
            string kp_new = cbkhoaphongmoi.SelectedValue.ToString();
            String sql_hiendien = "select * from " + user + ".hiendien where mabn=" + s_mabn + " and mavaovien=" + s_mavaovien;
            String sql_benhandt = "select * from " + user + ".benhandt where mabn=" + s_mabn + " and mavaovien=" + s_mavaovien;
            String sql_nhapkhoa = "select * from " + user + ".nhapkhoa where mabn=" + s_mabn + " and maql=" + s_maql;
            DataTable dt_hiendien = new DataTable();
            DataTable dt_benhandt = new DataTable();
            DataTable dt_nhapkhoa = new DataTable();
            bool done = false;
            dt_hiendien = m.get_data(sql_hiendien).Tables[0];
            dt_benhandt = m.get_data(sql_benhandt).Tables[0];
            dt_nhapkhoa = m.get_data(sql_nhapkhoa).Tables[0];
            if (dt_hiendien != null && dt_hiendien.Rows.Count>0)
            {
                done = m.execute_data("update "+ user +".hiendien set makp='"+ kp_new +"' where mabn="+ s_mabn +" and mavaovien="+ s_mavaovien);
            }
            if (dt_benhandt != null && dt_benhandt.Rows.Count > 0)
            {
                done = m.execute_data("update " + user + ".benhandt set makp='" + kp_new + "' where mabn=" + s_mabn + " and mavaovien=" + s_mavaovien);
            }
            if (dt_nhapkhoa != null && dt_nhapkhoa.Rows.Count > 0)
            {
                done = m.execute_data("update " + user + ".nhapkhoa set makp='" + kp_new + "' where mabn=" + s_mabn + " and maql=" + s_maql);
            }

            if (done)
            {
                MessageBox.Show("Chuyển khoa thành công");
                btcapnhat.Enabled = false;
            }
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbkhoaphongmoi_SelectedIndexChanged(object sender, EventArgs e)
        {
            string kp_new = cbkhoaphongmoi.SelectedValue.ToString();
            if (kp_new != s_makp)
            {
                btcapnhat.Enabled = true;
            }else
            {
                btcapnhat.Enabled = false;
            }
        }

        private void f_loadData(String mabn)
        {
            String sql = "select * from " + user + ".hiendien where mabn=" + mabn;
            DataTable dt = m.get_data(sql).Tables[0];
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy bệnh nhân");
            }else
            {
                String sql_tt = "select a.hoten,to_char(a.ngaysinh,'dd/mm/yyyy') as ngaysinh,a.namsinh, case a.phai when 0 then 'Nam' when 1 then 'Nữ'  end as gioitinh, a.thon ,x.tenpxa as xa,q.tenquan as quan,t.tentt as tinh,h.ngayvv ,kp.tenkp, kp.makp, h.mavaovien, h.maql from  " + user + ".btdbn a inner join " + user + ".btdpxa x on a.maphuongxa = x.maphuongxa inner join " + user + ".btdquan q on a.maqu = q.maqu  inner join " + user + ".btdtt t on a.matt = t.matt  inner join "+ user +".hiendien h on a.mabn=h.mabn inner join "+ user +".btdkp_bv kp on h.makp=kp.makp where a.mabn=" + mabn;
                DataTable dttt = m.get_data(sql_tt).Tables[0];
                
                if(!String.IsNullOrEmpty(dttt.Rows[0]["ngaysinh"].ToString()))
                {
                    txtngaysinh.Text = dttt.Rows[0]["ngaysinh"].ToString();
                }else
                {
                    txtngaysinh.Text = dttt.Rows[0]["namsinh"].ToString();
                }
                txthoten.Text = dttt.Rows[0]["hoten"].ToString();
                txtngayvaovien.Text = dttt.Rows[0]["ngayvv"].ToString();
                txtkhoaphong.Text = dttt.Rows[0]["tenkp"].ToString();
                txtgioitinh.Text = dttt.Rows[0]["gioitinh"].ToString();
                string thon = dttt.Rows[0]["thon"].ToString();
                string pxa = dttt.Rows[0]["xa"].ToString();
                string quan = dttt.Rows[0]["quan"].ToString();
                string tinh = dttt.Rows[0]["tinh"].ToString();
                string diachi = "";
                if (!String.IsNullOrEmpty(thon))
                {
                    diachi = thon + ", " + pxa + ", " + quan + ", " + tinh;
                }
                else
                {
                    diachi = pxa + ", " + quan + ", " + tinh;
                }
                s_makp = dttt.Rows[0]["makp"].ToString();
                s_mavaovien = dttt.Rows[0]["mavaovien"].ToString();
                s_maql = dttt.Rows[0]["maql"].ToString();
                s_mabn = mabn;
                txtdiachi.Text = diachi;
                string sql_kp = "select makp,tenkp from " + user + ".btdkp_bv where thucke >0";
                DataTable dtkp = m.get_data(sql_kp).Tables[0];
                cbkhoaphongmoi.DataSource = dtkp;
                cbkhoaphongmoi.SelectedValue = dttt.Rows[0]["makp"].ToString();

            }
        }
    }
}
