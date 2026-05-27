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
using System.Data.OleDb;
using System.Collections;
using System.IO;
using System.Threading;
using LibUtility;
using System.Xml.Serialization;
using System.Net;

namespace MiniTool
{
    public partial class frmCapNhatICDVM38 : Office2007Form
    {
        private static LibHIS.AccessData m;
        private string user = "",xxx="";
        //private DataTable dtct = new DataTable();
        //private DataTable dtkq = new DataTable();
        private DataTable dt, dtTmp;
        public frmCapNhatICDVM38()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmCapNhatICDVM38_Load(object sender, EventArgs e)
        {
           
        }

        private void f_check()
        {
            
        }

        private void cbThang_SelectedValueChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                string value = cb.SelectedValue.ToString();
                xxx = user + value;
                f_check();
            }
            
        }
        private OleDbConnection ReturnConnection(string fileName)
        {
            return new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;" +
                "Data Source=" + fileName + ";" +
                " Jet OLEDB:Engine Type=5;Extended Properties=\"Excel 8.0;\"");
        }
        private void btnPath_Click(object sender, EventArgs e)
        {
            string sDir = System.Environment.CurrentDirectory.ToString();
            OpenFileDialog of = new OpenFileDialog();
            of.Filter = "*.XLSX|*.*";
            of.ShowDialog();
            path.Text = of.FileName.ToString();
            System.Environment.CurrentDirectory = sDir;
            if (path.Text != "") cbSheet.DataSource = LoadSchemaFromFile(path.Text);
        }

        private string[] LoadSchemaFromFile(string fileName)
        {
            string[] SheetNames = null;
            OleDbConnection conn = this.ReturnConnection(fileName);
            try
            {
                conn.Open();

                DataTable SchemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null });
                if (SchemaTable.Rows.Count > 0)
                {
                    SheetNames = new string[SchemaTable.Rows.Count];
                    int i = 0;
                    foreach (DataRow TmpRow in SchemaTable.Rows)
                    {
                        SheetNames[i] = TmpRow["TABLE_NAME"].ToString();
                        i++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);


            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose();
                }
            }
            return SheetNames;
        }
        #region
        private OleDbConnection ReturnConnection_2003(string fileName)
        {
            try
            {
                return new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;" +
               "Data Source=" + fileName + ";" +
               " Jet OLEDB:Engine Type=5;Extended Properties=\"Excel 8.0;\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return null;
            }

        }
        #endregion
        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            bool done = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                done = f_updm38ct(row.Cells[txtMabn.Text].Value.ToString(), row.Cells[txtNgayrv.Text].Value.ToString());
                done = f_updm38kq(row.Cells[txtMabn.Text].Value.ToString(), row.Cells[txtNgayrv.Text].Value.ToString());
            }
               


                if (done)
            {
                MessageBox.Show("Cập nhật thành công");
            }
        }

        private bool f_updm38ct(string mabn, string ngayrv)
        {
            bool done = false;
            string xxx = ngayrv.Substring(4, 2)+ ngayrv.Substring(2, 2);
            string ngayra = ngayrv.Substring(6, 2) + "/" + ngayrv.Substring(4, 2) + "/" + ngayrv.Substring(0, 4) + " " + ngayrv.Substring(8, 2) + ":" + ngayrv.Substring(10, 2);
            //MessageBox.Show(xxx);
            DataTable dtct_thuoc = new DataTable();
            DataTable dtct_chidinh = new DataTable();
            //MessageBox.Show("select a.id, b.maicd, a.mavp, a.idct from "+ user + xxx +".v_m38ct a inner join " + user + xxx + ".d_thuocbhytll b on b.id = a.idct where a.id in (select c.id from " + user + xxx + ".v_m38ll c where c.mabn=" + mabn +" and to_char(c.ngayra,'dd/mm/yyyy hh24:mi')='"+ ngayra + "') and a.maicd <> b.maicd");
            dtct_thuoc = m.get_data("select a.id, b.maicd, a.mavp, a.idct from "+ user + xxx +".v_m38ct a inner join " + user + xxx + ".d_thuocbhytll b on a.idct=b.id  where a.id in (select c.id from " + user + xxx + ".v_m38ll c where c.mabn=" + mabn +" and to_char(c.ngayra,'dd/mm/yyyy hh24:mi')='"+ ngayra + "') and a.maicd <> b.maicd").Tables[0];
            dtct_chidinh = m.get_data("select a.id, b.maicd, a.mavp, a.idct from " + user + xxx + ".v_m38ct a inner join " + user + xxx + ".v_chidinh b on a.idct=b.id where a.id in (select c.id from " + user + xxx + ".v_m38ll c where c.mabn=" + mabn + " and to_char(c.ngayra,'dd/mm/yyyy hh24:mi')='" + ngayra + "') and a.maicd <> b.maicd").Tables[0];
            if (dtct_thuoc.Rows.Count > 0)
            {
                foreach (DataRow r in dtct_thuoc.Rows)
                {
                    done = m.execute_data("update " + user + xxx + ".v_m38ct set maicd = '"+ r["maicd"].ToString() +"' where id="+ r["id"].ToString() +" and mavp="+ r["mavp"].ToString() +" and idct="+ r["idct"].ToString());
                }
            }
            if (dtct_chidinh.Rows.Count > 0)
            {
                foreach (DataRow c in dtct_chidinh.Rows)
                {
                    done = m.execute_data("update " + user + xxx + ".v_m38ct set maicd = '" + c["maicd"].ToString() + "' where id=" + c["id"].ToString() + " and mavp=" + c["mavp"].ToString() + " and idct=" + c["idct"].ToString());
                }
            }

            return done;
        }

        private bool f_updm38kq(string mabn, string ngayrv)
        {
            bool done = false;
            string xxx = ngayrv.Substring(4, 2) + ngayrv.Substring(2, 2);
            string ngayra = ngayrv.Substring(6, 2) + "/" + ngayrv.Substring(4, 2) + "/" + ngayrv.Substring(0, 4) + " " + ngayrv.Substring(8, 2) + ":" + ngayrv.Substring(10, 2);
            
            DataTable dtct_m38ct = new DataTable();

            dtct_m38ct = m.get_data("select a.id, b.maicd, a.stt,a.mavp from mqsoftcuchi0324.v_m38kq a inner join mqsoftcuchi0324.v_m38ct b on a.id=b.id where a.id in (select id from mqsoftcuchi0324.v_m38ll where mabn="+ mabn +" and to_char(ngayra,'dd/mm/yyyy hh24:mi')='"+ ngayra +"') and a.maicd <> b.maicd and a.mavp = b.mavp").Tables[0];


            if (dtct_m38ct.Rows.Count > 0)
            {
                foreach (DataRow c in dtct_m38ct.Rows)
                {

                    //MessageBox.Show("update " + user + xxx + ".v_m38kq set maicd = '" + c["maicd"].ToString() + "' where id=" + c["id"].ToString() + " and mavp=" + c["mavp"].ToString() + " and stt=" + c["stt"].ToString());
                    done = m.execute_data("update " + user + xxx + ".v_m38kq set maicd = '" + c["maicd"].ToString() + "' where id=" + c["id"].ToString() + " and mavp=" + c["mavp"].ToString() + " and stt=" + c["stt"].ToString());
                }
            }

            return done;
        }
        private void btnXem_Click(object sender, EventArgs e)
        {
            if (path.Text.Trim() == "")
            {
                MessageBox.Show("Chọn file import", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            dt = get_excel(path.Text).Tables[0];
            try
            {
                if (dataGridView1.DataSource != null)
                    dataGridView1.Columns.Clear();
            }
            catch { }

            dataGridView1.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                btnCapnhat.Enabled = true;
            }else
            {
                btnCapnhat.Enabled = false;
            }
        }

        private DataSet get_excel(string fileName)
        {
            try
            {
                OleDbConnection con = this.ReturnConnection_2003(fileName);
                con.Open();
                OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + cbSheet.Text + "]", con);
                OleDbDataAdapter dest = new OleDbDataAdapter();
                dest.SelectCommand = cmd;
                DataSet ds = new DataSet();
                dest.Fill(ds);
                cmd.Dispose();
                con.Close();
                return ds;
            }
            catch { return null; }

        }
    }
}
