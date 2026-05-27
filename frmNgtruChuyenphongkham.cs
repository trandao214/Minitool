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
    public partial class frmNgtruChuyenphongkham : Office2007Form
    {

        string   user = "", xxx = "", day = DateTime.Now.ToString("dd"), s_mabn="",s_mavaovien="";
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        public frmNgtruChuyenphongkham()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmNgtruChuyenphongkham_Load(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            ComboBox combo = e.Control as ComboBox;
            combo.SelectedIndexChanged -= new EventHandler(ComboBox_SelectedIndexChanged);
            combo.SelectedIndexChanged += new EventHandler(ComboBox_SelectedIndexChanged);
        }
        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

                ComboBox cb = (ComboBox)sender;
                if (cb != null && cb.SelectedValue != null)
                {
                    string name = dataGridView1.Columns[dataGridView1.CurrentCell.RowIndex].Name.ToString().ToLower();
                    string _pkcu = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells["makp"].Value.ToString();
                    string _pk = cb.SelectedValue.ToString();
                    if (_pk != _pkcu && !String.IsNullOrEmpty(_pk))
                    {
                        button2.Enabled = true;
                    }
                }
            }
            catch { }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                cbNgay.Items.Clear();
                string mabn = textBox1.Text.Trim();
                string s_day = DateTime.Now.ToString("dd/MM/yyyy");
                string s_xxx = DateTime.Now.ToString("MMyy");
                bool bn = f_kiemtrabn(mabn);
                if (bn)
                {
                    String sql_tiepdon = "select to_char(ngay,'dd/mm/yyyy') as ngay from " + user + s_xxx + ".tiepdon where mabn=" + mabn + " and to_char(ngay,'dd/mm/yyyy')='" + s_day + "'";
                    DataTable dt_tiepdon = new DataTable();
                    dt_tiepdon = m.get_data(sql_tiepdon).Tables[0];
                    if (dt_tiepdon != null && dt_tiepdon.Rows.Count > 0)
                    {
                        cbNgay.Items.Add(dt_tiepdon.Rows[0]["ngay"]);

                    }

                    if (cbNgay.Items.Count > 0)
                    {
                        cbNgay.SelectedIndex = 0;
                    }
                }
                else
                {
                    MessageBox.Show("Mã bệnh nhân không đúng");
                }
                //LoadData();


            }
        }

        private void LoadData()
        {
            button2.Enabled = false;
            s_mabn = textBox1.Text.Trim();
            
            day = cbNgay.Text.Substring(0,2);
            xxx = cbNgay.Text.Substring(3, 2)+cbNgay.Text.Substring(8,2);
            if (!String.IsNullOrEmpty(s_mabn))
            {
                
                string sql_bn = "select maql from " + user + xxx + ".tiepdon where mabn=" + s_mabn + " and to_char(ngay,'dd')='" + day +"'";
               
                if (m.get_data(sql_bn).Tables[0].Rows.Count > 0)
                {
                    string sql = "select b.hoten as hoten,a.makp as makp,a.mavaovien as mavaovien, to_char(ngay,'dd/mm/yyyy hh24:mi') as ngay from " + user + xxx + ".tiepdon a inner join " + user + ".btdbn b on a.mabn = b.mabn where a.mabn=" + s_mabn + " and to_char(a.ngay,'dd')='" + day +"'";
                    
                    DataSet ds = m.get_data(sql);
                    s_mavaovien = ds.Tables[0].Rows[0]["mavaovien"].ToString();
                    string sql1 = "select makp as id,tenkp as ten from " + user + ".btdkp_bv where loai=1 and mavp not in (1861) ";
                    DataSet ds1 = m.get_data(sql1);
                    dataGridView1.DataSource = ds.Tables[0];
                    tenpk.DataSource = ds1.Tables[0];
                    tenpk.DisplayMember = "ten";
                    tenpk.ValueMember = "id";
                    
                    foreach(DataGridViewRow r in dataGridView1.Rows)
                    {
                        dataGridView1.Rows[r.Index].Cells["tenpk"].Value = r.Cells["makp"].Value.ToString();
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy bệnh nhân");
                }

            }
            else
            {
                MessageBox.Show("Nhập mã bệnh nhân");
                textBox1.Focus();
            }

        }

        private void cbNgay_SelectedValueChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string s_day = DateTime.Now.ToString("dd/MM/yyyy");
            string s_xxx = DateTime.Now.ToString("MMyy");
            cbNgay.Items.Clear();
            string mabn = textBox1.Text.Trim();
            bool bn = f_kiemtrabn(mabn);
            if (bn)
            {
                String sql_tiepdon = "select to_char(ngay,'dd/mm/yyyy') as ngay from " + user + s_xxx + ".tiepdon where mabn=" + mabn + " and to_char(ngay,'dd/mm/yyyy')='" + s_day + "'";
                DataTable dt_tiepdon = new DataTable();
                dt_tiepdon = m.get_data(sql_tiepdon).Tables[0];
                if (dt_tiepdon != null && dt_tiepdon.Rows.Count > 0)
                {
                        cbNgay.Items.Add(dt_tiepdon.Rows[0]["ngay"]);
                    
                }
               
                if (cbNgay.Items.Count > 0)
                {
                    cbNgay.SelectedIndex = 0;
                }
            }
            else
            {
                MessageBox.Show("Mã bệnh nhân không đúng");
            }
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            DataGridViewRow row = dataGridView1.Rows[index];
            string hoten = row.Cells["hoten"].Value.ToString();
            string makp_cu = row.Cells["makp"].Value.ToString();
            string mavaovien = row.Cells["mavaovien"].Value.ToString();
            string makp_moi = row.Cells["tenpk"].Value.ToString();
            if (!string.IsNullOrEmpty(makp_moi))
            {
                String maql = f_checkBNPK(s_mavaovien);
                if (maql.Trim().Length > 0)
                {
                    string sql_inchiphi = "select * from " + user + xxx + ".inchiphipk  where mabn =" + s_mabn + " and to_char(ngay,'dd')='" + day + "' and makp='" + makp_cu + "'";

                    if (m.get_data(sql_inchiphi).Tables[0].Rows.Count > 0)
                    {
                        MessageBox.Show("Bệnh nhân đã kết thúc khám");
                    }
                    else
                    {

                        string sql_xutri = "select * from " + user + xxx + ".xutrikbct where maql=" + maql + " and xutri in ('05,','02,')";
                        DataSet ds_xutri = m.get_data(sql_xutri);


                        if (ds_xutri == null || ds_xutri.Tables[0].Rows.Count == 0)
                        {

                            f_updatepk(s_mabn, hoten, mavaovien, day, makp_cu, makp_moi);


                        }
                        else
                        {
                            DialogResult result = MessageBox.Show("Bệnh nhân đã nhập khoa, có đồng ý chuyển không?", "", MessageBoxButtons.YesNo);
                            switch (result)
                            {
                                case DialogResult.Yes:
                                    f_updatepk(s_mabn, hoten, mavaovien, day, makp_cu, makp_moi);
                                    break;
                                case DialogResult.No:
                                    break;
                                default:
                                    break;
                            }
                        }



                    }
                }
                else
                {
                    f_updatepk(s_mabn, hoten, mavaovien, day, makp_cu, makp_moi);
                    
                }

                
                

            }
            else
            {
                MessageBox.Show("Chưa chọn phòng khám cần chuyển");
            }
        }

        private void f_updatepk( string mabn, string hoten, string mavaovien, string ngay, string pkcu,string pkmoi)
        {
            
            string tenpk_moi = m.get_data("select tenkp from " + user + ".btdkp_bv where makp='" + pkmoi + "'").Tables[0].Rows[0][0].ToString();
            bool done = false;
            DialogResult result = MessageBox.Show("Chuyển bệnh nhân " + hoten + " sang " + tenpk_moi, "", MessageBoxButtons.YesNo);

            switch (result)
            {
                case DialogResult.Yes:
                    string sql_congkhamcu = "select mavp from " + user + ".btdkp_bv where makp='" + pkcu + "'";
                    string sql_congkhammoi = "select mavp from " + user + ".btdkp_bv where makp='" + pkmoi + "'";
                    
                    string congkhamcu = m.get_data(sql_congkhamcu).Tables[0].Rows[0][0].ToString();
                    string congkhammoi = m.get_data(sql_congkhammoi).Tables[0].Rows[0][0].ToString();
                    String bn_pk = f_checkBNPK(mavaovien);
                    done = m.execute_data("update " + user + xxx + ".tiepdon set makp='" + pkmoi + "' where makp='" + pkcu + "' and to_char(ngay,'dd')='" + ngay + "' and mavaovien=" + mavaovien + " and mabn=" + mabn);
                    if(bn_pk.Trim().Length > 0)
                    {
                        done = m.execute_data("update " + user + xxx + ".benhanpk set makp='" + pkmoi + "' where makp='" + pkcu + "' and to_char(ngay,'dd')='" + ngay + "' and mavaovien=" + mavaovien + " and mabn=" + mabn);
                    }
                    
                    if (m.get_data("select * from " + user + xxx + ".v_chidinh where makp='" + pkcu + "' and to_char(ngay,'dd')='" + ngay + "' and mabn = " + mabn).Tables[0].Rows.Count > 0)
                    {
                        done = m.execute_data("update " + user + xxx + ".v_chidinh set makp='" + pkmoi + "' where makp='" + pkcu + "' and to_char(ngay,'dd')='" + ngay + "' and mabn = " + s_mabn);
                    }
                    if (m.get_data("select * from " + user + xxx + ".v_chidinh where makp='" + pkmoi + "' and to_char(ngay,'dd')='" + ngay + "' and mabn = " + mabn + " and mavp=" + congkhamcu).Tables[0].Rows.Count > 0)
                    {
                        done = m.execute_data("update " + user + xxx + ".v_chidinh set mavp='" + congkhammoi + "' where makp='" + pkmoi + "' and to_char(ngay,'dd')='" + ngay + "' and mabn = " + s_mabn + " and mavp=" + congkhamcu);
                    }
                    if (done)
                    {
                        MessageBox.Show("Chuyển phòng khám thành công");
                        LoadData();
                    }
                    break;
                case DialogResult.No:
                    break;
                default:
                    break;
            }
        }

        private String f_checkBNPK(String mavaovien)
        {
            String maql = "";
            String sql_bn = "select * from " + user + xxx + ".benhanpk where mavaovien=" + mavaovien;
            DataSet ds_bn = m.get_data(sql_bn);
            if(ds_bn != null && ds_bn.Tables[0].Rows.Count > 0)
            {
                maql = ds_bn.Tables[0].Rows[0]["maql"].ToString();

            }
            return maql;
        }

        private bool f_kiemtrabn(String mabn)
        {
            bool result = false;
            string sql = "select * from " + user + ".btdbn where mabn='" + mabn + "'";
            DataTable dt = new DataTable();
            dt = m.get_data(sql).Tables[0];
            if (dt != null && dt.Rows.Count > 0)
            {
                result = true;
            }
            return result;
        }
    }
}
