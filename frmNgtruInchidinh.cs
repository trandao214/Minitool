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

namespace MiniTool
{
    public partial class frmNgtruInchidinh : Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        string user = "", s_mabn="",s_ids="",s_done="";


        public frmNgtruInchidinh()
        {
            InitializeComponent();
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            m = Program.dal;
            user = m.user;
        }
        

        private void frmNgtruInchidinh_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadData();
        }

        private void dataGridView1_OnCellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            MessageBox.Show("chọn");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            s_mabn = textBox1.Text;
            
            string xxx = dateTimePicker1.Value.ToString("MMyy");
            string day = dateTimePicker1.Value.ToString("dd");
            string ids = "",done="";
           
            
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool selected = Convert.ToBoolean(row.Cells["chon"].Value);
                if (selected)
                {
                    if (String.IsNullOrEmpty(ids))
                    {
                        ids += row.Cells["id"].Value.ToString();
                    }
                    else
                    {
                        ids += ","+ row.Cells["id"].Value.ToString();
                    }
                    
                }
                
            }
            if (!string.IsNullOrEmpty(ids))
            {
                string upd_cd = "update " + user + xxx + ".v_chidinh set done=0 where id in (" + ids + ")";
                bool cd = m.execute_data(upd_cd);
                if (cd)
                {
                    MessageBox.Show("Thành công");
                    s_ids = ids;
                    s_done = done;
                    ids = "";
                    loadData();
                }
                else
                {
                    MessageBox.Show("Không thành công");
                }
            }
        }

 
        private void button4_Click(object sender, EventArgs e)
        {
            string xxx = dateTimePicker1.Value.ToString("MMyy");
            string day = dateTimePicker1.Value.ToString("dd");
            bool sucssec = false;
            if (!String.IsNullOrEmpty(s_mabn))
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                  
                        string id = row.Cells["id"].Value.ToString();
                        string mavp = row.Cells["mavp"].Value.ToString();
                        string ngaykq = row.Cells["ngaykq"].Value.ToString();
                        string ngaylaymau = row.Cells["ngaylaymau"].Value.ToString();
                        int done = Convert.ToInt32(row.Cells["done"].Value);
                        int nhom = get_nhomvp(mavp);
                        if(done == 0)
                        {
                            if(nhom == 3)
                            {
                                if (!String.IsNullOrEmpty(ngaylaymau))
                                {
                                    if (!String.IsNullOrEmpty(ngaykq))
                                    {
                                        sucssec= m.execute_data("update " + user + xxx + ".v_chidinh set done = 1 where id=" + id);
                                    }
                                    else
                                    {
                                        sucssec= m.execute_data("update " + user + xxx + ".v_chidinh set done = 2 where id=" + id);
                                    }
                                }
                            }
                            else
                            {
                                if (!String.IsNullOrEmpty(ngaykq))
                                {
                                    sucssec = m.execute_data("update " + user + xxx + ".v_chidinh set done = 1 where id=" + id);
                                }
                            }
                        }
                    
                                      
                }

                if (sucssec)
                {
                    MessageBox.Show("Khôi phục thành công");
                    loadData();
                }
                else
                {
                    MessageBox.Show("Khôi phục không thành công");
                    loadData();
                }
            }
            else
            {
                MessageBox.Show("Nhập mã bệnh nhân");
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                loadData();
            }
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            s_mabn = textBox1.Text;
            string xxx = dateTimePicker1.Value.ToString("MMyy");
            string day = dateTimePicker1.Value.ToString("dd");
            string ids = "",done="";
            

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (String.IsNullOrEmpty(ids))
                {
                    ids += row.Cells["id"].Value.ToString();
                }
                else
                {
                    ids += "," + row.Cells["id"].Value.ToString();
                }
            }
            if (!string.IsNullOrEmpty(ids))
            {
                string upd_cd = "update " + user + xxx + ".v_chidinh set done=0 where id in (" + ids + ")";
                bool cd = m.execute_data(upd_cd);
                if (cd)
                {
                    MessageBox.Show("Thành công");
                    s_ids = ids;
                    s_done = done;
                    loadData();
                }
                else
                {
                    MessageBox.Show("Không thành công");
                }
            }
        }

        private void loadData()
        {
            s_mabn = textBox1.Text.Trim();
            string xxx = dateTimePicker1.Value.ToString("MMyy");
            string day = dateTimePicker1.Value.ToString("dd");
            

            if (!String.IsNullOrEmpty(s_mabn))
            {
                bool ena = false;
                string sql = "select b.ten as ten,a.ngay as ngay, Case when a.done = 1 then 'Đã có kết quả'  when a.done = 2 then 'Đã lấy mẫu' else 'Chưa có kết quả' end as trangthai,c.tenkp as tenkp,a.mavp as mavp,a.makp as makp,a.id as id, a.done as done, a.ngaylaymau as ngaylaymau, a.ngaykq as ngaykq from " + user + xxx + ".v_chidinh a inner join " + user + ".v_giavp b on b.id = a.mavp inner join " + user + ".btdkp_bv c on c.makp = a.makp where a.mabn=" + s_mabn + " and to_char(ngay,'dd')='" + day + "' and a.mavp in (select id from " + user + ".v_giavp where id_loai in (select id from " + user + ".v_loaivp where id_nhom in (3,5,12)))";
                string sql1 = "select b.ten as ten,a.ngay as ngay, Case when a.done = 1 then 'Đã có kết quả'  when a.done = 2 then 'Đã lấy mẫu' else '' end as trangthai,c.tenkp as tenkp,a.mavp as mavp,a.makp as makp,a.id as id, a.done as done from " + user + xxx + ".v_chidinh a inner join " + user + ".v_giavp b on b.id = a.mavp inner join " + user + ".btdkp_bv c on c.makp = a.makp where a.mabn=" + s_mabn + " and to_char(ngay,'dd')='" + day + "' and a.mavp in (select id from " + user + ".v_giavp where id_loai in (select id from " + user + ".v_loaivp where id_nhom in (3,5,12))) and done in (1,2)";
                string tenbn = m.get_data("select hoten from " + user + ".btdbn where mabn=" + s_mabn).Tables[0].Rows[0][0].ToString();
                textBox2.Text = tenbn;
                if (m.get_data(sql).Tables[0].Rows.Count > 0)
                {
                    DataSet ds = m.get_data(sql);
                    dataGridView1.DataSource = ds.Tables[0];
                    if (m.get_data(sql1).Tables[0].Rows.Count > 0)
                    {
                        button2.Enabled = true;
                        button3.Enabled = true;
                    }
                    else
                    {
                        button2.Enabled = false;
                        button3.Enabled = false;
                    }
                    foreach (DataGridViewRow dr in dataGridView1.Rows)
                    {
                        if(dr.Cells["done"].Value.ToString() == "0" && !String.IsNullOrEmpty(dr.Cells["done"].Value.ToString()))
                        {
                            ena = true;
                        }
                        
                    }
                    button4.Enabled = ena;

                }
                else
                {

                    MessageBox.Show("Không có chỉ định nào");
                }
                
            }else
            {
                MessageBox.Show("Chưa nhập mã bệnh nhân");
            }
        }
        private int get_nhomvp(string mavp)
        {
            int id_nhom = 0;
            string sql = "select a.id_nhom from " + user + ".v_loaivp a inner join " + user + ".v_giavp b on b.id_loai = a.id where b.id = " + mavp;
            DataSet dsn = m.get_data(sql);
            id_nhom = Convert.ToInt32(dsn.Tables[0].Rows[0][0]);
            return id_nhom;
        }
    }
}
