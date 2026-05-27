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
using LibUtility;
namespace MiniTool
{
    public partial class frmSoDe : Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        string user = "", s_mabn = "", s_maql = "", s_mavaovien = "";
        public frmSoDe()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmSoDe_Load(object sender, EventArgs e)
        {
            this.ActiveControl = mabn;
            mabn.Focus();

            // Cách đẻ
            tinhtrangme.DataSource = m.get_data("select * from sodetinhtrang order by id").Tables[0];
            tinhtrangme.DisplayMember = "ten";
            tinhtrangme.ValueMember = "id";

            // Tai biến sản khoa
            taibien.DataSource = m.get_data("select * from sodetaibien order by id").Tables[0];
            taibien.DisplayMember = "ten";
            taibien.ValueMember = "id";

            ngayvv.DisplayMember = "ngay";
            ngayvv.ValueMember = "mavaovien";
        }
        

        private void load_treeView(String mabn)
        {
            DataSet ds_de = new DataSet();
            treeView2.Nodes.Clear();
            string sql = "";
            sql = "select maql,ngay,to_char(ngay, 'yyyymmdd hh24:mi') as yyyymmdd,mavaovien from  xxx.sode  where mabn = '" + mabn + "'";
            string[] nams = m.get_data("select nam from " + user + ".btdbn where mabn='" + mabn + "'").Tables[0].Rows[0]["nam"].ToString().Split('+');
            Array.Reverse(nams);

            foreach (var nam in nams)
            {
                if (!String.IsNullOrEmpty(nam))
                {
                    string struser = "";
                    struser = m.user + nam;
                    if (m.get_data(sql.Replace("xxx.", struser + ".")) != null)
                    {
                        ds_de.Merge(m.get_data(sql.Replace("xxx.", struser + ".")));
                    }
                    
                }
            }
            TreeNode node;
            ds_de.Tables[0].DefaultView.Sort = "NGAY DESC";
            foreach (DataRow r in ds_de.Tables[0].Select("", "yyyymmdd"))
            {
                node = treeView2.Nodes.Add(Utility.DateToString("dd/MM/yyyy HH:mm", DateTime.Parse(r["ngay"].ToString())) );
                node.Tag = r["mavaovien"].ToString();

            }
        }
        
        private void f_thongtinbn(string mabn)
        {
            DataSet ds_bn = new DataSet();
            string sql_bn = "select a.hoten, a.namsinh, a.thon,b.tenpxa,c.tenquan,d.tentt,e.tennn from " + user + ".btdbn a inner join " + user + ".btdpxa b on a.maphuongxa = b.maphuongxa inner join " + user + ".btdquan c on a.maqu = c.maqu inner join " + user + ".btdtt d on a.matt = d.matt inner join " + user + ".btdnn e on a.mann=e.mann where a.mabn = '" + mabn + "'";
            ds_bn = m.get_data(sql_bn);
            if (ds_bn != null && ds_bn.Tables[0].Rows.Count > 0)
            {
                hoten.Text = ds_bn.Tables[0].Rows[0]["hoten"].ToString().Trim();
                string s_diachi = "";
                    s_diachi = s_diachi + ds_bn.Tables[0].Rows[0]["thon"].ToString().Trim();
                if (!String.IsNullOrEmpty(ds_bn.Tables[0].Rows[0]["tenpxa"].ToString().Trim()))
                {
                    s_diachi = (String.IsNullOrEmpty(s_diachi)) ? s_diachi + ds_bn.Tables[0].Rows[0]["tenpxa"].ToString().Trim() : s_diachi + ", " + ds_bn.Tables[0].Rows[0]["tenpxa"].ToString().Trim();
                }
                if (!String.IsNullOrEmpty(ds_bn.Tables[0].Rows[0]["tenquan"].ToString().Trim()))
                {
                    s_diachi = (String.IsNullOrEmpty(s_diachi)) ? s_diachi + ds_bn.Tables[0].Rows[0]["tenquan"].ToString().Trim() : s_diachi + ", " + ds_bn.Tables[0].Rows[0]["tenquan"].ToString().Trim();
                }
                if (!String.IsNullOrEmpty(ds_bn.Tables[0].Rows[0]["tentt"].ToString().Trim()))
                {
                    s_diachi = (String.IsNullOrEmpty(s_diachi)) ? s_diachi + ds_bn.Tables[0].Rows[0]["tentt"].ToString().Trim() : s_diachi + ", " + ds_bn.Tables[0].Rows[0]["tentt"].ToString().Trim();
                }

                diachi.Text = s_diachi;
                namsinh.Text = ds_bn.Tables[0].Rows[0]["namsinh"].ToString().Trim();
                mann.Text = ds_bn.Tables[0].Rows[0]["tennn"].ToString().Trim();
                load_treeView(s_mabn);
            }
            else
            {
                MessageBox.Show("Không tìm thấy bệnh nhân");
            }
        }

