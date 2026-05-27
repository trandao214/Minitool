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
    public partial class frmNgtrPKBN : Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        private string  sql="", user = "",xxx ="", s_mabn="",s_mavaovien="";
        public frmNgtrPKBN()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            button2.Enabled = true;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                if (string.IsNullOrEmpty(textBox1.Text.Trim()))
                {
                    MessageBox.Show("Chưa nhập mã bệnh nhân");
                    textBox1.Focus();
                }else
                {
                    f_loadDotKham(textBox1.Text.Trim());
                }
                
            }
        }

        private void f_loadDotKham(string mabn)
        {
            s_mabn = mabn;
            //cbNgayKham.Items.Clear();
            DataTable dsdotkham = new DataTable();
            dsdotkham.Columns.Add("ngay");
            dsdotkham.Columns.Add("mavaovien");
            string[] nams = m.get_data("select * from " + user + ".btdbn where mabn='" + mabn + "'").Tables[0].Rows[0]["nam"].ToString().Split('+');
            Array.Reverse(nams);
            foreach (var nam in nams)
            {
                if (!String.IsNullOrEmpty(nam))
                {
                    DataSet ds_bnngtr = new DataSet();
                    string sql_ngt = "select to_char(ngayvao,'dd/mm/yyyy hh24:mi') as ngay,mavaovien from " + user + nam + ".v_m38ll where mabn=" + mabn + " and loaiba in (2,3) order by ID DESC";
                    ds_bnngtr = m.get_data(sql_ngt);
                    if (ds_bnngtr != null)
                    {
                        if (ds_bnngtr.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow d in ds_bnngtr.Tables[0].Rows)
                            {
                                DataRow nr = dsdotkham.NewRow();
                                nr["ngay"] = d["ngay"];
                                nr["mavaovien"] = d["mavaovien"];
                                dsdotkham.Rows.Add(nr);
                                
                            }
                        }
                    }

                }
            }
            if (dsdotkham.Rows.Count > 0)
            {
                cbNgayKham.DataSource = dsdotkham;
                cbNgayKham.SelectedIndex = 0;
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            f_Kiemtraso(textBox1, textBox1.Text);
        }


        private void cbNgayKham_SelectedValueChanged(object sender, EventArgs e)
        {
            
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                String mavaovien = cb.SelectedValue.ToString();
                String ngay = cb.Text;
                
                String mmyy = ngay.Substring(3, 2) + ngay.Substring(8,2);
                xxx = mmyy;
                s_mavaovien = mavaovien;
                //MessageBox.Show(mmyy);
                loadData(s_mabn ,mavaovien,mmyy);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            DataSet ds = m.get_data("select a.id as id,b.hoten as hoten from " + user + xxx + ".v_m38ll a inner join mqsoftvonhai.btdbn b on b.mabn=a.mabn where a.mabn=" + s_mabn + " and a.mavaovien='" + s_mavaovien + "' and a.ngayqt is not null");
            
            string id = ds.Tables[0].Rows[0]["id"].ToString();
            string bn = ds.Tables[0].Rows[0]["hoten"].ToString();
            DialogResult result = MessageBox.Show("Đồng ý khôi phục bệnh nhân " + bn, "", MessageBoxButtons.YesNo);
            switch (result)
            {
                case DialogResult.Yes:
                    if (m.get_data("select * from "+ user + "xml" + xxx + ".bhytxml where id=" + id).Tables[0].Rows.Count > 0)
                    {
                        sql = "delete " + user + "xml" + xxx + ".bhytxml where id=" + id;
                        m.execute_data(sql);
                    }
                    if (m.get_data("select * from " + user  + xxx + ".m_xml1 where id=" + id).Tables[0].Rows.Count > 0)
                    {
                        string ma_lk = m.get_data("select ma_lk from " + user + xxx + ".m_xml1 where id="+ id).Tables[0].Rows[0][0].ToString();
                         m.execute_data("delete " + user  + xxx + ".m_xml5 where ma_lk='" + ma_lk + "'");
                        m.execute_data("delete " + user + xxx + ".m_xml4 where ma_lk='" + ma_lk + "'");
                        m.execute_data("delete " + user + xxx + ".m_xml3 where ma_lk='" + ma_lk + "'");
                        m.execute_data("delete " + user + xxx + ".m_xml2 where ma_lk='" + ma_lk + "'");
                        m.execute_data("delete " + user + xxx + ".m_xml1 where ma_lk='" + ma_lk + "'");
                    }
                    sql = "update " + user + xxx + ".v_m38ll set ngayqt='',done=0,gui=0 where id=" + id;
                    bool kq = m.execute_data(sql);
                    if (kq == true)
                    {
                        MessageBox.Show("Khôi phục thành công");
                        loadData(s_mabn,s_mavaovien,xxx);
                    }
                    break;
                case DialogResult.No:
                    break;
                default:
                    break;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void frmNgtrPKBN_Load(object sender, EventArgs e)
        {
            this.ActiveControl = textBox1;
            textBox1.Focus();
            cbNgayKham.DisplayMember = "ngay";
            cbNgayKham.ValueMember = "mavaovien";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text.Trim()))
            {
                MessageBox.Show("Chưa nhập mã bệnh nhân");
                textBox1.Focus();
            }
            else
            {
                f_loadDotKham(textBox1.Text.Trim());
            }
        }

        private void loadData(String mabn, String mavaovien, String mmyy)
        {
            button2.Enabled = false;
            string sql = "select a.mabn,b.hoten,to_char(a.ngay,'dd/mm/yyyy') as ngay ,a.tenkp from " + user + mmyy + ".v_m38ll a inner join "+ user +".btdbn b on a.mabn=b.mabn where a.mabn="+ mabn +" and mavaovien="+ mavaovien + " and ngayqt is not null";
            
            DataSet ds = m.get_data(sql);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                dataGridView1.DataSource = ds.Tables[0];
                button2.Enabled = false;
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
    }
}
