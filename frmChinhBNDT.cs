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
    public partial class frmChinhBNDT : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        private string s_mabn = "", sql = "", user = "";

        private void button1_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            s_mabn = textBox1.Text;
            int index = dataGridView1.CurrentRow.Index;
            DataGridViewRow row = dataGridView1.Rows[index];
            string mavaovien = row.Cells["mavaovien"].Value.ToString();
            string makp = row.Cells["makp"].Value.ToString();
            string sql = "update " + user + ".benhandt set makp='" + makp + "' where mabn=" + s_mabn + " and mavaovien=" + mavaovien;
            bool done = m.execute_data(sql);

            if (done)
            {
                MessageBox.Show("Cập nhật thành công");
                LoadData();
            }
        }

        public frmChinhBNDT()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmChinhBNDT_Load(object sender, EventArgs e)
        {

        }

        private void LoadData()
        {
            s_mabn = textBox1.Text;
            if (!String.IsNullOrEmpty(s_mabn))
            {
                sql = "select a.mavaovien as mavaovien, a.maql as maql, b.hoten as hoten, c.tenkp as hiendien,a.makp as makp,d.benhandt as benhandt,d.makp_dt as makp_dt,d.ngayvao as ngayvao from " + user + ".hiendien a inner join " + user + ".btdbn b on a.mabn = b.mabn inner join " + user + ".btdkp_bv c on a.makp=c.makp  inner join (select e.tenkp as benhandt, e.makp as makp_dt,f.maql as maql,to_char(f.ngay,'dd/MM/yyyy hh24:mi') as ngayvao from " + user + ".btdkp_bv e inner join " + user + ".benhandt f on f.makp=e.makp where f.mabn=" + s_mabn + " and f.ngayrv is null) d on a.maql=d.maql where a.mabn=" + s_mabn;
                
                DataSet ds = m.get_data(sql);
                dataGridView1.DataSource = ds.Tables[0];
                string hiendien = ds.Tables[0].Rows[0]["makp"].ToString();
                string benhandt = ds.Tables[0].Rows[0]["makp_dt"].ToString();
                if (hiendien != benhandt)
                {
                    button2.Enabled = true;
                }
            }
            else
            {
                MessageBoxEx.Show("Chưa nhập mã bệnh nhân");
            }
        }
    }
}