        private void f_thongtinde(string mabn, string mavaovien, string ngay)
        {

            DataTable sode = new DataTable();
            String xxx = ngay.Trim().Substring(3, 2) + ngay.Trim().Substring(8, 2);
            String sql_sd = "select * from "+ user + xxx +".sode where mabn="+ mabn +" and mavaovien="+ mavaovien;
            //MessageBox.Show(sql_sd);
            sode = m.get_data(sql_sd).Tables[0];
            f_loadthongtin(sode);
        }
        private void f_loadthongtin(DataTable thongtin)
        {
            if(thongtin != null && thongtin.Rows.Count > 0)
            {
                ngayde.Text  = Utility.DateToString("dd/MM/yyyy", DateTime.Parse(thongtin.Rows[0]["ngay"].ToString()));
                giode.Text = Utility.DateToString("HH:mm", DateTime.Parse(thongtin.Rows[0]["ngay"].ToString()));
                tiemuv.Text = thongtin.Rows[0]["tiemuv"].ToString();
                kt.Text = thongtin.Rows[0]["kt"].ToString();
                qlthai.Text = thongtin.Rows[0]["qlthai"].ToString();
                xnhiv1.Text = thongtin.Rows[0]["xnhiv1"].ToString();
                xnhiv2.Text = thongtin.Rows[0]["xnhiv2"].ToString();
                arv.Text = thongtin.Rows[0]["arv"].ToString();
                arv2.Text = thongtin.Rows[0]["arv2"].ToString();
                ganb.Text = thongtin.Rows[0]["ganb"].ToString();

                if(Convert.ToInt32(thongtin.Rows[0]["ganb24"].ToString()) == 1)
                {
                    ganb24.Checked = true;
                }
                
                ganbcon.Text = thongtin.Rows[0]["ganbcon"].ToString();
                giangmai.Text = thongtin.Rows[0]["giangmai"].ToString();
                sode.Value = Convert.ToDecimal(thongtin.Rows[0]["sode"].ToString());
                sodenon.Value = Convert.ToDecimal(thongtin.Rows[0]["sodenon"].ToString());
                sosay.Value = Convert.ToDecimal(thongtin.Rows[0]["sosay"].ToString());
                lande.Value = Convert.ToDecimal(thongtin.Rows[0]["lande"].ToString());
                hienco.Value = Convert.ToDecimal(thongtin.Rows[0]["hienco"].ToString());
                cothai.Value = Convert.ToDecimal(thongtin.Rows[0]["cothai"].ToString());
                noide.Text = thongtin.Rows[0]["noide"].ToString();
                tinhtrangme.SelectedValue = thongtin.Rows[0]["tinhtrangme"].ToString();
                taibien.SelectedValue = thongtin.Rows[0]["taibien"].ToString();
                tinhtrangcon.SelectedValue = thongtin.Rows[0]["tinhtrangcon"].ToString();
                gioitinh.SelectedValue = thongtin.Rows[0]["gioitinh"].ToString();
                tinhhinh.SelectedValue = thongtin.Rows[0]["tinhhinh"].ToString();
                cannang.Text = thongtin.Rows[0]["cannang"].ToString();
                khamdau.Text = thongtin.Rows[0]["khamdau"].ToString();
                khamtu.Text = thongtin.Rows[0]["khamtu"].ToString();
                chet22.Text = thongtin.Rows[0]["chet22"].ToString();
                mabs.Text = thongtin.Rows[0]["mabs"].ToString();
                tenbs.Text = f_tenbs(thongtin.Rows[0]["mabs"].ToString());
                bume.Text = thongtin.Rows[0]["bume"].ToString();
                tiemtre.Text = thongtin.Rows[0]["tiemtre"].ToString();
                ganbcon.Text = thongtin.Rows[0]["ganbcon"].ToString();
                tvcon.SelectedValue = thongtin.Rows[0]["tvcon"].ToString();
                ghichu.Text = thongtin.Rows[0]["ghichu"].ToString();
                sinhmon.Text = thongtin.Rows[0]["sinhmon"].ToString();
                csss.Text = thongtin.Rows[0]["csss"].ToString();
            }
        }
        private void f_thongtintrang()
        {
            s_mavaovien = "";
            ngayde.Text = "";
            giode.Text = "";
            tiemuv.Text = "";
            kt.Text = "";
            qlthai.Text = "";
            xnhiv1.Text = "";
            xnhiv2.Text = "";
            arv.Text = "";
            arv2.Text = "";
            ganb.Text = "";
            ganb24.Checked = false;
            ganbcon.Text = "";
            giangmai.Text = "";
            sode.Value = 0;
            sodenon.Value = 0;
            sosay.Value = 0;
            lande.Value = 0;
            hienco.Value = 0;
            cothai.Value = 0;
            noide.Text = "";
            tinhtrangme.SelectedIndex = 0;
            taibien.SelectedIndex = 0;
            tinhtrangcon.SelectedIndex = 0;
            gioitinh.SelectedIndex = 0;
            tinhhinh.SelectedIndex = 0;
            cannang.Text = "";
            khamdau.Text = "";
            khamtu.Text = "";
            chet22.Text = "";
            mabs.Text = "";
            tenbs.Text = "";
            bume.Text = "";
            tiemtre.Text = "";
            ganbcon.Text = "";
            tvcon.SelectedIndex = 0;
            ghichu.Text = "";
            sinhmon.Text = "";
            csss.Text = "";

        }

