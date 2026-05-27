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
    public partial class frmCapNhatGiaXang : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        private string user = "";
        public frmCapNhatGiaXang()
        {
            InitializeComponent();
        m = Program.dal;
            user = m.user;
        }

        private void frmCapNhatGiaXang_Load(object sender, EventArgs e)
        {
            f_loadData();
        }

        private void f_loadData()
        {
            string sql = "select id,ten,gia_th,gia_bh,gia_dv,gia_nn,gia_cs from " + user + ".v_giavp where id_loai=37";
            DataTable ds = m.get_data(sql).Tables[0];
            dataGridView1.DataSource = ds;
        }

        private void f_Kiemtraso(TextBox txt, String value)
        {
            try
            {
                decimal dc = decimal.Parse(value);
                btnCapNhat.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Giá không đúng định dạng");
                txt.Text = "";
                btnCapNhat.Enabled = false;
            }
        }

        private void txtGia_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                f_Kiemtraso(txtGia, txtGia.Text);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            f_Kiemtraso(txtGia, txtGia.Text);
            string s_gia = txtGia.Text.Trim();
            if (!String.IsNullOrEmpty(s_gia))
            {
                String sql_up = "update " + user + ".v_giavp set gia_th=" + s_gia + ",gia_bh=" + s_gia + ",gia_dv=" + s_gia + ",gia_cs=" + s_gia + ",gia_nn=" + s_gia + " where id_loai=37";
                bool kq = m.execute_data(sql_up);
                if(kq){
                    MessageBox.Show("Cập nhật thành công","Thông báo");
                    btnCapNhat.Enabled = false;
                    txtGia.Text = "";
                    f_loadData();

                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại", "Lỗi");
                }
            }
        }

        private void txtGia_Leave(object sender, EventArgs e)
        {
            f_Kiemtraso(txtGia, txtGia.Text);
        }

        private void txtGia_TextChanged(object sender, EventArgs e)
        {
            if(txtGia.TextLength > 0)
            {
                btnCapNhat.Enabled = true;
            }else
            {
                btnCapNhat.Enabled = false;
            }
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
