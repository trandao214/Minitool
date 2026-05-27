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
    public partial class frmSuaTheBHYT : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        private DataTable thongtinthe = new DataTable();
        private String user = "", s_mabn = "",s_maql="",s_loaibn="",s_ngayvv="";

        private void label3_Click(object sender, EventArgs e)
        {

        }

        public frmSuaTheBHYT()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void txtMaBN_TextChanged(object sender, EventArgs e)
        {
            f_Kiemtraso(txtMaBN, txtMaBN.Text);
            if (txtMaBN.Text.Trim().Length > 0)
            {
                btnTim.Enabled = true;
            }else
            {
                btnTim.Enabled = false;
            }
        }

        private void SuaTheBHYT_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtMaBN;
            txtMaBN.Focus();
            DataTable thongtin = new DataTable();
            thongtin.Columns.Add("id");
            thongtin.Columns.Add("name");

            DataRow dr1 = thongtin.NewRow();
            DataRow dr2 = thongtin.NewRow();
            dr1["id"] = "Ngoai";
            dr1["name"] = "Ngoại trú";
            dr2["id"] = "Noi";
            dr2["name"] = "Nội trú";

            thongtin.Rows.InsertAt(dr1, 0);
            thongtin.Rows.InsertAt(dr2, 1);
            cbThongTin.DisplayMember = "name";
            cbThongTin.ValueMember = "id";
            cbThongTin.DataSource = thongtin;
            cbThongTin.SelectedIndex = 0;

            DataTable ds_ngaykham = new DataTable();
            ds_ngaykham.Columns.Add("maql");
            ds_ngaykham.Columns.Add("ngay");
            cbNgayVao.DisplayMember = "ngay";
            cbNgayVao.ValueMember = "maql";
            cbNgayVao.DataSource = ds_ngaykham;
            //cbNgayVao.SelectedIndex = 0;

            DataSet ds_tuyen = new DataSet();
            ds_tuyen = m.get_data("select id,ten from " + user + ".dmtraituyen");
            cbTuyen.ValueMember = "id";
            cbTuyen.DisplayMember = "ten";
            cbTuyen.DataSource = ds_tuyen.Tables[0];
        }

        private void txtMaBN_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                f_KiemtraMaBN(txtMaBN, txtMaBN.Text);
                s_mabn = txtMaBN.Text.Trim();
                f_thongtinBN(s_mabn, cbThongTin.SelectedValue.ToString());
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

        private void cbNgayVao_TextChanged(object sender, EventArgs e)
        {
            s_maql = cbNgayVao.SelectedValue.ToString();
            s_loaibn = cbThongTin.SelectedValue.ToString();
            s_ngayvv = cbNgayVao.Text;
            f_thongtinthe(s_maql, s_loaibn);


        }

        private void f_KiemtraMaBN(TextBox txt, String value)
        {
            if (!String.IsNullOrEmpty(value))
            {
                if (value.Trim().Length > 8)
                {
                    MessageBox.Show("Mã bệnh nhân không chính xác");
                    txt.Text = value.Substring(0, 8);
                }
                else if (value.Trim().Length < 8)
                {
                    
                    int l =8 - value.Trim().Length;
                    for (int i = 0; i < l; i++ )
                    {
                        value = value + "0";
                    }
                    
                    txt.Text = value;
                }
            }
        }

        private void txtSoThe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                if(txtSoThe.Text.Trim().Length == 20)
                {
                    string mabv = txtSoThe.Text.Trim().Substring(15, 5);
                    txtMaDKKCB.Text = mabv;
                }
                else
                {
                    string msg = "";
                    if(txtSoThe.Text.Trim().Length < 20)
                    {
                        msg = "( Ít hơn 20 ký tự - " + txtSoThe.Text.Trim().Length.ToString() + ")";
                    }
                    else if(txtSoThe.Text.Trim().Length == 20)
                    {
                        msg = "( Nhiều hơn 20 ký tự - " + txtSoThe.Text.Trim().Length.ToString() + ")";
                    }
                    MessageBox.Show("Số thẻ không hợp lệ " + msg);
                    txtSoThe.Focus();
                }
            }
        }

        private void txtMaDKKCB_TextChanged(object sender, EventArgs e)
        {
            if (txtMaDKKCB.Text.Trim().Length == 5)
            {
                DataSet ds_dkkb = new DataSet();
                ds_dkkb = m.get_data("select * from "+ user + ".dmnoicapbhyt where mabv='"+ txtMaDKKCB.Text.Trim() + "'");
                if (ds_dkkb != null && ds_dkkb.Tables[0].Rows.Count > 0)
                {
                    txtTenDKKCB.Text = ds_dkkb.Tables[0].Rows[0]["tenbv"].ToString().Trim();
                }
            }
        }

        private void cbThongTin_SelectedIndexChanged(object sender, EventArgs e)
        {
            f_thongtinthe_empty();
            f_thongtinBN(s_mabn, cbThongTin.SelectedValue.ToString());
        }

        private void f_thongtinBN(String mabn, string loai)
        {
            DataSet ds = new DataSet();
            if (!String.IsNullOrEmpty(mabn))
            {
                bool ttbn = f_checkBN(mabn);
                if (ttbn)
                {
                    string sql = "select hoten,to_char(ngaysinh,'dd/MM/yyyy') as ngaysinh,namsinh from " + user + ".btdbn where mabn='" + mabn + "'";

                    ds = m.get_data(sql);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        txtHoTen.Text = ds.Tables[0].Rows[0]["hoten"].ToString();
                        if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0]["ngaysinh"].ToString()))
                        {
                            txtNamSinh.Text = ds.Tables[0].Rows[0]["ngaysinh"].ToString();
                        }
                        else
                        {
                            txtNamSinh.Text = ds.Tables[0].Rows[0]["namsinh"].ToString();
                        }
                    }

                    if (loai == "Noi")
                    {
                        DataTable ds_noi = new DataTable();
                        string sql_noi = "select maql,to_char(ngay,'dd/MM/yyyy hh:mm') as ngay from " + user + ".benhandt where mabn=" + mabn + " order by ngay DESC";
                        ds_noi = m.get_data(sql_noi).Tables[0];
                        cbNgayVao.DataSource = ds_noi;


                    }
                    else
                    {


                        string[] nams = m.get_data("select * from " + user + ".btdbn where mabn='" + mabn + "'").Tables[0].Rows[0]["nam"].ToString().Split('+');
                        Array.Reverse(nams);
                        DataTable ds_ngoai = new DataTable();
                        ds_ngoai.Columns.Add("maql");
                        ds_ngoai.Columns.Add("ngay");
                        foreach (var nam in nams)
                        {
                            if (!string.IsNullOrEmpty(nam))
                            {
                                bool table = f_checkTables(nam);
                                if (table)
                                {
                                    string sql_ngoai = "select maql,to_char(ngay,'dd/MM/yyyy hh:mm') as ngay from " + user + nam + ".benhanpk where mabn=" + mabn + " order by ngay DESC";

                                    if (m.get_data(sql_ngoai) != null && m.get_data(sql_ngoai).Tables[0].Rows.Count > 0)
                                    {
                                        foreach (DataRow r in m.get_data(sql_ngoai).Tables[0].Rows)
                                        {
                                            DataRow item = ds_ngoai.NewRow();
                                            item["maql"] = r["maql"];
                                            item["ngay"] = r["ngay"];
                                            ds_ngoai.Rows.Add(item);
                                        }
                                    }
                                }


                            }
                        }
                        if (ds_ngoai.Rows.Count > 0)
                        {
                            cbNgayVao.DataSource = ds_ngoai;
                            cbNgayVao.SelectedIndex = 0;
                        }
                    }
                
                    
                    //cbNgayVao.DataSource = ds_ngoai;
                    
                    
                }
            }
        }

        private void txtSoThe_TextChanged(object sender, EventArgs e)
        {
            if (txtSoThe.Text.Trim().Length == 20 && txtSoThe.Text.Trim() != thongtinthe.Rows[0]["sothe"].ToString().Trim())
            {
                btnCapNhat.Enabled = true;
            }
            else
            {
                btnCapNhat.Enabled = false;
            }
        }

        private void msTuNgay_TextChanged(object sender, EventArgs e)
        {
            if (msTuNgay.Text.Trim() != thongtinthe.Rows[0]["tungay"].ToString().Trim())
            {
                btnCapNhat.Enabled = true;
            }else
            {
                btnCapNhat.Enabled = false;
            }
        }

        private void msDenNgay_TextChanged(object sender, EventArgs e)
        {
            if (msDenNgay.Text.Trim() != thongtinthe.Rows[0]["denngay"].ToString().Trim())
            {
                btnCapNhat.Enabled = true;
            }
            else
            {
                btnCapNhat.Enabled = false;
            }
        }

        private void cbTuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (thongtinthe != null && thongtinthe.Rows.Count >0 )
            {
                if (cbTuyen.SelectedValue.ToString() != thongtinthe.Rows[0]["traituyen"].ToString().Trim())
                {
                   btnCapNhat.Enabled = true;
                }
                else
                {
                    btnCapNhat.Enabled = false;
                }
            }

        }

        private void txtTim_Click(object sender, EventArgs e)
        {
            f_KiemtraMaBN(txtMaBN, txtMaBN.Text);
            s_mabn = txtMaBN.Text.Trim();
            f_thongtinBN(s_mabn, cbThongTin.SelectedValue.ToString());
        }

        private void f_thongtinthe(String maql, String loai)
        {
            string sql = "";
            if(loai == "Noi")
            {
                sql = "select a.sothe, a.mabv,a.tungay,a.denngay,b.tenbv,a.maql,a.traituyen,c.tenkp as tenkp from " + user + ".bhyt a inner join "+ user +".dmnoicapbhyt b on a.mabv = b.mabv inner join "+ user +".btdkp_bv c on c.makp= (select makp from "+ user + ".benhandt where  maql=" + maql +") where a.maql=" + maql;
            }else
            {
                string xxx = cbNgayVao.Text.Substring(3, 2) + cbNgayVao.Text.Substring(8, 2);
                sql = "select a.sothe, a.mabv,to_char(a.tungay,'dd/MM/yyyy') as tungay,to_char(a.denngay,'dd/MM/yyyy') as denngay,b.tenbv,a.maql,a.traituyen,c.tenkp as tenkp from " + user + xxx + ".bhyt a inner join " + user + ".dmnoicapbhyt b on a.mabv = b.mabv inner join " + user + ".btdkp_bv c on c.makp= (select makp from " + user + xxx + ".benhanpk where  maql=" + maql + ") where a.maql=" + maql;
            }
                        
            thongtinthe = m.get_data(sql).Tables[0];
            if(thongtinthe.Rows.Count > 0)
            {
                txtSoThe.Text = thongtinthe.Rows[0]["sothe"].ToString();
                msTuNgay.Text = thongtinthe.Rows[0]["tungay"].ToString();
                msDenNgay.Text = thongtinthe.Rows[0]["denngay"].ToString();
                txtMaDKKCB.Text = thongtinthe.Rows[0]["mabv"].ToString();
                txtTenDKKCB.Text = thongtinthe.Rows[0]["tenbv"].ToString();
                cbTuyen.SelectedValue = thongtinthe.Rows[0]["traituyen"].ToString();
                txtKhoaPhong.Text = thongtinthe.Rows[0]["tenkp"].ToString();
            }
        }

        private void f_thongtinthe_empty()
        {
            txtSoThe.Text = "";
            msTuNgay.Text = txtSoThe.Text = "";
            msDenNgay.Text = "";
            txtMaDKKCB.Text = "";
            txtTenDKKCB.Text = "";
            cbTuyen.SelectedValue = 0;
            txtKhoaPhong.Text = "";
        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            DataTable ttbn = new DataTable();
            bool res = false;
            if(s_loaibn == "Ngoai")
            {
                string xxx = s_ngayvv.Substring(3, 2) + s_ngayvv.Substring(8, 2);
               
                ttbn = m.get_data("select maql,mavaovien,to_char(ngay,'dd/MM/yyyy hh:mm') as nga,to_char(ngay,'MMyy') as thang,to_char(ngayrv,'dd/MM/yyyy hh:mm') as ngayrv from " + user + xxx +".benhanpk where mabn="+ s_mabn +" and maql="+ s_maql ).Tables[0];
            }
            else
            {
                ttbn = m.get_data("select maql,mavaovien,to_char(ngay,'dd/MM/yyyy hh:mm') as ngay,to_char(ngay,'MMyy') as thang,to_char(ngayrv,'dd/MM/yyyy hh:mm') as ngayrv from " + user +".benhandt where mabn=" + s_mabn + " and maql=" + s_maql).Tables[0];
            }
            string mavaovien = ttbn.Rows[0]["mavaovien"].ToString();
            string ngayrv = ttbn.Rows[0]["ngayrv"].ToString();
            string thang = ttbn.Rows[0]["thang"].ToString();
            string mabv = txtMaDKKCB.Text.Trim();
            string sothe = txtSoThe.Text.Trim();
            string tungay = msTuNgay.Text.Trim();
            string denngay = msDenNgay.Text.Trim();
            string tuyen = cbTuyen.SelectedValue.ToString();
            string thangrv = "";
            if (!String.IsNullOrEmpty(ngayrv))
            {
                thangrv = ngayrv.Substring(3, 2) + ngayrv.Substring(8, 2);
            }
            else
            {
                thangrv = DateTime.Now.ToString("MMyy");
            }
            bool gui = f_checkGuiBH(s_mabn,s_maql,mavaovien,s_loaibn,ngayrv);
            res = f_update_bhyt(s_mabn,mavaovien,s_maql, thang, thangrv, s_loaibn,sothe,mabv,tungay,denngay,tuyen,gui);
            if (res)
            {
                MessageBox.Show("Cập nhật thành công");
                btnCapNhat.Enabled = false;
            }
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool f_checkTables(String table)
        {
            bool r = false;
            DataTable ds_tables = new DataTable();
            ds_tables = m.get_data("select * from "+ user +".tables where mmyy='"+ table +"'").Tables[0];
            if(ds_tables != null && ds_tables.Rows.Count > 0)
            {
                r = true;
            }
            return r;
        }
        private bool f_checkGuiBH(string mabn, string maql, string mavaovien, string loaibn, string ngayrv)
        {
            bool gui = false;
            string xxx = "";
            if (!String.IsNullOrEmpty(ngayrv))
            {
                xxx = DateTime.Now.ToString("MMyy");
            }
            else
            {
                xxx = ngayrv.Substring(3, 2) + ngayrv.Substring(8, 2);
            }
            DataTable bhyt = new DataTable();
            bhyt = m.get_data("select * from "+ user + xxx +".v_m38ll where mabn="+ mabn +" and maql="+ maql +" and ngayqt is not null").Tables[0];
            if(bhyt != null && bhyt.Rows.Count > 0)
            {
                gui = true;
            }
            return gui;
        }

        private bool f_checkBN(String mabn)
        {
            bool r = true;
            DataTable ds_bn = new DataTable();
            ds_bn = m.get_data("select * from "+ user +".btdbn where mabn='"+ mabn +"'").Tables[0];
            if(ds_bn == null || ds_bn.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy bệnh nhân", "Thông báo");
                r = false;
            }
            return r;
        }
        private bool f_update_bhyt(string mabn, string mavaovien, string maql,string thang,string thangrv, string loaibn, string sothe,string mabv, string tungay, string denngay, string tuyen, bool gui )
        {
            string update = "",s_user="",update_m38="",update_bhytkb="";
            bool res = false;
            if(sothe != thongtinthe.Rows[0]["sothe"].ToString())
            {
                update = (!String.IsNullOrEmpty(update)) ? update + ",sothe='" + sothe +"'" : update + "sothe = '" + sothe +"'";
                update_m38 = (!String.IsNullOrEmpty(update_m38)) ? update_m38 + ",sothe='" + sothe + "'" : update_m38 + "sothe = '" + sothe + "'";
                update_bhytkb = (!String.IsNullOrEmpty(update_bhytkb)) ? update_bhytkb + ",sothe='" + sothe + "'" : update_bhytkb + "sothe = '" + sothe + "'";
            }
            if (mabv != thongtinthe.Rows[0]["mabv"].ToString())
            {
                update = (!String.IsNullOrEmpty(update)) ? update + ",mabv='" + mabv + "'" : update + "mabv = '" + mabv + "'";
                update_bhytkb = (!String.IsNullOrEmpty(update_bhytkb)) ? update_bhytkb + ",mabv='" + mabv + "'" : update_bhytkb + "mabv = '" + mabv + "'";
            }
            if (tungay != thongtinthe.Rows[0]["tungay"].ToString())
            {
                update = (!String.IsNullOrEmpty(update)) ? update + ",tungay= to_date('" + tungay + "','dd/mm/yyyy')" : update + "tungay= to_date('" + tungay + "','dd/mm/yyyy')";
                update_m38 = (!String.IsNullOrEmpty(update_m38)) ? update_m38 + ",tungay= to_date('" + tungay + "','dd/mm/yyyy')" : update_m38 + "tungay= to_date('" + tungay + "','dd/mm/yyyy')";
            }
            if (denngay != thongtinthe.Rows[0]["denngay"].ToString())
            {
                update = (!String.IsNullOrEmpty(update)) ? update +",denngay= to_date('" + denngay + "','dd/mm/yyyy')" : update + "denngay= to_date('" + denngay + "','dd/mm/yyyy')";
                update_m38 = (!String.IsNullOrEmpty(update_m38)) ? update_m38 + ",denngay= to_date('" + denngay + "','dd/mm/yyyy')" : update_m38 + "denngay= to_date('" + denngay + "','dd/mm/yyyy')";
            }
            if (tuyen != thongtinthe.Rows[0]["traituyen"].ToString())
            {
                update = (!String.IsNullOrEmpty(update)) ? update + ",traituyen= " + tuyen  : update + "traituyen = " + tuyen ;
                update_m38 = (!String.IsNullOrEmpty(update_m38)) ? update_m38 + ",traituyen= " + tuyen : update_m38 + "traituyen = " + tuyen;
                update_bhytkb = (!String.IsNullOrEmpty(update_bhytkb)) ? update_bhytkb + ",traituyen= " + tuyen : update_bhytkb + "traituyen = " + tuyen;
            }
            if (loaibn =="Ngoai")
            {
                s_user = user + thang;
            }
            else
            {
                s_user = user;
            }
            string sql_update = "update " + s_user + ".bhyt set " + update + " where mabn= '" + mabn + "' and maql=" + maql;
            string id_m38 = "", id_thvp = "", id_bhytkb = "";
            res = m.execute_data(sql_update);
            DataSet ds_m38 = new DataSet();
            DataSet ds_thvp = new DataSet();
            DataSet ds_bhytkb = new DataSet();
            ds_m38 = m.get_data("select * from " + user + thangrv + ".v_m38ll where mabn=" + mabn + " and maql=" + maql);
            ds_thvp = m.get_data("select * from " + user + thangrv + ".v_thvpll where mabn=" + mabn + " and maql=" + maql);
            ds_bhytkb = m.get_data("select * from " + user + thangrv + ".bhytkb where mabn=" + mabn + " and maql=" + maql);

            if (ds_m38 != null && ds_m38.Tables[0].Rows.Count > 0 && res)
            {
                id_m38 = ds_m38.Tables[0].Rows[0]["id"].ToString();
                if (!string.IsNullOrEmpty(id_m38))
                {
                   res = m.execute_data("delete from " + user + "xml" + thangrv + ".bhytxml where id=" + id_m38);
                    if (res)
                    {
                        res = m.execute_data("update " + user + thangrv + ".v_m38ll set " + update_m38 + " where id=" + id_m38);
                    }
                    if (res)
                    {
                        res = m.execute_data("update " + user + thangrv + ".v_m38ct set " + update_m38 + " where id=" + id_m38);
                    }
                    
                }
                if (!string.IsNullOrEmpty(id_thvp))
                {
                    if (res)
                    {
                        res = m.execute_data("update " + user + thangrv + ".v_thvpll set " + update_m38 + " where id=" + id_thvp);
                    }

                    if (res)
                    {
                        res = m.execute_data("update " + user + thangrv + ".v_thvpct set " + update_m38 + " where id=" + id_thvp);
                    }
                    
                }
            }
            if (ds_thvp != null && ds_thvp.Tables[0].Rows.Count > 0)
            {
                id_thvp = ds_thvp.Tables[0].Rows[0]["id"].ToString();

                if (!string.IsNullOrEmpty(id_thvp))
                {
                    if (res)
                    {
                        res = m.execute_data("update " + user + thangrv + ".v_thvpll set " + update_m38 + " where id=" + id_thvp);
                    }
                    if (res)
                    {
                        res = m.execute_data("update " + user + thangrv + ".v_thvpct set " + update_m38 + " where id=" + id_thvp);
                    }
                }
            }
            if (ds_bhytkb != null && ds_bhytkb.Tables[0].Rows.Count > 0)
            {
                id_bhytkb = ds_bhytkb.Tables[0].Rows[0]["id"].ToString();

                if (!string.IsNullOrEmpty(id_thvp) && res)
                {
                   res = m.execute_data("update " + user + thangrv + ".bhytkb set " + update_bhytkb + " where id=" + id_bhytkb);
                }
            }

            if (gui && res)
            {
                string ma_lk = "";
                DataSet ds_mxl = new DataSet();
                ds_mxl = m.get_data("select * from "+ user + thangrv +".m_xml1 where mabn='"+ mabn +"' and maql=" + maql);
                if (ds_mxl != null && ds_mxl.Tables[0].Rows.Count >0) {
                    ma_lk = ds_mxl.Tables[0].Rows[0]["ma_lk"].ToString();
                    m.execute_data("delete "+ user + thangrv + ".m_xml5 where ma_lk='"+ ma_lk +"'");
                    m.execute_data("delete "+ user + thangrv + ".m_xml4 where ma_lk='" + ma_lk + "'");
                    m.execute_data("delete "+ user + thangrv + ".m_xml3 where ma_lk='" + ma_lk + "'");
                    m.execute_data("delete "+ user + thangrv + ".m_xml2 where ma_lk='" + ma_lk + "'");
                    m.execute_data("delete "+ user + thangrv + ".m_xml1 where ma_lk='" + ma_lk + "'");
                }
            }

            return res;
        }
    }
}
