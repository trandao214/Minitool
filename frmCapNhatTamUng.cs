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
    public partial class frmCapNhatTamUng : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        private string user = "",xxx="",s_mabn="",id="", thangvv="",thangrv="",ngayvv="",ngayra="",s_mavaovien="";

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }

        private void cbNgayvv_SelectedValueChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                string mavaovien = cb.SelectedValue.ToString();
                s_mavaovien = mavaovien;
                DataTable thongtin = f_getThongtinDieuTri(mavaovien);
                ngayra = Convert.ToDateTime(thongtin.Rows[0]["ngayrv"]).ToString("dd/MM/yyyy");
                ngayvv = Convert.ToDateTime(thongtin.Rows[0]["ngay"]).ToString("dd/MM/yyyy");
                thangrv = Convert.ToDateTime(thongtin.Rows[0]["ngayrv"]).ToString("MMyy");
                thangvv = Convert.ToDateTime(thongtin.Rows[0]["ngay"]).ToString("MMyy");
                xxx = Convert.ToDateTime(thongtin.Rows[0]["ngayrv"]).ToString("MMyy");
                LoadData(mavaovien, ngayra);
                
            }
        }

        private int sotientamung = 0;

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                s_mabn = textBox1.Text.Trim();
                f_getDotdieutri(s_mabn);
            }
        }

        public frmCapNhatTamUng()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            s_mabn = textBox1.Text.Trim();
            f_getDotdieutri(s_mabn);
            //LoadData();
        }



        private void button2_Click(object sender, EventArgs e)
        {
            DataSet thvp = m.get_data("select * from " + user + xxx + ".v_thvptamung");
            DataSet thvpll = m.get_data("select * from " + user + xxx + ".v_thvpll where id=" + id), dstu;
            string sql_tamung = "";
            bool insert = false, done= false;
            if (thangrv == thangvv)
            {
                sql_tamung = "select * from " + user + xxx + ".v_tamung where mabn=" + s_mabn + " and ngay between to_date('" + ngayvv + "','dd/mm/yyyy hh24:mi') and to_date('" + ngayra + "','dd/mm/yyyy hh24:mi') and idttrv=0";
                 dstu = m.get_data(sql_tamung);
            }else
            {
                sql_tamung = "select * from " + user + thangvv + ".v_tamung where mabn=" + s_mabn + " and ngay between to_date('" + ngayvv + "','dd/mm/yyyy hh24:mi') and to_date('" + ngayra + "','dd/mm/yyyy hh24:mi') and idttrv=0 union select * from " + user + thangrv + ".v_tamung where mabn=" + s_mabn + " and ngay between to_date('" + ngayvv + "','dd/mm/yyyy hh24:mi') and to_date('" + ngayra + "','dd/mm/yyyy hh24:mi') and idttrv=0 ";
                dstu = m.get_data(sql_tamung);
               // MessageBox.Show("select * from " + user + thangvv + ".v_tamung where mabn=" + mabn + " and ngay between to_date('" + ngayvv + "','dd/mm/yyyy') and to_date('" + ngayra + "','dd/mm/yyyy') and idttrv=0 union select * from " + user + thangvv + ".v_tamung where mabn=" + mabn + " and ngay between to_date('" + ngayvv + "','dd/mm/yyyy') and to_date('" + ngayra + "','dd/mm/yyyy') and idttrv=0 ");
            }
            //MessageBox.Show(sql_tamung);
            if(dstu.Tables[0].Rows.Count > 0)
            {
                
                foreach (DataRow v in dstu.Tables[0].Rows)
                {
                    string idtonghop = v["id"].ToString();
                    string thang = v["ngay"].ToString().Replace("/", "").Substring(0, 2) + v["ngay"].ToString().Replace("/", "").Substring(6, 2);
                    DataRow r = m.getrowbyid(thvp.Tables[0], "idtonghop=" + idtonghop);
                    if (r == null)
                    {


                        string ins = "insert into " + user + xxx + ".v_thvptamung(id,ngay,quyenso,sobienlai,userid,madoituong,sotien,done,idttrv,ngayud,idtonghop,hoanung,diemthu,makp,machineid)";
                        ins += "values(" + id + ",to_date('" + v["ngay"].ToString().Substring(0,10) + "','mm/dd/yyyy')," + v["quyenso"] + "," + v["sobienlai"] + ",0," + v["madoituong"] + "," + v["sotien"] + ",0,0,to_date('" + thvpll.Tables[0].Rows[0]["ngayud"].ToString().Substring(0, 16) + "','mm/dd/yyyy hh24:mi')," + idtonghop + ",0," + v["diemthu"] + ",'" + v["makp"] + "','" + thvpll.Tables[0].Rows[0]["MACHINEID"] + "')";
                       insert = m.execute_data(ins);
                        
                        if (insert)
                        {
                            
                            m.execute_data("update "+user + thang +".v_tamung set mavaovien="+ thvpll.Tables[0].Rows[0]["mavaovien"] + ",maql="+thvpll.Tables[0].Rows[0]["maql"] +" where id="+v["id"]);
                        }

                    }

                }
                if (insert)
                {
                   done = m.execute_data("update "+user + xxx +".v_thvpll set tamung="+sotientamung +" where id="+ id);
                   
                }

                if (done)
                {
                   MessageBox.Show("Cập nhật thành công");
                   LoadData(s_mavaovien, ngayra);
                }
            }

            
        }

        private void frmCapNhatTamUng_Load(object sender, EventArgs e)
        {
            cbNgayvv.DisplayMember = "ngay";
            cbNgayvv.ValueMember = "mavaovien";
            this.ActiveControl = textBox1;
            textBox1.Focus();
        }

        private void LoadData(String mavaovien, String ngay)
        {
            string sql1="";
            int tientamung = 0;
            if (!String.IsNullOrEmpty(mavaovien))
            {
                string sql = "select a.tamung as tamung, a.id as id,to_char(a.ngayvao,'dd/mm/yyyy hh24:mi') as ngayvao,to_char(a.ngayra,'dd/mm/yyyy hh24:mi') as ngayra, b.hoten as hoten, c.tenkp as tenkp, a.makp as makp  from " + user + xxx + ".v_thvpll a inner join " + user + ".btdbn b on a.mabn = b.mabn inner join "+ user +".btdkp_bv c on a.makp=c.makp where a.mavaovien=" + mavaovien + " and to_char(a.ngayra,'dd/mm/yyyy')='" + ngay + "' and a.idttrv=0";
               
                if (m.get_data(sql).Tables[0].Rows.Count > 0)
                {
                    DataSet ds = m.get_data(sql);
                    textBox2.Text = ds.Tables[0].Rows[0]["hoten"].ToString();
                    ngayvv = ds.Tables[0].Rows[0]["ngayvao"].ToString();
                    ngayra = ds.Tables[0].Rows[0]["ngayra"].ToString();
                    string makp = ds.Tables[0].Rows[0]["makp"].ToString();
                    string tenkp = ds.Tables[0].Rows[0]["tenkp"].ToString();
                    id = ds.Tables[0].Rows[0]["id"].ToString();
                    thangvv = ngayvv.Replace("/", "").Substring(2, 2) + ngayvv.Replace("/", "").Substring(6,2);
                    thangrv = ngayra.Replace("/", "").Substring(2, 2) + ngayra.Replace("/", "").Substring(6,2);
                    string tamung = ds.Tables[0].Rows[0]["tamung"].ToString();
                    textBox3.Text = ngayra;
                    textBox6.Text = tenkp;
                    if (thangvv == thangrv)
                    {
                        sql1 = "select id,sotien,diemthu,quyenso,sobienlai,madoituong,makp,to_char(ngay,'mm/dd/yyyy') as ngay from " + user + thangvv + ".v_tamung where mavaovien=" + mavaovien + " and ngay between to_date('" + ngayvv + "','dd/mm/yyyy hh24:mi') and to_date('" + ngayra + "','dd/mm/yyyy hh24:mi') and idttrv=0";
                        
                    } else
                    {
                        sql1 = "select id,sotien,diemthu,quyenso,sobienlai,madoituong,makp,to_char(ngay,'mm/dd/yyyy') as ngay from " + user + thangvv + ".v_tamung where mavaovien=" + mavaovien + " and ngay between to_date('" + ngayvv + "','dd/mm/yyyy hh24:mi') and to_date('" + ngayra + "','dd/mm/yyyy hh24:mi') and idttrv=0 union select id,sotien,diemthu,quyenso,sobienlai,madoituong,makp,to_char(ngay,'mm/dd/yyyy') as ngay from " + user + thangrv + ".v_tamung where mavaovien=" + mavaovien + " and ngay between to_date('" + ngayvv + "','dd/mm/yyyy hh24:mi') and to_date('" + ngayra + "','dd/mm/yyyy hh24:mi') and idttrv=0";
                        
                    }
                    if (m.get_data(sql1).Tables[0].Rows.Count > 0)
                     {
                        DataSet dr = m.get_data(sql1);

                        foreach (DataRow r in dr.Tables[0].Rows)
                        {
                            tientamung = tientamung + int.Parse(r["sotien"].ToString());
                        }
                        textBox4.Text = tientamung.ToString();
                        if (tamung == tientamung.ToString())
                        {
                            label8.Text = "Tiền tạm ứng đã được cập nhật!";
                            label8.ForeColor = System.Drawing.Color.Green;
                            button2.Enabled = false;
                        }
                        else
                        {
                            label8.Text = "Tiền tạm ứng chưa được cập nhật!";
                            button2.Enabled = true;
                        }
                        sotientamung = tientamung;
                    }
                    else
                    {
                        MessageBox.Show("Bệnh nhân không có tạm ứng");
                        button2.Enabled = false;
                    }
                }
                else
                {
                    MessageBox.Show("Không có số liệu thanh toán ");
                    button2.Enabled = false;
                }
            }
            else
            {
                MessageBox.Show("Chưa nhập mã bệnh nhân");
            }

        }

        private void f_getDotdieutri(String mabn)
        {
            string sql = "select to_char(ngay,'dd/mm/yyyy hh24:mi') as ngay,mavaovien from " + user + ".benhandt where mabn=" + mabn +" order by ngayrv DESC";
            DataTable dtdt = new DataTable();
            dtdt = m.get_data(sql).Tables[0];
            if (dtdt !=null && dtdt.Rows.Count > 0)
            {
                cbNgayvv.DataSource = dtdt;                
                cbNgayvv.SelectedIndex = 0;
            }

        }

        private DataTable f_getThongtinDieuTri(String mavaovien)
        {
            DataTable thongtin = new DataTable();
            string sql = "select * from "+ user +".benhandt where mavaovien = "+ mavaovien;
            thongtin = m.get_data(sql).Tables[0];
            return thongtin;
        }


    }
}
