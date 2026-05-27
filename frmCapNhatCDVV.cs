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
    public partial class frmCapNhatCDVV : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        String s_mabn = "", s_maicd = "",user ="",s_chandoan="",id="";
        public frmCapNhatCDVV()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmCapNhatCDPhieuCS_Load(object sender, EventArgs e)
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

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMabn_TextChanged(object sender, EventArgs e)
        {
            f_Kiemtraso(txtMabn,txtMabn.Text);
        }

        private void tbnXem_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtMabn.Text.Trim()))
            {
                MessageBox.Show("Chưa nhập mã bệnh nhân");
                txtMabn.Focus();
            }else
            {
                s_mabn = txtMabn.Text.Trim();
                bool ttbn = f_thongtinbb(s_mabn);
                if (ttbn)
                {
                    f_dotdieutri(s_mabn);
                }
            }
        }

        private void txtMabn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (String.IsNullOrEmpty(txtMabn.Text.Trim()))
                {
                    MessageBox.Show("Chưa nhập mã bệnh nhân");
                    txtMabn.Focus();
                }else
                {
                    s_mabn = txtMabn.Text.Trim();
                    bool ttbn = f_thongtinbb(s_mabn);
                    if (ttbn)
                    {
                        f_dotdieutri(s_mabn);
                    }
                }
            }
        }

        private void f_dotdieutri(String mabn)
        {
            String sql = "select id,to_char(ngay,'dd/mm/yyyy hh24:mi') as ngay from "+ user +".nhapkhoa where mabn='"+ mabn +"' order by ngay ASC";
            DataTable dt = new DataTable();
            dt = m.get_data(sql).Tables[0];
            DataTable dsdt = new DataTable();
            dsdt.Columns.Add("id");
            dsdt.Columns.Add("ngay");
            if (dt != null || dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow nr = dsdt.NewRow();
                    nr["ngay"] = dr["ngay"];
                    nr["id"] = dr["id"];
                    dsdt.Rows.Add(nr);
                }

                if (dsdt.Rows.Count > 0)
                {
                    cbNgayvv.DisplayMember = "ngay";
                    cbNgayvv.ValueMember = "id";
                    cbNgayvv.DataSource = dsdt;
                    cbNgayvv.SelectedIndex = 0;
                }
            }else
            {
                MessageBox.Show("Không có thông tin nhập khoa");
            }
            
        }

        private void cbNgayvv_SelectedValueChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                id = cb.SelectedValue.ToString();
                f_loadChanDoan(id);
            }
        }

        private bool f_thongtinbb(String mabn)
        {
            bool result = false;
            String sql = "select a.hoten,to_char(a.ngaysinh,'dd/mm/yyyy') as ngaysinh, a.namsinh,a.thon,x.tenpxa as xa,q.tenquan as quan,t.tentt as tinh from "+ user +".btdbn a inner join "+ user + ".btdpxa x on a.maphuongxa=x.maphuongxa inner join " + user + ".btdquan q on a.maqu = q.maqu inner join " + user + ".btdtt t on a.matt = t.matt where a.mabn='"+ mabn +"'";
            DataTable ttbn = new DataTable();
            
            ttbn = m.get_data(sql).Tables[0];
            if (ttbn != null && ttbn.Rows.Count > 0)
            {
                txtHoten.Text = ttbn.Rows[0]["hoten"].ToString();
                if (!String.IsNullOrEmpty(ttbn.Rows[0]["ngaysinh"].ToString()))
                {
                    txtNamsinh.Text = ttbn.Rows[0]["ngaysinh"].ToString();
                }else
                {
                    txtNamsinh.Text = ttbn.Rows[0]["namsinh"].ToString();
                }
                
                String diachi = "";
                if (!String.IsNullOrEmpty(ttbn.Rows[0]["thon"].ToString().Trim()))
                {
                    diachi += ttbn.Rows[0]["thon"].ToString().Trim() + ", ";
                }
                if (!String.IsNullOrEmpty(ttbn.Rows[0]["xa"].ToString().Trim()))
                {
                    diachi += ttbn.Rows[0]["xa"].ToString().Trim() + ", ";
                }
                if (!String.IsNullOrEmpty(ttbn.Rows[0]["quan"].ToString().Trim()))
                {
                    diachi += ttbn.Rows[0]["quan"].ToString().Trim() + ", ";
                }
                diachi += ttbn.Rows[0]["tinh"].ToString().Trim();
                txtDiachi.Text = diachi;
                result = true;
            }
            else
            {
                MessageBox.Show("Bệnh nhân không "+ mabn +" tồn tại");
                result = false;

            }
            return result;
        }

        private void txtICD_TextChanged(object sender, EventArgs e)
        {
            string icd = txtICD.Text;
            txtICD.Text = icd.ToUpper();
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            String maicd_moi = txtICD.Text;
            String chandoan_moi = txtChanDoan.Text;
            
            if (maicd_moi != s_maicd)
            {
                String sql = "update "+ user +".nhapkhoa set maicd ='"+ maicd_moi +"',chandoan='"+ chandoan_moi +"' where id="+ id;
                bool res = m.execute_data(sql);
                if (res)
                {
                    MessageBox.Show("Cập nhật thành công");
                    btnCapnhat.Enabled = false;
                }
            }

            
        }

        private void txtICD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                String maicd = txtICD.Text.Trim();
                if (!String.IsNullOrEmpty(maicd) && maicd != s_maicd)
                {
                    f_getChanDoan(maicd);
                    btnCapnhat.Enabled = true;
                }else
                {
                    btnCapnhat.Enabled = false;
                    MessageBox.Show("Chưa nhập chẩn đoán");
                }
            }
        }

        private void f_loadChanDoan(String id)
        {
            String sql = "Select maicd,chandoan from "+ user +".nhapkhoa where id="+id;
            DataTable dtcd = m.get_data(sql).Tables[0];
            if(dtcd != null && dtcd.Rows.Count > 0)
            {
                s_maicd = dtcd.Rows[0]["maicd"].ToString();
                s_chandoan = dtcd.Rows[0]["chandoan"].ToString();
                txtICD.Text = dtcd.Rows[0]["maicd"].ToString();
                txtChanDoan.Text = dtcd.Rows[0]["chandoan"].ToString();
            }
            else
            {
                s_maicd = "";
                s_chandoan = "";
            }
        }

        private void f_getChanDoan(String maicd)
        {
            String sql = "select cicd10 as maicd, vviet as chandoan from "+ user +".icd10 where cicd10='"+ maicd +"'";
 
            DataTable dticd = new DataTable();
            dticd = m.get_data(sql).Tables[0];
            if (dticd != null && dticd.Rows.Count >0)
            {
                txtChanDoan.Text = dticd.Rows[0]["chandoan"].ToString();
                txtICD.Text = dticd.Rows[0]["maicd"].ToString();
            }
        }

    }
}