        private void f_ena(bool ena = false)
        {
            ngayde.Enabled = ena;
            giode.Enabled = ena;
            tiemuv.Enabled = ena;
            kt.Enabled = ena;
            qlthai.Enabled = ena;
            xnhiv1.Enabled = ena;
            xnhiv2.Enabled = ena;
            arv.Enabled = ena;
            arv2.Enabled = ena;
            ganb.Enabled = ena;
            ganb24.Enabled = ena;
            ganbcon.Enabled = ena;
            giangmai.Enabled = ena;
            sode.Enabled = ena;
            sodenon.Enabled = ena;
            sosay.Enabled = ena;
            lande.Enabled = ena;
            hienco.Enabled = ena;
            cothai.Enabled = ena;
            noide.Enabled = ena;
            tinhtrangme.Enabled = ena;
            taibien.Enabled = ena;
            tinhtrangcon.Enabled = ena;
            gioitinh.Enabled = ena;
            tinhhinh.Enabled = ena;
            cannang.Enabled = ena;
            khamdau.Enabled = ena;
            khamtu.Enabled = ena;
            chet22.Enabled = ena;
            mabs.Enabled = ena;
            tenbs.Enabled = ena;
            bume.Enabled = ena;
            tiemtre.Enabled = ena;
            ganbcon.Enabled = ena;
            tvcon.Enabled = ena;
            ghichu.Enabled = ena;
            sinhmon.Enabled = ena;
            csss.Enabled = ena;

        }

