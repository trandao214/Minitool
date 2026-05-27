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
    public partial class frmSuaGioXN : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        private string user = "", sql="";
        public frmSuaGioXN()
        {
            
            InitializeComponent();
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            m = Program.dal;
            user = m.user;
        }

        private void frmSuaGioXN_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            DataGridViewRow row = dataGridView1.Rows[index];
            //MessageBox.Show(row.Cells["ngaychidinh"].Value.ToString() +" - "+ row.Cells["ngaychidinh_old"].Value.ToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            string day = dateTimePicker1.Value.ToString("dd");
            string xxx = dateTimePicker1.Value.ToString("MMyy");
            string ngay = dateTimePicker1.Value.ToString("dd/MM/yyyy");
            string mabn = textBox1.Text;

            if (!String.IsNullOrEmpty(mabn))
            {
                string tenbn = m.get_data("select hoten from " + user + ".btdbn where mabn=" + mabn).Tables[0].Rows[0][0].ToString();
                textBox2.Text = tenbn;
                sql = "select a.id as id, a.maql as maql, a.mavaovien as mavaovien, a.mavp as mavp, case when a.done = 1 then 'Đã có kết quả' when a.done = 2 then 'Đã lấy mẫu' else '' end as trangthai, b.ten as tenxn, c.tenkp as tenkp,to_char(a.ngay,'dd/mm/yyyy hh24:mi') as ngaychidinh, to_char(a.ngaylaymau,'dd/mm/yyyy hh24:mi') as ngaylaymau, to_char(a.ngaykq,'dd/mm/yyyy hh24:mi') as ngaykq,to_char(a.ngay,'dd/mm/yyyy hh24:mi') as ngaychidinh_old,to_char(a.ngaylaymau,'dd/mm/yyyy hh24:mi') as ngaylaymau_old,to_char(a.ngaykq,'dd/mm/yyyy hh24:mi') as ngaykq_old from " + user + xxx + ".v_chidinh a inner join " + user + ".v_giavp b on a.mavp = b.id inner join " + user + ".btdkp_bv c on a.makp = c.makp where a.mabn=" + mabn + " and to_char(a.ngay,'dd')='" + day + "' and a.mavp in (select id from " + user + ".v_giavp  where id_loai in (select id from mqsoftvonhai.v_loaivp where id_nhom in (select ma from " + user + ".v_nhomvp where idnhombhyt in (select id from " + user +".v_nhombhyt where mabh=1))) and hide=0)";
                //MessageBox.Show(sql);
                if (m.get_data(sql).Tables[0].Rows.Count > 0)
                {
                    DataSet ds = m.get_data(sql);
                    dataGridView1.DataSource = ds.Tables[0];
                    button2.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Ngày" + ngay + " không có xét nghiệm");
                }
            }
            else
            {                
                MessageBox.Show("Chưa nhập mã bệnh nhân");
            }

        }

        
    }
}
