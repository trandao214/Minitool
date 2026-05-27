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
using System.Globalization;
namespace MiniTool
{
    public partial class frmMapDiaChi : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private string user = "",matinh_dm="",mahuyen_dm="",maxa_dm="", matinh_bv = "", mahuyen_bv = "", maxa_bv = "";
        public frmMapDiaChi()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmMapDiaChi_Load(object sender, EventArgs e)
        {
            DataSet dmtinh = f_loadDM130_tinh();
            cbdmTinh.DisplayMember = "tentt";
            cbdmTinh.ValueMember = "matt";
            cbdmTinh.DataSource = dmtinh.Tables[0];
            cbdmTinh.SelectedIndex = 0;

            DataSet dmbvtinh = f_loadDMbv_tinh();
            cbbvTinh.DisplayMember = "tentinh";
            cbbvTinh.ValueMember = "matinh";
            cbbvTinh.DataSource = dmbvtinh.Tables[0];
            cbbvTinh.SelectedIndex = 0;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private DataSet f_loadDM130_tinh()
        {

            DataSet ds = new DataSet();
            string slq = "select distinct(matt),tentt from " + user + ".tinhquanxa";
            ds = m.get_data(slq);
            return ds;
        }
        private DataSet f_loadDM130_huyen(string matinh)
        {

            DataSet ds = new DataSet();
            string slq = "select distinct(maquan),tenquan from " + user + ".tinhquanxa where matt = "+ matinh;
            ds = m.get_data(slq);
            return ds;
        }
        private DataSet f_loadDM130_xa(string matinh,string mahuyen)
        {

            DataSet ds = new DataSet();
            string slq = "select distinct(maphuongxa),xa from " + user + ".tinhquanxa where matt = " + matinh +" and maquan="+ mahuyen;
            ds = m.get_data(slq);
            return ds;
        }

        private DataSet f_loadDMbv_tinh()
        {

            DataSet ds = new DataSet();
            string slq = "select matt as matinh,tentt as tentinh from " + user + ".btdtt";
            ds = m.get_data(slq);
            return ds;
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            f_updat_tinh();
            f_updat_huyen();
            f_updat_xa();

        }

        private void f_updat_tinh()
        {
            bool t = f_check_ma(matinh_bv, "tinh");
            if (!t)
            {
                m.execute_data("update "+ user +".btdtt set matt_yk='"+ matinh_dm +"' where matt='"+ matinh_bv +"'");
            }
        }

        private void f_updat_huyen()
        {
            bool t = f_check_ma(mahuyen_bv, "huyen");
            if (!t)
            {
                m.execute_data("update " + user + ".btdquan set maqu_yk='" + mahuyen_dm + "' where maqu='" + mahuyen_bv + "'");
            }
        }

        private void f_updat_xa()
        {
            bool t = f_check_ma(maxa_bv, "xa");
            if (!t)
            {
               m.execute_data("update " + user + ".btdpxa set maphuongxa_yk='" + maxa_dm + "' where maphuongxa='" + maxa_bv + "'");
            }
        }

        private bool f_check_ma( string ma, string donvi)
        {
            bool res = false;
            string sqlma = "";
            DataSet ds_ma = new DataSet();
            switch (donvi)
            {
                case "tinh":
                    sqlma = "select matt_yk from " + user + ".btdtt where matt ='" + ma + "'";
                    ds_ma = m.get_data(sqlma);
                    if (ds_ma !=null && ds_ma.Tables[0].Rows.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(ds_ma.Tables[0].Rows[0]["matt_yk"].ToString()))
                        {
                            res = true;
                        }
                    }
                    break;
                case "huyen":
                     sqlma = "select maqu_yk from " + user + ".btdquan where maqu ='" + ma + "'";
                    ds_ma = m.get_data(sqlma);
                    if (ds_ma != null && ds_ma.Tables[0].Rows.Count > 0 )
                    {
                        if (!string.IsNullOrEmpty(ds_ma.Tables[0].Rows[0]["maqu_yk"].ToString()))
                        {
                            res = true;
                        }
                    }
                    break;
                default:
                    sqlma = "select maphuongxa_yk from " + user + ".btdpxa where maphuongxa ='" + ma + "'";
                    
                    ds_ma = m.get_data(sqlma);
                    if (ds_ma != null && ds_ma.Tables[0].Rows.Count > 0 )
                    {
                        if (!string.IsNullOrEmpty(ds_ma.Tables[0].Rows[0]["maphuongxa_yk"].ToString()))
                        {
                            res = true;
                        }
                        
                    }
                    break;
            }



            return res;
        }

        private void cbbvXa_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                maxa_bv = cb.SelectedValue.ToString();
              
                bool r = f_check_ma(maxa_bv,"xa");
                if (!r)
                {
                    btnCapnhat.Enabled = true;
                }
            }
        }

        private void cbdmXa_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                maxa_dm = cb.SelectedValue.ToString();
            }
        }

        private DataSet f_loadDMbv_huyen(string matinh)
        {

            DataSet ds = new DataSet();
            string slq = "select maqu as mahuyen,tenquan as tenhuyen from " + user + ".btdquan where matt = '" + matinh +"'";
            ds = m.get_data(slq);
            return ds;
        }


        private void cbbvHuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                mahuyen_bv = cb.SelectedValue.ToString();
                DataSet ds_xa = f_loadDMbv_xa( mahuyen_bv);
                if (ds_xa != null && ds_xa.Tables[0].Rows.Count > 0)
                {
                    cbbvXa.DisplayMember = "tenxa";
                    cbbvXa.ValueMember = "maxa";
                    cbbvXa.DataSource = ds_xa.Tables[0];
                    cbbvXa.SelectedIndex = 0;
                }
            }
        }

        private DataSet f_loadDMbv_xa(string mahuyen)
        {

            DataSet ds = new DataSet();
            string slq = "select maphuongxa as maxa,tenpxa as tenxa from " + user + ".btdpxa where  maqu='" + mahuyen +"'";
            ds = m.get_data(slq);
            return ds;
        }
        private void cbdmTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                matinh_dm = cb.SelectedValue.ToString();
                DataSet ds_huyen = f_loadDM130_huyen(matinh_dm);
                cbdmHuyen.DisplayMember = "tenquan";
                cbdmHuyen.ValueMember = "maquan";
                cbdmHuyen.DataSource = ds_huyen.Tables[0];
                cbdmHuyen.SelectedIndex = 0;
            }
            
        }

        private void cbdmHuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                mahuyen_dm = cb.SelectedValue.ToString();
                DataSet ds_xa = f_loadDM130_xa(matinh_dm,mahuyen_dm);
                if (ds_xa != null && ds_xa.Tables[0].Rows.Count > 0)
                {
                    cbdmXa.DisplayMember = "xa";
                    cbdmXa.ValueMember = "maphuongxa";
                    cbdmXa.DataSource = ds_xa.Tables[0];
                    cbdmXa.SelectedIndex = 0;
                }
            }
        }


        private void cbbvTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                matinh_bv = cb.SelectedValue.ToString();
                DataSet ds_huyen = f_loadDMbv_huyen(matinh_bv);
                if (ds_huyen != null && ds_huyen.Tables[0].Rows.Count > 0)
                {
                    cbbvHuyen.DisplayMember = "tenhuyen";
                    cbbvHuyen.ValueMember = "mahuyen";
                    cbbvHuyen.DataSource = ds_huyen.Tables[0];
                    cbbvHuyen.SelectedIndex = 0;
                }
                
            }
        }
    }
}