        private void mabn_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                f_KiemtraMaBN(mabn, mabn.Text);
                s_mabn = mabn.Text.Trim();
                f_thongtintrang();
                f_thongtinbn(s_mabn);
                moi.Enabled = true;
            }
        }

        private void treeView2_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Action == TreeViewAction.ByMouse)
            {
                try
                {
                    f_ena(false);
                    string ngay = e.Node.FullPath.Trim();
                    string mavaovien = e.Node.Tag.ToString();
                    s_mavaovien = mavaovien;
                    f_loadthongtindieutri(s_mabn);
                    ngayvv.SelectedValue = mavaovien;
                    f_thongtinde(s_mabn,mavaovien,ngay);
                    sua.Enabled = true;
                }
                catch { }
            }
        }

        private void arv_TextChanged(object sender, EventArgs e)
        {

        }

        private void moi_Click(object sender, EventArgs e)
        {
            f_ena(true);
            f_thongtintrang();
            f_loadthongtindieutri(s_mabn);
            ngayvv.Enabled = true;
            luu.Enabled = true;
            moi.Enabled = false;
            sua.Enabled = false;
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

                    int l = 8 - value.Trim().Length;
                    for (int i = 0; i < l; i++)
                    {
                        value = value + "0";
                    }

                    txt.Text = value;
                }
            }
        }

        private void luu_Click(object sender, EventArgs e)
        {
            String xxx = ngayde.Text.Trim().Substring(3, 2) + ngayde.Text.Trim().Substring(8, 2);
            
            DataTable thongtin = new DataTable();
            String sql_sode = "select * from " + user + xxx + ".sode where mabn=" + s_mabn + " and mavaovien=" + s_mavaovien;
            
            thongtin = m.get_data(sql_sode).Tables[0];
            bool done = f_luusode(mabn.Text, long.Parse(s_mavaovien), long.Parse(s_maql), ngayde.Text + " " + giode.Text, tiemuv.Text, kt.Text, qlthai.Text, noide.Text, cothai.Value,
                lande.Value, hienco.Value, int.Parse(tinhtrangme.SelectedValue.ToString()), int.Parse(taibien.SelectedValue.ToString()),
                tinhtrangcon.SelectedIndex, gioitinh.SelectedIndex, (cannang.Text != "") ? decimal.Parse(cannang.Text) : 0, chet22.Text,
                mabs.Text, bume.Text, tiemtre.Text, csss.SelectedIndex, sinhmon.Text, xnhiv1.Text, xnhiv2.Text, sode.Value,
                sodenon.Value, sosay.Value, khamdau.Text, khamtu.Text, ghichu.Text, arv.Text, ganb.Text, giangmai.Text, tinhhinh.SelectedIndex, ganbcon.Text,
                ganb24.Checked ? 1 : 0, tvcon.SelectedIndex, arv2.Text);
            if (done)
            {
                MessageBox.Show("Thành công");
            }


        }

        private void sua_Click(object sender, EventArgs e)
        {
            f_ena(true);
            moi.Enabled = false;
            sua.Enabled = false;
            luu.Enabled = true;
        }


        private void mabn_TextChanged(object sender, EventArgs e)
        {
            f_Kiemtraso(mabn, mabn.Text);
        }

        private void ngayvaovien_SelectedIndexChanged(object sender, EventArgs e)
        {
           s_mavaovien = ngayvv.SelectedValue.ToString();
           s_maql = m.get_data("select * from "+ user + ".benhandt where mabn="+ s_mabn +" and mavaovien="+ s_mavaovien).Tables[0].Rows[0]["maql"].ToString();
        }

        private void ngayvv_TextChanged(object sender, EventArgs e)
        {
            //MessageBox.Show(ngayvv.SelectedItem.ToString());
        }

        private void mabs_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                string bs = mabs.Text.Trim();
                if (!String.IsNullOrEmpty(bs))
                {
                    tenbs.Text = m.get_data("select * from " + user + ".dmbs where ma='" + bs + "'").Tables[0].Rows[0]["hoten"].ToString();
                }
            }
        }

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private String f_tenbs(string mabs)
        {
            string tenbs = "";
            DataTable dt_bs = new DataTable();
            string sql_tenbs = "select * from " + user + ".dmbs where ma='" + mabs + "'";
            dt_bs = m.get_data(sql_tenbs).Tables[0];
            if (dt_bs != null && dt_bs.Rows.Count >0)
            {
                tenbs = dt_bs.Rows[0]["hoten"].ToString();
            }
            return tenbs;
        }

        private bool f_luusode(string mabn, long mavaovien, long maql, string ngay, string tiemuv, string kt, string qlthai, string noide, decimal cothai, decimal lande, decimal hienco, int tinhtrangme, int taibien, int tinhtrangcon, int gioitinh, decimal cannang, string chet22, string mabs, string bume, string tiemtre, int csss, string sinhmon, string xnhiv1, string xnhiv2, decimal sode, decimal sodenon, decimal sosay, string khamdau, string khamtu, string ghichu, string arv, string ganb, string giangmai, int tinhhinh, string ganbcon, int ganb24, int tvcon, string arv2)
        {
            bool done = false;
            DataTable tt = new DataTable();
            string xxx = ngay.Substring(3, 2) + ngay.Substring(8,2);
            string sql_sode = "select * from " + user + xxx +".sode where mabn=" + mabn + " and mavaovien = " +mavaovien;
            tt = m.get_data(sql_sode).Tables[0];
            if(tt != null && tt.Rows.Count > 0)
            {
                string upd_sql = "update " + user + xxx + ".sode set ngay=to_date('" + ngay + "','dd/mm/yyyy hh24:mi'),tiemuv = '" + tiemuv + "',kt ='" + kt + "',qlthai='" + qlthai + "',noide = '" + noide + "',cothai=" + cothai + ",lande=" + lande + ",hienco=" + hienco + ",tinhtrangme = " + tinhtrangme + ",taibien = " + taibien + ",tinhtrangcon=" + tinhtrangcon + ",gioitinh=" + gioitinh + ",cannang=" + cannang + ",chet22='" + chet22 + "',mabs ='" + mabs + "',bume = '" + bume + "',tiemtre ='" + tiemtre + "',csss=" + csss + ",sinhmon='" + sinhmon + "',xnhiv1='" + xnhiv1 + "',xnhiv2='" + xnhiv2 + "',sode =" + sode + ",sodenon=" + sodenon + ",sosay=" + sosay + ",khamdau = '" + khamdau + "',khamtu= '" + khamtu + "',ghichu ='" + ghichu + "',arv='" + arv + "',ganb='" + ganb + "',giangmai='" + giangmai + "',tinhhinh=" + tinhhinh + ",ganbcon='" + ganbcon + "',ganb24=" + ganb24 + ", tvcon=" + tvcon + ",arv2='" + arv2 + "' where mabn=" + mabn + " and mavaovien=" + mavaovien;
                done = m.execute_data(upd_sql);
            } else
            {
                string ins_sql = "insert into " + user + xxx + ".sode (mabn,mavaovien,maql,ngay,tiemuv,kt,qlthai,noide,cothai,lande,hienco,tinhtrangme,taibien,tinhtrangcon,gioitinh,cannang,chet22,mabs,bume,tiemtre,csss,sinhmon,xnhiv1,xnhiv2,sode,sodenon,sosay,khamdau,khamtu,ghichu,arv,ganb,giangmai,tinhhinh,ganbcon,ganb24, tvcon,arv2) values ("+ mabn +","+ mavaovien +","+ maql +",to_date('"+ ngay +"', 'dd/mm/yyyy hh24:mi') ,'" + tiemuv + "','" + kt + "','" + qlthai + "','" + noide + "'," + cothai + "," + lande + "," + hienco + "," + tinhtrangme + "," + taibien + "," + tinhtrangcon + "," + gioitinh + "," + cannang + ",'" + chet22 + "','" + mabs + "','" + bume + "','" + tiemtre + "'," + csss + ",'" + sinhmon + "','" + xnhiv1 + "','" + xnhiv2 + "'," + sode + "," + sodenon + "," + sosay + ",'" + khamdau + "','" + khamtu + "','" + ghichu + "','" + arv + "','" + ganb + "','" + giangmai + "'," + tinhhinh + ",'" + ganbcon + "'," + ganb24 + "," + tvcon + ",'" + arv2 + "')";
                done = m.execute_data(ins_sql);
            }
            return done;
        }

        private void f_loadthongtindieutri(String mabn)
        {
            DataTable dtkb = new DataTable();
            string sql_kb = "select to_char(ngay,'dd/MM/yyyy hh24:mi') as ngay,mavaovien from " + user + ".benhandt where mabn=" + mabn + " and makp in (select makp from " + user + ".btdkp_bv where makpbo='22') order by ngay DESC";
            dtkb = m.get_data(sql_kb).Tables[0];
            if(dtkb != null && dtkb.Rows.Count > 0)
            {
                ngayvv.DataSource = dtkb;
                
                ngayvv.SelectedIndex = 0;
            }
        }
    }
}
