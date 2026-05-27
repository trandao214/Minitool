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
    public partial class frmBothongtinhoadon : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        private string user = "",day="",xxx="",s_mabn="",s_mavaovien="";

        private void button1_Click(object sender, EventArgs e)
        {

            bool bn = f_checkBN(textBox1.Text.Trim());
            if (bn)
            {
                f_getDotDieuTri(textBox1.Text.Trim());
            }
        }

        public frmBothongtinhoadon()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
            
        }

        private void frmBothongtinhoadon_Load(object sender, EventArgs e)
        {
            
            //cbDotDieutri.DataSource = ds_ngaykham;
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
        private bool f_checkBN(String mabn)
        {
            bool r = false;
            DataTable ds_bn = new DataTable();
            ds_bn = m.get_data("select * from "+ user +".btdbn where mabn='"+ mabn +"'").Tables[0];
            if (ds_bn != null && ds_bn.Rows.Count >0)
            {
                r = true;
            }else
            {
                MessageBox.Show("Không tìm thấy bệnh nhân " + mabn, "Thông báo");
            }
            return r;
        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bool bn = f_checkBN(textBox1.Text.Trim());
                if (bn)
                {
                    f_getDotDieuTri(textBox1.Text.Trim());
                }
                
            }
        }

        private void f_getDotDieuTri(String mabn)
        {
            String sql = "select mavaovien,to_char(ngay,'dd/mm/yyyy hh24:mi') as ngay from " + user + ".benhandt where mabn='" + mabn + "' order by ngay ASC";
            DataTable ds_bn = new DataTable();
            ds_bn = m.get_data(sql).Tables[0];
            if(ds_bn != null && ds_bn.Rows.Count > 0)
            {
               // DataTable ds_ngaykham = new DataTable();
               // ds_ngaykham.Columns.Add("mavaovien");
                //ds_ngaykham.Columns.Add("ngay");
                cbDotDieutri.DisplayMember = "ngay";
                cbDotDieutri.ValueMember = "mavaovien";
                cbDotDieutri.DataSource = ds_bn;
                cbDotDieutri.SelectedIndex = 0;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridViewRow dr = dataGridView1.SelectedRows[e.RowIndex];
            string idttrv = dr.Cells["idttrv"].Value.ToString();
            
            if (Convert.ToDecimal(idttrv) > 0)
            {
                button2.Enabled = true;
                button3.Enabled = false;
            }
            else
            {
                button2.Enabled = false;
                string id_ttrvds = f_checkThanhToan(s_mavaovien);
                if (Convert.ToDecimal(id_ttrvds) > 0)
                {
                    button3.Enabled = true;
                }else
                {
                    button3.Enabled = false;
                }
                
            }
        }

        private string f_checkThanhToan(string mavaovien)
        {
            String r = "";
            DataTable nams = new DataTable();
            nams = m.get_data("select * from " + user + ".tables").Tables[0];
            foreach (DataRow dr in nams.Rows)
            {
                string mmyy = dr["mmyy"].ToString();
                DataTable dt_ttrv = new DataTable();
                string sql = "select id from "+ user + mmyy + ".v_ttrvds where mabn= " + s_mabn + " and  mavaovien=" + mavaovien;
                dt_ttrv = m.get_data(sql).Tables[0];
                if (dt_ttrv.Rows.Count > 0)
                {
                    r = dt_ttrv.Rows[0]["id"].ToString();
                }
            }
            return r;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            f_Kiemtraso(textBox1, textBox1.Text);
        }

        private void cbDotDieutri_SelectedValueChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox) sender;
            if (cb.SelectedValue != null)
            {
                String mavaovien = cb.SelectedValue.ToString();
                LoadData(mavaovien);
            }
            
        }

        private void LoadData(String mavaovien)
        {
            button2.Enabled = false;
            button3.Enabled = false;
            day = cbDotDieutri.Text.Substring(0, 2);
            xxx = cbDotDieutri.Text.Substring(3, 2) + cbDotDieutri.Text.Substring(8, 2);
            s_mabn = textBox1.Text.Trim();
            s_mavaovien = mavaovien;
            DataTable ds_bn = new DataTable();
            ds_bn.Columns.Add("mabn");
            ds_bn.Columns.Add("hoten");
            ds_bn.Columns.Add("tenkp");
            ds_bn.Columns.Add("ngayvv");
            ds_bn.Columns.Add("ngayrv");
            ds_bn.Columns.Add("trangthai");
            ds_bn.Columns.Add("idttrv");
            ds_bn.Columns.Add("maql");
            ds_bn.Columns.Add("makp");
            ds_bn.Columns.Add("ngayud");
            if (!string.IsNullOrEmpty(s_mabn))
            {
                DataTable ds_nam = new DataTable();
                ds_nam = m.get_data("select * from "+ user +".tables").Tables[0];
                foreach (DataRow r in ds_nam.Rows)
                {
                    
                    string mmyy = r["mmyy"].ToString();
                    DataTable dt_ttbn = new DataTable();
                    dt_ttbn = m.get_data("select * from "+ user + mmyy +".v_thvpll where mavaovien="+ mavaovien).Tables[0];
                    if(dt_ttbn.Rows.Count > 0)
                    {
                        string sql = "select a.mabn,b.hoten,c.tenkp as tenkp, to_char(a.ngayvao,'dd/mm/yyyy') as ngayvv,to_char(a.ngayra,'dd/mm/yyyy') as ngayrv ,(case when a.idttrv > 0 then 'Đã thanh toán' else 'Chưa thanh toán' end) as trangthai,a.idttrv as idttrv,a.maql as maql,a.makp as makp,to_char(a.ngayud,'MMyy') as ngayud from " + user + mmyy + ".v_thvpll a inner join " + user + ".btdbn b on a.mabn=b.mabn inner join " + user + ".btdkp_bv c on a.makp = c.makp where a.mabn= " + s_mabn + " and  mavaovien="+mavaovien;

                        DataTable r1 = m.get_data(sql).Tables[0];
                        DataRow new_r = ds_bn.NewRow();
                        new_r["mabn"]= r1.Rows[0]["mabn"];
                        new_r["hoten"] = r1.Rows[0]["hoten"];
                        new_r["tenkp"] = r1.Rows[0]["tenkp"];
                        new_r["ngayvv"] = r1.Rows[0]["ngayvv"];
                        new_r["ngayrv"] = r1.Rows[0]["ngayrv"];
                        new_r["trangthai"] = r1.Rows[0]["trangthai"];
                        new_r["idttrv"] = r1.Rows[0]["idttrv"];
                        new_r["maql"] = r1.Rows[0]["maql"];
                        new_r["makp"] = r1.Rows[0]["makp"];
                        new_r["ngayud"] = r1.Rows[0]["ngayud"];
                        ds_bn.Rows.Add(new_r);
                        
                    }
                }
                dataGridView1.DataSource = ds_bn;

                
            }
            else
            {
                MessageBox.Show("Chưa nhập mã bệnh nhân");
                return;
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            DataGridViewRow row = dataGridView1.Rows[index];
            string idttrv = row.Cells["idttrv"].Value.ToString();
            string maql = row.Cells["maql"].Value.ToString();
            string ngayvv = row.Cells["ngayvv"].Value.ToString();
            string ngayrv = row.Cells["ngayrv"].Value.ToString();
            string mmyy = row.Cells["ngayud"].Value.ToString();
            string thangvv = ngayvv.Replace("/", "").Substring(2, 2) + ngayvv.Replace("/", "").Substring(6);
            string thangrv = ngayrv.Replace("/", "").Substring(2, 2) + ngayrv.Replace("/", "").Substring(6);
            if (!String.IsNullOrEmpty(idttrv))
            {
                try
                {
                    bool done = m.execute_data("update " + user + mmyy + ".v_thvpll set idttrv=0,done=0 where idttrv=" + idttrv);
                    if (done)
                    {
                        if (thangvv == thangrv)
                        {
                            if (m.get_data("select * from " + user + xxx + ".v_chidinh where idttrv=" + idttrv).Tables[0].Rows.Count > 0)
                            {
                                m.execute_data("update " + user + xxx + ".v_chidinh set paid=0,idttrv=0 where idttrv=" + idttrv);
                            }
                            if (m.get_data("select * from " + user + xxx + ".d_tienthuoc where idttrv=" + idttrv).Tables[0].Rows.Count > 0)
                            {
                                m.execute_data("update " + user + xxx + ".d_tienthuoc set done=0,idttrv=0 where idttrv=" + idttrv);
                            }
                            if (m.get_data("select * from " + user + xxx + ".v_tamung where idttrv=" + idttrv).Tables[0].Rows.Count > 0)
                            {
                                m.execute_data("update " + user + xxx + ".v_tamung set done=0,idttrv=0 where idttrv=" + idttrv);
                            }
                        }
                        else
                        {
                            if (m.get_data("select * from " + user + thangvv + ".v_chidinh where idttrv=" + idttrv).Tables[0].Rows.Count > 0)
                            {
                                m.execute_data("update " + user + thangvv + ".v_chidinh set paid=0,idttrv=0 where idttrv=" + idttrv);
                            }
                            if (m.get_data("select * from " + user + thangrv + ".v_chidinh where idttrv=" + idttrv).Tables[0].Rows.Count > 0)
                            {
                                m.execute_data("update " + user + thangrv + ".v_chidinh set paid=0,idttrv=0 where idttrv=" + idttrv);
                            }
                            if (m.get_data("select * from " + user + thangvv + ".d_tienthuoc where idttrv=" + idttrv).Tables[0].Rows.Count > 0)
                            {
                                m.execute_data("update " + user + thangvv + ".d_tienthuoc set done=0,idttrv=0 where idttrv=" + idttrv);
                            }
                            if (m.get_data("select * from " + user + thangrv + ".d_tienthuoc where idttrv=" + idttrv).Tables[0].Rows.Count > 0)
                            {
                                m.execute_data("update " + user + thangrv + ".d_tienthuoc set done=0,idttrv=0 where idttrv=" + idttrv);
                            }
                            if (m.get_data("select * from " + user + thangvv + ".v_tamung where idttrv=" + idttrv).Tables[0].Rows.Count > 0)
                            {
                                m.execute_data("update " + user + thangvv + ".v_tamung set done=0,idttrv=0 where idttrv=" + idttrv);
                            }
                        }

                        if (m.get_data("select * from " + user + mmyy + ".v_m38ll where mabn=" + s_mabn + " and idttrv=" + idttrv + " and ngayqt is not null").Tables[0].Rows.Count > 0)
                        {
                            m.execute_data("delete " + user + "xml" + mmyy + ".bhytxml where id in (select id from " + user + xxx + ".v_m38ll where mabn=" + s_mabn + " and idttrv=" + idttrv + ")");
                            if (m.get_data("select * from " + user + mmyy + ".m_xml1 where mabn=" + s_mabn + " and loaiba=1 and to_char(ngayra,'dd')='" + day + "'").Tables[0].Rows.Count > 0)
                            {
                                string ma_lk = m.get_data("select ma_lk from " + user + mmyy + ".m_xml1 where mabn=" + s_mabn + " and loaiba=1 and to_char(ngayra,'dd')='" + day + "'").Tables[0].Rows[0][0].ToString();
                                m.execute_data("delete " + user + mmyy + ".m_xml5 where ma_lk='" + ma_lk + "'");
                                m.execute_data("delete " + user + mmyy + ".m_xml4 where ma_lk='" + ma_lk + "'");
                                m.execute_data("delete " + user + mmyy + ".m_xml3 where ma_lk='" + ma_lk + "'");
                                m.execute_data("delete " + user + mmyy + ".m_xml2 where ma_lk='" + ma_lk + "'");
                                m.execute_data("delete " + user + mmyy + ".m_xml1 where ma_lk='" + ma_lk + "'");
                            }
                            m.execute_data("update " + user + mmyy + ".v_m38ll set ngayqt='',done=0,gui=0 where mabn=" + s_mabn + " and idttrv=" + idttrv + " and ngayqt is not null");
                           
                        }
                        MessageBox.Show("Bỏ thông tin hóa đơn thành công");
                        LoadData(s_mavaovien);
                    }
                }catch(Exception a)                {
                    MessageBox.Show("Bỏ thông tin hóa đơn không thành công");
                }
                    
                    
                    
                
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            DataGridViewRow row = dataGridView1.Rows[index];
            string maql = row.Cells["maql"].Value.ToString();
            string ngayvv = row.Cells["ngayvv"].Value.ToString();
            string ngayrv = row.Cells["ngayrv"].Value.ToString();
            string mmyy = row.Cells["ngayud"].Value.ToString();
            string thangvv = ngayvv.Replace("/", "").Substring(2, 2) + ngayvv.Replace("/", "").Substring(6);
            string thangrv = ngayrv.Replace("/", "").Substring(2, 2) + ngayrv.Replace("/", "").Substring(6);
            string sql = "select id from " + user + mmyy + ".v_ttrvds where mabn=" + s_mabn + " and loai=3 and to_char(ngayra,'dd/mm/yyyy')='" + ngayrv + "' and mavaovien="+s_mavaovien;
            if (m.get_data(sql).Tables[0].Rows.Count > 0)
            {
                string idttrv = m.get_data(sql).Tables[0].Rows[0][0].ToString();
                try
                {
                    DataTable thvp = m.get_data("select * from " + user + mmyy + ".v_thvpll  where mabn = " + s_mabn + " and to_char(ngayra,'dd/mm/yyyy')='" + ngayrv + "' and maql=" + maql).Tables[0];
                    if (thvp.Rows.Count > 0)
                    {
                        bool done = m.execute_data("update " + user + mmyy + ".v_thvpll set idttrv=" + idttrv + ",done= 1 where mabn = " + s_mabn + " and to_char(ngayra,'dd/mm/yyyy')='" + ngayrv + "' and maql=" + maql);
                        if (done)
                        {
                            m.execute_data("update " + user + mmyy + ".v_thvpct set idttrv=" + idttrv + ",done= 1 where id = " + thvp.Rows[0]["id"].ToString());
                            if (thangvv == thangrv)
                            {
                                if (m.get_data("select * from " + user + xxx + ".v_chidinh where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)").Tables[0].Rows.Count > 0)
                                {
                                    m.execute_data("update " + user + xxx + ".v_chidinh set paid=1,idttrv=" + idttrv + " where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)");
                                }
                                if (m.get_data("select * from " + user + xxx + ".d_tienthuoc where where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)").Tables[0].Rows.Count > 0)
                                {
                                    m.execute_data("update " + user + xxx + ".d_tienthuoc set done=1,idttrv=" + idttrv + " where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)");
                                }
                                if (m.get_data("select * from " + user + xxx + ".v_tamung where where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql).Tables[0].Rows.Count > 0)
                                {
                                    m.execute_data("update " + user + xxx + ".v_tamung set done=1,idttrv=" + idttrv + " where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql);
                                }
                            }
                            else
                            {
                                if (m.get_data("select * from " + user + thangvv + ".v_chidinh where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)").Tables[0].Rows.Count > 0)
                                {
                                    m.execute_data("update " + user + thangvv + ".v_chidinh set paid=1,idttrv=" + idttrv + " where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)");
                                }
                                if (m.get_data("select * from " + user + thangrv + ".v_chidinh where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)").Tables[0].Rows.Count > 0)
                                {
                                    m.execute_data("update " + user + thangrv + ".v_chidinh set paid=1,idttrv=" + idttrv + " where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)");
                                }
                                if (m.get_data("select * from " + user + thangvv + ".d_tienthuoc where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)").Tables[0].Rows.Count > 0)
                                {
                                    m.execute_data("update " + user + thangvv + ".d_tienthuoc set done=1,idttrv=" + idttrv + " where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)");
                                }
                                if (m.get_data("select * from " + user + thangrv + ".d_tienthuoc where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)").Tables[0].Rows.Count > 0)
                                {
                                    m.execute_data("update " + user + thangrv + ".d_tienthuoc set done=1,idttrv=" + idttrv + " where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql + " and madoituong in (1,2)");
                                }
                                if (m.get_data("select * from " + user + thangvv + ".v_tamung where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql).Tables[0].Rows.Count > 0)
                                {
                                    m.execute_data("update " + user + thangvv + ".v_tamung set done=1,idttrv=" + idttrv + " where idttrv= 0 and mabn=" + s_mabn + " and maql=" + maql);
                                }
                            }
                        }
                    }
                    MessageBox.Show("Khôi phục thành công");

                    //button2.Enabled = true;
                    //button3.Enabled = false;
                    LoadData(s_mavaovien);
                }
                catch(Exception b)
                {
                    MessageBox.Show("Khôi phục không thành công");
                }
                               
                
            }
        }
    }
}
