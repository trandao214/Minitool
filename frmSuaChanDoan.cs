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
    public partial class frmSuaChanDoan : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        private DataSet ds_phu = new DataSet();
        private string user = "",sql="", mabn="", ngayvao = "",loaibn="Ngoại trú",mavaovien="",thangvv="",ngayra="",maql="",thangrv= "", ngayrv="",makp="",c_chandoancu="",c_maicdcu="";

        private AutoCompleteStringCollection auto_cd = new AutoCompleteStringCollection();
        private AutoCompleteStringCollection auto_icd = new AutoCompleteStringCollection();
        public frmSuaChanDoan()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmSuaChanDoan_Load(object sender, EventArgs e)
        {
            //auto_chandan();
            this.ActiveControl = textBox1;
            textBox1.Focus();
            comboBox1.SelectedIndex = 0;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                mabn = textBox1.Text;
                if (!String.IsNullOrEmpty(mabn))
                {
                    LoadData();
                    string ngayvao = comboBox2.Text;
                    if (String.IsNullOrEmpty(ngayvao))
                    {
                        XoaThongtinKham();
                    }
                }
                else
                {
                    MessageBox.Show("Chưa nhập mã bệnh nhân");
                    XoaThongtinKham();
                }
                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            mabn = textBox1.Text;
            XoaThongtinKham();
            if (!String.IsNullOrEmpty(mabn))
            {
                LoadData();
                string ngayvao = comboBox2.Text;
                if (String.IsNullOrEmpty(ngayvao))
                {
                    XoaThongtinKham();
                }
                
            }
            else
            {
                MessageBox.Show("Chưa nhập mã bệnh nhân");
                XoaThongtinKham();
            }
        }


        private void txtMaICDChinh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string maicd = txtMaICDChinh.Text;
                string sql_icd = "select vviet from " + user + ".icd10 where cicd10='" + maicd.ToUpper() + "'";
                if (m.get_data(sql_icd).Tables[0].Rows.Count > 0)
                {
                    txtTenICDChinh.Text = m.get_data(sql_icd).Tables[0].Rows[0][0].ToString();
                    txtMaICDChinh.Text = maicd.ToUpper();
                    btnCapnhatICDChinh.Enabled = true;
                }
            }
           
        }

        private void comboBox2_TextChanged(object sender, EventArgs e)
        {
            ngayvao = comboBox2.Text;
            if (!String.IsNullOrEmpty(ngayvao))
            {
                thangvv = ngayvao.Replace("/", "").Substring(2, 2) + ngayvao.Replace("/", "").Substring(6, 2);
               
                if (loaibn == "Ngoại trú")
                {
                    mavaovien = m.get_data("select mavaovien from " + user + thangvv + ".benhanpk where mabn=" + mabn + " and to_char(ngay,'dd/mm/yyyy hh24:mi')='" + ngayvao + "'").Tables[0].Rows[0][0].ToString();
                    maql = m.get_data("select maql from " + user + thangvv + ".benhanpk where mabn=" + mabn + " and to_char(ngay,'dd/mm/yyyy hh24:mi')='" + ngayvao + "'").Tables[0].Rows[0][0].ToString();
                }
                else
                {
                    mavaovien = m.get_data("select mavaovien from " + user + ".benhandt where mabn=" + mabn + " and to_char(ngay,'dd/mm/yyyy hh24:mi')='" + ngayvao + "'").Tables[0].Rows[0][0].ToString();
                    maql = m.get_data("select maql from " + user + ".benhandt where mabn=" + mabn + " and to_char(ngay,'dd/mm/yyyy hh24:mi')='" + ngayvao + "'").Tables[0].Rows[0][0].ToString();
                }
                LoadThongtinKham(mabn, mavaovien, loaibn, ngayvao, maql);
            }
                
                
            
           
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
            loaibn = comboBox1.Text;
            if (!String.IsNullOrEmpty(mabn))
            {
                XoaThongtinKham();
                LoadData();
            }
            
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int index = dataGridView1.CurrentRow.Index;
            button4.Enabled = true;
            DataGridViewRow row = dataGridView1.Rows[index];
            txtMaICDKemtheo.Text = row.Cells["maicd"].Value.ToString();
            txtTenICDKemtheo.Text = row.Cells["chandoan"].Value.ToString();
        }

        private void auto_chandan()
        {
            string sql_cd = "select vviet from " + user + ".icd10";
            
            DataSet ds_chandoan = m.get_data(sql_cd);
            if(ds_chandoan.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds_chandoan.Tables[0].Rows)
                {
                    auto_cd.Add(r["vviet"].ToString());
                }
            }
            txtTenICDChinh.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenICDChinh.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenICDChinh.AutoCompleteCustomSource = auto_cd;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string chandoan = txtTenICDKemtheo.Text.Trim();
            string maicd = txtMaICDKemtheo.Text.Trim();

            int stt = 1;
            if (loaibn == "Ngoại trú")
            {
                string sql_stt = "select * from " + user + thangvv + ".cdkemtheo where maql=" + maql;
                DataSet ds_stt = m.get_data(sql_stt);
                if(ds_stt != null && ds_stt.Tables[0].Rows.Count > 0)
                {
                    stt = ds_stt.Tables[0].Rows.Count + 1;
                }
                bool tontai = CheckChanDoanKemTheo(maql,mavaovien ,maicd, loaibn);
                if (tontai)
                {
                    MessageBox.Show("Chẩn đoán đã có");
                    button3.Enabled = false;
                }
                else
                {
                    bool done = m.execute_data("insert into " + user + thangvv + ".cdkemtheo(idbv,id,maql,loai,chandoan,maicd,stt,ngayud,idform,loaiba,machineid) values(0," + maql + "," + maql + ",4,'" + chandoan + "','" + maicd + "'," + stt + ",'',0,3,'')");
                    if (done)
                    {                        
                        button3.Enabled = false;
                        LoadChuandoankemtheo(maql, "Ngoại trú", ngayvao);
                        //XoaThongTinDayCong(loaibn, mabn, maql, ngayvao, ngayra);
                        CapNhatICDBenhNhanDaKetThuc(loaibn, mavaovien, maql, maicd, chandoan, "kèm theo", "ins");

                    }
                }             
                

            }else
            {
                string sql_stt = "select * from " + user  + ".cdkemtheo where maql=" + maql;
                DataSet ds_stt = m.get_data(sql_stt);
                if (ds_stt != null && ds_stt.Tables[0].Rows.Count > 0)
                {
                    stt = ds_stt.Tables[0].Rows.Count + 1;
                }
                bool tontai = CheckChanDoanKemTheo(maql, mavaovien, maicd, loaibn);
                if (tontai)
                {
                    MessageBox.Show("Chẩn đoán đã có");
                    button3.Enabled = false;
                }
                else
                {
                    bool done = m.execute_data("insert into " + user  + ".cdkemtheo(id,maql,loai,chandoan,maicd,stt,ngayud,ghichu,idform,loaiba) values("+ maql + "," + maql + ",4,'" + chandoan + "','" + maicd + "'," + stt + ",'','',0,0)");
                    if (done)
                    {
                        

                        button3.Enabled = false;
                        LoadChuandoankemtheo(maql, loaibn, ngayvao);
                        //XoaThongTinDayCong(loaibn, mabn, maql, ngayvao, ngayra);
                        CapNhatICDBenhNhanDaKetThuc(loaibn, mavaovien, maql, maicd, chandoan, "kèm theo", "ins");

                    }
                }
            }
            
        }

        private void txtMaICDKemtheo_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                string maicd = txtMaICDKemtheo.Text;
                string sql_icd = "select vviet from " + user + ".icd10 where cicd10='" + maicd.ToUpper() + "'";
                if (m.get_data(sql_icd).Tables[0].Rows.Count > 0)
                {
                    txtTenICDKemtheo.Text = m.get_data(sql_icd).Tables[0].Rows[0][0].ToString();
                    txtMaICDKemtheo.Text = maicd.ToUpper();
                    button3.Enabled = true;
                    button4.Enabled = false;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string chandoan = txtTenICDKemtheo.Text.Trim();
            string maicd = txtMaICDKemtheo.Text.Trim();
            int index = dataGridView1.CurrentRow.Index;
            DataGridViewRow row = dataGridView1.Rows[index];
            string stt = row.Cells["stt"].Value.ToString();
            string loaikp = row.Cells["loaikp"].Value.ToString();
            string icd_maql = row.Cells["s_maql"].Value.ToString();
            
            if (loaibn == "Ngoại trú")
            {
                
                bool tontai = CheckChanDoanKemTheo(icd_maql, mavaovien, maicd, loaibn);
                if (tontai)
                {
                    bool del=m.execute_data("delete " + user + thangvv + ".cdkemtheo where maql=" + icd_maql + " and maicd='" + maicd + "' and stt=" + stt);
                    if (del)
                    {
                       
                        LoadChuandoankemtheo(maql, loaibn, ngayvao);
                        txtMaICDKemtheo.Text = "";
                        txtTenICDKemtheo.Text = "";
                        //XoaThongTinDayCong(loaibn, mabn, maql, ngayvao, ngayra);
                        CapNhatICDBenhNhanDaKetThuc(loaibn, mavaovien, maql, maicd, chandoan, "kèm theo", "del");
                        button4.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Xóa chẩn đoán kèm theo không thành công");
                    }
                    
                }
                


            }
            else
            {

                if (loaikp == "Nội trú")
                {
                    string sql_icd = "select * from " + user + ".cdkemtheo where maql=" + icd_maql + " and stt=" + stt + " and maicd='" + maicd + "'";

                    
                    DataSet ds_icd = m.get_data(sql_icd);
                    if(ds_icd != null && ds_icd.Tables[0].Rows.Count > 0)
                    {
                        bool del = m.execute_data("delete " + user  + ".cdkemtheo where maql=" + icd_maql + " and maicd='" + maicd + "' and stt=" + stt);
                        if (del)
                        {

                            LoadChuandoankemtheo(maql, loaibn, ngayvao);
                            txtMaICDKemtheo.Text = "";
                            txtTenICDKemtheo.Text = "";
                            //XoaThongTinDayCong(loaibn, mabn, maql, ngayvao, ngayra);
                            CapNhatICDBenhNhanDaKetThuc(loaibn, mavaovien, maql, maicd, chandoan, "kèm theo", "del");
                            CapNhatICDDichvu(mavaovien, maql, maicd, chandoan, "del");
                            f_updateXN(mavaovien, maql, maicd, chandoan, "", "", "del");
                            f_updateCDHA(mavaovien, maql, maicd, chandoan, "", "", "del");
                           
                            button4.Enabled = false;
                        }
                        else
                        {
                            MessageBox.Show("Xóa chẩn đoán kèm theo không thành công");
                        }
                    }
                }else
                {
                    string sql_icd = "select * from " + user + thangvv +".cdkemtheo where maql=" + icd_maql + " and stt=" + stt + " and maicd='" + maicd + "'";
                    
                    DataSet ds_icd = m.get_data(sql_icd);
                    if (ds_icd != null && ds_icd.Tables[0].Rows.Count > 0)
                    {
                        bool del = m.execute_data("delete " + user + thangvv + ".cdkemtheo where maql=" + icd_maql + " and maicd='" + maicd + "' and stt=" + stt);
                        if (del)
                        {

                            LoadChuandoankemtheo(maql, loaibn, ngayvao);
                            txtMaICDKemtheo.Text = "";
                            txtTenICDKemtheo.Text = "";
                            //XoaThongTinDayCong(loaibn, mabn, maql, ngayvao, ngayra);
                            CapNhatICDBenhNhanDaKetThuc(loaibn, mavaovien, maql, maicd, chandoan, "kèm theo", "del");
                            CapNhatICDDichvu(mavaovien, maql, maicd, chandoan, "del");
                            f_updateXN(mavaovien, maql, maicd, chandoan, "", "", "del");
                            f_updateCDHA(mavaovien, maql, maicd, chandoan, "", "", "del");
                            button4.Enabled = false;
                        }
                        else
                        {
                            MessageBox.Show("Xóa chẩn đoán kèm theo không thành công");
                        }
                    }
                }
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadData()
        {
            //XoaThongtinKham();
            string loaiba = comboBox1.Text;
            if (!String.IsNullOrEmpty(mabn))
            {
                sql = "select a.mabn as mabn, a.hoten as hoten, a.nam as nam,a.thon as thon,x.tenpxa as xa,q.tenquan as quan,t.tentt as tinh from " + user + ".btdbn a inner join "+ user + ".btdpxa x on a.maphuongxa = x.maphuongxa inner join " + user + ".btdquan q on a.maqu = q.maqu  inner join " + user + ".btdtt t on a.matt = t.matt where a.mabn=" + mabn ;
                DataSet ds_bn = m.get_data(sql);
                string[] nams = ds_bn.Tables[0].Rows[0]["nam"].ToString().Split('+');
                Array.Reverse(nams);
                if (ds_bn.Tables[0].Rows.Count > 0)
                {                    
                    txtHoten.Text = ds_bn.Tables[0].Rows[0]["hoten"].ToString();
                    string thon = ds_bn.Tables[0].Rows[0]["thon"].ToString();
                    string pxa = ds_bn.Tables[0].Rows[0]["xa"].ToString();
                    string quan = ds_bn.Tables[0].Rows[0]["quan"].ToString();
                    string tinh = ds_bn.Tables[0].Rows[0]["tinh"].ToString();
                    string diachi = "";
                    if (!String.IsNullOrEmpty(thon))
                    {
                        diachi = thon + ", " + pxa + ", " + quan + ", " + tinh;
                    }
                    else
                    {
                        diachi =  pxa + ", " + quan + ", " + tinh;
                    }
                    txtDiachi.Text = diachi;
                    switch (loaiba)
                    {
                        case "Ngoại trú":
                            
                            foreach (var nam in nams)
                            {
                               if (!String.IsNullOrEmpty(nam))
                                {
                                    string sql_ngt = "select to_char(ngay,'dd/mm/yyyy hh24:mi') as ngay from " + user + nam + ".benhanpk where mabn=" + mabn;
                                    DataSet ds_bnngtr = m.get_data(sql_ngt);
                                    if (ds_bnngtr != null)
                                    {
                                        if (ds_bnngtr.Tables[0].Rows.Count > 0)
                                        {
                                            foreach (DataRow d in ds_bnngtr.Tables[0].Rows)
                                            {
                                                comboBox2.Items.Add(d["ngay"]);
                                            }
                                        }
                                    }
                                    
                                }
                                
                            }
                            comboBox2.SelectedIndex = 0;
                            break;
                        case "Nội trú":
                            string sql_nt = "select to_char(ngay,'dd/mm/yyyy hh24:mi') as ngay from " + user +  ".benhandt where mabn=" + mabn +" order by mavaovien DESC";
                            DataSet ds_nt = m.get_data(sql_nt);
                            if (ds_nt != null)
                            {
                                if (ds_nt.Tables[0].Rows.Count > 0)
                                {
                                    foreach (DataRow d in ds_nt.Tables[0].Rows)
                                    {
                                        comboBox2.Items.Add(d["ngay"]);
                                    }
                                }
                            }
                            comboBox2.SelectedIndex = 0;
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy bệnh nhân");
                }
            }
                
        }

        private void btnCapnhatICDChinh_Click(object sender, EventArgs e)
        {
            string chandoanmoi = txtTenICDChinh.Text;
            string maicdmoi = txtMaICDChinh.Text;
            if (loaibn == "Ngoại trú")
            {
                bool done= m.execute_data("update " + user + thangvv + ".benhanpk set chandoan='" + chandoanmoi + "',maicd='" + maicdmoi + "' where mabn=" + mabn + " and mavaovien=" + mavaovien);
                if (done)
                {
                    //XoaThongTinDayCong(loaibn, mabn, maql, ngayvao, ngayra);
                    MessageBox.Show("Cập nhận chẩn đoán chính thành công");
                    btnCapnhatICDChinh.Enabled = false;
                }
                //update_Chidinh(mabn,c_chandoancu,c_maicdcu,chandoanmoi, maicdmoi, mavaovien, ngayvao, ngayra, loaibn);
            }
            else
            {
                bool done = false;

                done = m.execute_data("update " + user + ".benhandt set chandoan='" + chandoanmoi + "',maicd='" + maicdmoi + "' where mabn=" + mabn + " and mavaovien=" + mavaovien +" and maql="+ maql);
                m.execute_data("update " + user + ".nhapkhoa set chandoan='" + chandoanmoi + "',maicd='" + maicdmoi + "' where mabn=" + mabn + " and maql=" + maql);
                //MessageBox.Show(ngayrv);
                if (!String.IsNullOrEmpty(ngayrv))
                {
                    string id_nhapkhoa = m.get_data("select id from " + user + ".nhapkhoa where mabn=" + mabn + " and maql=" + maql).Tables[0].Rows[0]["id"].ToString();
                    done = m.execute_data("update " + user + ".xuatvien set chandoan='" + chandoanmoi + "',maicd='" + maicdmoi + "' where mabn=" + mabn + "  and maql=" + maql);
                    done = m.execute_data("update " + user + ".xuatkhoa set chandoan='" + chandoanmoi + "',maicd='" + maicdmoi + "' where id=" + id_nhapkhoa);
                }else
                {
                    m.execute_data("update " + user + ".hiendien set maicd='" + maicdmoi + "' where mabn=" + mabn + " and mavaovien=" + mavaovien + " and maql=" + maql);
                }
                
                if (done)
                {
                    MessageBox.Show("Cập nhận chẩn đoán chính thành công");
                    btnCapnhatICDChinh.Enabled = false;
                }
            }
            CapNhatICDBenhNhanDaKetThuc(loaibn, mavaovien, maql, maicdmoi, chandoanmoi, "chính");
            f_updateXN(mavaovien, maql,c_maicdcu,c_chandoancu, maicdmoi, chandoanmoi,"upd");
            update_Chidinh(mabn, c_chandoancu, c_maicdcu, chandoanmoi, maicdmoi, mavaovien, ngayvao, ngayra, loaibn);
            f_updateCDHA(mavaovien, maql, c_maicdcu, c_chandoancu, maicdmoi, chandoanmoi, "upd");


        }

        private void LoadThongtinKham(string mabn, string mavaovien, string loaibn, string ngayvao, string maql)
        {
            string sql_chinh = "";
            if(loaibn == "Ngoại trú")
            {
                 sql_chinh = "select a.chandoan as chandoan, a.maicd as maicd, to_char(a.ngayrv, 'dd/mm/yyyy hh24:mi') as ngayra,b.tenkp as tenkp, a.makp as makp from " + user + thangvv + ".benhanpk a inner join "+ user +".btdkp_bv b on a.makp=b.makp where mabn="+ mabn +" and mavaovien="+ mavaovien +" and to_char(ngay,'dd/mm/yyyy hh24:mi')='"+ ngayvao +"'";
                
            }
            else
            {
                 sql_chinh = "select a.chandoan as chandoan, a.maicd as maicd, to_char(a.ngayrv, 'dd/mm/yyyy hh24:mi') as ngayra,b.tenkp as tenkp, a.makp as makp from " + user  + ".benhandt a inner join " + user + ".btdkp_bv b on a.makp=b.makp where mabn=" + mabn + " and mavaovien=" + mavaovien + " and to_char(ngay,'dd/mm/yyyy hh24:mi')='" + ngayvao + "'";
                
            }

            DataSet ds_chinh = m.get_data(sql_chinh);
            c_chandoancu = ds_chinh.Tables[0].Rows[0]["chandoan"].ToString().Trim();
            c_maicdcu = ds_chinh.Tables[0].Rows[0]["maicd"].ToString().Trim();
            txtMaICDChinh.Text = ds_chinh.Tables[0].Rows[0]["maicd"].ToString();
            txtTenICDChinh.Text = ds_chinh.Tables[0].Rows[0]["chandoan"].ToString();
            txtKhoaphong.Text = ds_chinh.Tables[0].Rows[0]["tenkp"].ToString();
            textBox2.Text = ngayvao;
            ngayrv = ds_chinh.Tables[0].Rows[0]["ngayra"].ToString();
            ngayra = ds_chinh.Tables[0].Rows[0]["ngayra"].ToString();
            makp = ds_chinh.Tables[0].Rows[0]["makp"].ToString();
            if (String.IsNullOrEmpty(ngayra))
            {
                ngayra = DateTime.Now.ToString("dd/MM/yyyy hh:mm");
            }
            textBox3.Text = ngayra;
            thangrv = ngayra.Replace("/", "").Substring(2, 2) + ngayra.Replace("/", "").Substring(6, 2);
            LoadChuandoankemtheo(maql, loaibn, ngayvao);
        }
        private void XoaThongtinKham()
        {
            txtMaICDChinh.Text = "";
            txtTenICDChinh.Text = "";
            txtMaICDKemtheo.Text = "";
            txtTenICDKemtheo.Text = "";
            txtKhoaphong.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            comboBox2.Text = "";
            comboBox2.Items.Clear();

        }
        private void LoadChuandoankemtheo(string maql, string loaibn, string ngay)
        {
            string  sql_phu = "";
            
            if (loaibn == "Ngoại trú")
            {              
                sql_phu = "select a.chandoan as chandoan, a.maicd as maicd, a.stt as stt,a.maql as s_maql, 'Ngoại trú' as loaikp,b.tenkp as tenkp from " + user + thangvv + ".cdkemtheo a inner join (select bn.maql as maql,bn.makp as makp,kp.tenkp as tenkp from " + user + thangvv + ".benhanpk bn inner join " + user + ".btdkp_bv kp on bn.makp = kp.makp where bn.mavaovien=" + mavaovien + ") b on a.maql = b.maql where  a.maql=" + maql;

            }
            else
            {
                
                sql_phu = "select a.chandoan as chandoan, a.maicd as maicd, a.stt as stt,a.maql as s_maql, 'Nội trú' as loaikp,b.tenkp as tenkp from " + user + ".cdkemtheo a inner join (select bn.maql as maql,bn.makp as makp,kp.tenkp as tenkp from " + user  + ".benhandt bn inner join " + user + ".btdkp_bv kp on bn.makp = kp.makp where bn.mavaovien=" + mavaovien + ") b on a.maql = b.maql where  a.maql=" + maql + " union all select a.chandoan as chandoan , a.maicd as maicd, a.stt as stt,a.maql as s_mql, 'Ngoại trú' as loaikp,b.tenkp as tenkp from "+ user + thangvv +".cdkemtheo a inner join (select bn.maql as maql,bn.makp as makp,kp.tenkp as tenkp from "+ user + thangvv +".benhanpk bn inner join "+ user +".btdkp_bv kp on bn.makp = kp.makp where bn.mavaovien="+ mavaovien +") b on a.maql = b.maql where a.maql in (select maql from "+ user + thangvv +".benhanpk where mavaovien="+ mavaovien +")";
                
            }
            ds_phu = m.get_data(sql_phu);
            dataGridView1.DataSource = ds_phu.Tables[0];
        }

        private bool CheckChanDoanKemTheo(string maql,string mavaovien, string maicd, string loaibn)
        {
            bool tontai = false;
            string sql_cdkemtheo = "";
            if(loaibn == "Ngoại trú")
            {
                sql_cdkemtheo = "select * from " + user + thangvv + ".cdkemtheo where maql=" + maql + " and maicd='" + maicd + "'";
            }
            else
            {
                sql_cdkemtheo = "select maicd,chandoan from " + user + ".cdkemtheo where maql=" + maql + " and maicd='" + maicd + "' union all select maicd,chandoan from "+ user + thangvv +".cdkemtheo where maql in (select maql from "+ user + thangvv +".benhanpk where mavaovien="+ mavaovien +") and maicd='"+ maicd +"'";
            }
            DataSet ds_cdkemtheo = m.get_data(sql_cdkemtheo);
            if(ds_cdkemtheo != null && ds_cdkemtheo.Tables[0].Rows.Count > 0)
            {
                tontai = true;
            }
            return tontai;
        }
        private void CapNhatICDBenhNhanDaKetThuc(string loaibn, string mavaovien, string maql, string maicd, string chandoan, string loaiicd = "chính", string eve ="")
        {
            DataSet ds_chandoan = m.get_data("select maicd,chandoan from " + user + thangvv + ".benhanpk where mabn=" + mabn + " and mavaovien=" + mavaovien);
            string chandoancu = ds_chandoan.Tables[0].Rows[0]["chandoan"].ToString().Trim();
            string maicdcu = ds_chandoan.Tables[0].Rows[0]["maicd"].ToString().Trim();
            
            string sql_vm38ll = "select id,chandoan,maicd from " + user + thangrv + ".v_m38ll where mavaovien=" + mavaovien + " and mabn=" + mabn + " and to_char(ngayra,'dd/mm/yyyy hh24:mi')='" + ngayra + "'";
            DataSet m38 = m.get_data(sql_vm38ll);
            if (m38 != null && m38.Tables[0].Rows.Count > 0)
            {
                string chandoan_m38 = m38.Tables[0].Rows[0]["chandoan"].ToString().Trim();
                string maicd_m38 = m38.Tables[0].Rows[0]["maicd"].ToString().Trim();                
                if (loaiicd == "chính")
                {
                    if (chandoan_m38.Substring(0, chandoancu.Length) == chandoancu)
                    {
                       chandoan_m38 = chandoan + chandoan_m38.Replace(chandoan_m38.Substring(0, chandoancu.Length), "");
                    }
                    if (maicdcu.Length < maicd_m38.Length && maicd_m38.Substring(0, maicdcu.Length) == maicdcu)
                    {
                        maicd_m38 = chandoan + maicd_m38.Replace(maicd_m38.Substring(0, chandoancu.Length), "");
                    }
                }else{
                    switch (eve) {
                        case "ins":
                            if(maicd_m38.Length -1 == maicd_m38.LastIndexOf(";"))
                            {
                                maicd_m38 = maicd_m38 + maicd + ";";
                            }else
                            {
                                maicd_m38 = maicd_m38 +";"+ maicd + ";";
                            }
                            if (chandoan_m38.Length - 1 == chandoan_m38.LastIndexOf(";"))
                            {
                                chandoan_m38 = chandoan_m38 + chandoan + ";";
                            }
                            else
                            {
                                chandoan_m38 = chandoan_m38 + ";" + chandoan + ";";
                            }

                            break;
                        case "del":
                            bool tontai  = CheckChanDoanKemTheo(maql, mavaovien, maicd, loaibn);
                            if (!tontai)
                            {
                                if (maicd_m38.Contains(maicd + ";"))
                                {
                                    maicd_m38 = maicd_m38.Replace(maicd + ";", "");
                                }else if (maicd_m38.Contains(maicd))
                                {
                                    maicd_m38 = maicd_m38.Replace(maicd, "");
                                }

                                if (chandoan_m38.Contains(chandoan + ";"))
                                {
                                    chandoan_m38 = chandoan_m38.Replace(chandoan + ";", "");
                                }
                                else if (chandoan_m38.Contains(chandoan))
                                {
                                    chandoan_m38 = chandoan_m38.Replace(chandoan, "");
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }                            
                //m.execute_data("update " + user + thangrv + ".v_m38ll set ngayqt='',done=0,gui=0,maicd = '"+ maicd_m38 + "', chandoan = '"+ chandoan_m38 + "' where id = " + m38.Tables[0].Rows[0][0].ToString());
            }

            if (loaibn == "Nội trú")
            {
                
                string sql_thvp = "select id,chandoan,maicd from " + user + thangrv + ".v_thvpll where mavaovien=" + mavaovien + " and mabn=" + mabn + " and to_char(ngayra,'dd/mm/yyyy hh24:mi')='" + ngayra + "'";
                DataSet ds_thvp = m.get_data(sql_thvp);
                if (ds_thvp != null && ds_thvp.Tables[0].Rows.Count > 0)
                {
                    string chandoan_thvp = ds_thvp.Tables[0].Rows[0]["chandoan"].ToString();
                    string maicd_thvp = ds_thvp.Tables[0].Rows[0]["maicd"].ToString();
                    
                    if (loaiicd == "chính")
                    {
                        if(maicdcu == maicd_thvp.Substring(0, maicdcu.Length))
                        {
                            maicd_thvp = maicd + maicd_thvp.Replace(maicd_thvp.Substring(0, maicdcu.Length), "");
                        }
                        if (chandoancu == chandoan_thvp.Substring(0, chandoancu.Length))
                        {
                            chandoan_thvp = chandoan + chandoan_thvp.Replace(chandoan_thvp.Substring(0, chandoancu.Length), "");
                        }

                    }
                    else
                    {
                        switch (eve)
                        {
                            case "ins":
                                if (maicd_thvp.Length - 1 == maicd_thvp.LastIndexOf(";"))
                                {
                                    maicd_thvp = maicd_thvp + maicd + ";";
                                }
                                else
                                {
                                    maicd_thvp = maicd_thvp + ";" + maicd + ";";
                                }
                                if (chandoan_thvp.Length - 1 == chandoan_thvp.LastIndexOf(";"))
                                {
                                    chandoan_thvp = chandoan_thvp + chandoan + ";";
                                }
                                else
                                {
                                    chandoan_thvp = chandoan_thvp + ";" + chandoan + ";";
                                }

                                break;
                            case "del":
                                bool tontai = CheckChanDoanKemTheo(maql, mavaovien, maicd, loaibn);
                                if (!tontai)
                                {
                                    if (maicd_thvp.Contains(maicd + ";"))
                                    {
                                        maicd_thvp = maicd_thvp.Replace(maicd + ";", "");
                                    }
                                    else if (maicd_thvp.Contains(maicd))
                                    {
                                        maicd_thvp = maicd_thvp.Replace(maicd, "");
                                    }

                                    if (chandoan_thvp.Contains(chandoan + ";"))
                                    {
                                        chandoan_thvp = chandoan_thvp.Replace(chandoan + ";", "");
                                    }
                                    else if (chandoan_thvp.Contains(chandoan))
                                    {
                                        chandoan_thvp = chandoan_thvp.Replace(chandoan, "");
                                    }
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    m.execute_data("update " + user + thangrv + ".v_thvpll set maicd = '" + maicd_thvp + "', chandoan = '" + chandoan_thvp + "' where id = " + ds_thvp.Tables[0].Rows[0][0].ToString());
                }
            }
        }

        private void CapNhatICDDichvu(string mavaovien, string maql, string maicd, string chandoan, string eve = "del")

        {
            
            bool tontai = CheckChanDoanKemTheo(maql, mavaovien, maicd, loaibn);
            string table = "";
            if (loaibn == "Ngoại trú")
            {
                table = user + thangvv + ".benhanpk";
            }
            else
            {
                table = user +".benhandt";
            }
            if (!tontai)
            {
                string sql_icd = "select * from " + table + " where mabn="+ mabn +" and mavaovien=" + mavaovien + " and maql=" + maql + " and maicd='" + maicd + "'";

                DataSet ds_icd = m.get_data(sql_icd);
                if (ds_icd == null || ds_icd.Tables[0].Rows.Count == 0)
                {
                    string sql_chidinh = "",sql_xuatsd="", sql_tienthuoc="";
                    if(thangvv == thangrv)
                    {
                        sql_chidinh = "select id,chandoan,maicd,to_char(ngay,'mmyy') as thang from " + user + thangvv + ".v_chidinh where mabn=" + mabn + " and mavaovien=" + mavaovien + " and makp='" + makp + "'";
                        sql_xuatsd = "select id,maicd,to_char(ngay,'mmyy') as thang from " + user + thangvv + ".d_xuatsdll where mabn=" + mabn + " and mavaovien=" + mavaovien + " and makhoa in (select id from " + user + ".d_duockp where makp='" + makp + "')";
                        sql_tienthuoc = "select id,maicd,to_char(ngay,'mmyy') as thang from " + user + thangvv + ".d_tienthuoc where mabn=" + mabn + " and mavaovien=" + mavaovien + " and makp in (select id from " + user + ".d_duockp where makp='" + makp + "')";
                    }
                    else
                    {
                        sql_chidinh = "select id,chandoan,maicd,to_char(ngay,'mmyy') as thang from " + user + thangvv + ".v_chidinh where mabn=" + mabn + " and mavaovien=" + mavaovien + " and makp='" + makp + "' union all select id,chandoan,maicd,to_char(ngay,'mmyy') as thang from " + user + thangrv + ".v_chidinh where mabn = " + mabn + " and mavaovien = " + mavaovien + " and makp = '" + makp + "'";
                        sql_xuatsd = "select id,maicd,to_char(ngay,'mmyy') as thang from " + user + thangvv + ".d_xuatsdll where mabn=" + mabn + " and mavaovien=" + mavaovien + " and makhoa in (select id from " + user + ".d_duockp where makp='" + makp + "') union all select id,maicd,to_char(ngay,'mmyy') as thang from " + user + thangrv + ".d_xuatsdll where mabn=" + mabn + " and mavaovien=" + mavaovien + " and makhoa in (select id from " + user + ".d_duockp where makp='" + makp + "')";
                        sql_tienthuoc = "select id,maicd,to_char(ngay,'mmyy') as thang from " + user + thangvv + ".d_tienthuoc where mabn=" + mabn + " and mavaovien=" + mavaovien + " and makp in (select id from " + user + ".d_duockp where makp='" + makp + "') union all select id,maicd,to_char(ngay,'mmyy') as thang from " + user + thangrv + ".d_tienthuoc where mabn=" + mabn + " and mavaovien=" + mavaovien + " and makp in (select id from " + user + ".d_duockp where makp='" + makp + "')";
                    }
                    DataSet ds_chidinh = m.get_data(sql_chidinh);
                    DataSet ds_xuatsd = m.get_data(sql_xuatsd);
                    DataSet ds_tienthuoc = m.get_data(sql_tienthuoc);
                    if (ds_chidinh != null && ds_chidinh.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow r in ds_chidinh.Tables[0].Rows)
                        {
                            string s_maicd = r["maicd"].ToString();
                            string s_chandoan = r["chandoan"].ToString();
                            string s_id = r["id"].ToString();
                            string s_thang = r["thang"].ToString();
                            string s_chandoanmoi = "", s_maicdmoi = "";
                            switch (eve)
                            {
                                case "del":
                                    if (s_maicd.Contains(maicd + ";"))
                                    {
                                        s_maicdmoi = s_maicd.Replace(maicd + ";", "");
                                    }
                                    else if (s_maicd.Contains(maicd))
                                    {
                                        s_maicdmoi = s_maicd.Replace(maicd, "");
                                    }

                                    if (s_chandoan.Contains(chandoan + ";"))
                                    {
                                        s_chandoanmoi = s_chandoan.Replace(chandoan + ";", "");
                                    }
                                    else if (s_chandoan.Contains(chandoan))
                                    {
                                        s_chandoanmoi = s_chandoan.Replace(chandoan, "");
                                    }
                                    if (s_maicdmoi != s_maicd)
                                    {
                                        m.execute_data("update " + user + s_thang + ".v_chidinh set maicd='" + s_maicdmoi + "', chandoan='" + s_chandoanmoi + "' where id=" + s_id);
                                    }
                                    
                                    break;
                                default:
                                    break;
                            }
                        }
                    }

                    if (ds_xuatsd != null && ds_xuatsd.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow r in ds_xuatsd.Tables[0].Rows)
                        {
                            string s_maicd = r["maicd"].ToString();
                            string s_id = r["id"].ToString();
                            string s_thang = r["thang"].ToString();
                            string  s_maicdmoi = "";
                            switch (eve)
                            {
                                case "del":
                                    if (s_maicd.Contains(maicd + ";"))
                                    {
                                        s_maicdmoi = s_maicd.Replace(maicd + ";", "");
                                    }
                                    else if (s_maicd.Contains(maicd))
                                    {
                                        s_maicdmoi = s_maicd.Replace(maicd, "");
                                    }
                                    if (s_maicdmoi != s_maicd)
                                    {
                                        m.execute_data("update " + user + s_thang + ".d_xuatsdll set maicd='" + s_maicdmoi + "' where id=" + s_id);
                                    }

                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                    if (ds_tienthuoc != null && ds_tienthuoc.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow r in ds_tienthuoc.Tables[0].Rows)
                        {
                            string s_maicd = r["maicd"].ToString();
                            string s_id = r["id"].ToString();
                            string s_thang = r["thang"].ToString();
                            string s_maicdmoi = "";
                            switch (eve)
                            {
                                case "del":
                                    if (s_maicd.Contains(maicd + ";"))
                                    {
                                        s_maicdmoi = s_maicd.Replace(maicd + ";", "");
                                    }
                                    else if (s_maicd.Contains(maicd))
                                    {
                                        s_maicdmoi = s_maicd.Replace(maicd, "");
                                    }
                                    if (s_maicdmoi != s_maicd)
                                    {
                                        m.execute_data("update " + user + s_thang + ".d_tienthuoc set maicd='" + s_maicdmoi + "' where id=" + s_id);
                                    }

                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }
            }
        }

        private void f_updateXN(string mavaovien, string maql, string maicd, string chandoan,string maicdmoi, string chandoanmoi, string eve = "del")
        {
            String sqlxn = "";
            if (thangvv == thangrv)
            {
                sqlxn = "select id,maicd,chandoan,to_char(ngaychidinh,'mmyy') as thang from " + user + thangvv + ".xn_phieu_chitiet where id in (select id from " + user + thangvv + ".xn_phieu where mavaovien=" + mavaovien + " and maql=" + maql + ")";
            }
            else
            {
                sqlxn = "select id,maicd,chandoan,to_char(ngaychidinh,'mmyy') as thang from " + user + thangvv + ".xn_phieu_chitiet where id in (select id from " + user + thangvv + ".xn_phieu where mavaovien=" + mavaovien + " and maql=" + maql + ") union all select id,maicd,chandoan,to_char(ngaychidinh,'mmyy') as thang from " + user + thangrv + ".xn_phieu_chitiet where id in (select id from " + user + thangrv + ".xn_phieu where mavaovien=" + mavaovien + " and maql=" + maql + ")";
            }
            
            DataTable dtxn = new DataTable();
            dtxn = m.get_data(sqlxn).Tables[0];
           
            if(dtxn != null && dtxn.Rows.Count > 0)
            {
                foreach (DataRow r in dtxn.Rows)
                {
                    string s_maicd = r["maicd"].ToString();
                    string s_chandoan = r["chandoan"].ToString();
                    string s_id = r["id"].ToString();
                    string s_thang = r["thang"].ToString();
                    string s_maicdmoi = "",s_chandoanmoi="";
                    switch (eve)
                    {
                        case "del":
                            if (s_maicd.Contains(maicd + ";"))
                            {
                                s_maicdmoi = s_maicd.Replace(maicd + ";", "");
                            }
                            else if (s_maicd.Contains(maicd))
                            {
                                s_maicdmoi = s_maicd.Replace(maicd, "");
                            }
                            if (s_maicdmoi != s_maicd)
                            {
                                m.execute_data("update " + user + s_thang + ".xn_phieu_chitiet set maicd='" + s_maicdmoi + "' where id=" + s_id);
                            }

                            if (s_chandoan.Contains(chandoan + ";"))
                            {
                                s_chandoanmoi = s_chandoan.Replace(chandoan + ";", "");
                            }
                            else if (s_chandoan.Contains(chandoan))
                            {
                                s_chandoanmoi = s_maicd.Replace(chandoan, "");
                            }
                            if (s_chandoanmoi != s_chandoan)
                            {
                                m.execute_data("update " + user + s_thang + ".xn_phieu_chitiet set maicd='" + s_chandoanmoi + "' where id=" + s_id);
                            }
                            break;
                        case "upd":
                            if (s_maicd.Contains(maicd))
                            {
                                s_maicdmoi = s_maicd.Replace(maicd, maicdmoi);
                            }else
                            {
                                if (String.IsNullOrEmpty(s_maicdmoi))
                                {
                                    s_maicdmoi = maicdmoi;
                                }
                                else
                                {
                                    s_maicdmoi += ";" + maicdmoi;
                                }
                                
                            }
                            if (s_chandoan.Contains(chandoan))
                            {
                                s_chandoanmoi = s_chandoan.Replace(chandoan, chandoanmoi);
                            }
                            else
                            {
                                if (String.IsNullOrEmpty(s_chandoanmoi))
                                {
                                    s_chandoanmoi = chandoanmoi;
                                }
                                else
                                {
                                    s_chandoanmoi += ";" + chandoanmoi;
                                }

                            }
                            if (s_maicdmoi != s_maicd)
                            {
                                m.execute_data("update " + user + s_thang + ".xn_phieu_chitiet set maicd='" + s_maicdmoi + "' where id=" + s_id);
                            }
                            if (s_chandoanmoi != s_chandoan)
                            {
                                m.execute_data("update " + user + s_thang + ".xn_phieu_chitiet set chandoan='" + s_chandoanmoi + "' where id=" + s_id);
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
        }


        private void f_updateCDHA(string mavaovien, string maql, string maicd, string chandoan, string maicdmoi, string chandoanmoi, string eve = "del")
        {
            String sqlxn = "";
            if (thangvv == thangrv)
            {
                sqlxn = "select id,maicd,chandoan,to_char(ngaychidinh,'mmyy') as thang from " + user + thangvv + ".xn_phieu_chitiet where id in (select id from " + user + thangvv + ".xn_phieu where mavaovien=" + mavaovien + " and maql=" + maql + ")";
            }
            else
            {
                sqlxn = "select id,maicd,chandoan,to_char(ngaychidinh,'mmyy') as thang from " + user + thangvv + ".xn_phieu_chitiet where id in (select id from " + user + thangvv + ".xn_phieu where mavaovien=" + mavaovien + " and maql=" + maql + ") union all select id,maicd,chandoan,to_char(ngaychidinh,'mmyy') as thang from " + user + thangrv + ".xn_phieu_chitiet where id in (select id from " + user + thangrv + ".xn_phieu where mavaovien=" + mavaovien + " and maql=" + maql + ")";
            }

            DataTable dtxn = new DataTable();
            dtxn = m.get_data(sqlxn).Tables[0];

            if (dtxn != null && dtxn.Rows.Count > 0)
            {
                foreach (DataRow r in dtxn.Rows)
                {
                    string s_maicd = r["maicd"].ToString();
                    string s_chandoan = r["chandoan"].ToString();
                    string s_id = r["id"].ToString();
                    string s_thang = r["thang"].ToString();
                    string s_maicdmoi = "", s_chandoanmoi = "";
                    switch (eve)
                    {
                        case "del":
                            if (s_maicd.Contains(maicd + ";"))
                            {
                                s_maicdmoi = s_maicd.Replace(maicd + ";", "");
                            }
                            else if (s_maicd.Contains(maicd))
                            {
                                s_maicdmoi = s_maicd.Replace(maicd, "");
                            }
                            if (s_maicdmoi != s_maicd)
                            {
                                m.execute_data("update " + user + s_thang + ".xn_phieu_chitiet set maicd='" + s_maicdmoi + "' where id=" + s_id);
                            }

                            if (s_chandoan.Contains(chandoan + ";"))
                            {
                                s_chandoanmoi = s_chandoan.Replace(chandoan + ";", "");
                            }
                            else if (s_chandoan.Contains(chandoan))
                            {
                                s_chandoanmoi = s_maicd.Replace(chandoan, "");
                            }
                            if (s_chandoanmoi != s_chandoan)
                            {
                                m.execute_data("update " + user + s_thang + ".xn_phieu_chitiet set maicd='" + s_chandoanmoi + "' where id=" + s_id);
                            }
                            break;
                        case "upd":
                            if (s_maicd.Contains(maicd))
                            {
                                s_maicdmoi = s_maicd.Replace(maicd, maicdmoi);
                            }
                            else
                            {
                                if (String.IsNullOrEmpty(s_maicdmoi))
                                {
                                    s_maicdmoi = maicdmoi;
                                }
                                else
                                {
                                    s_maicdmoi += ";" + maicdmoi;
                                }

                            }
                            if (s_chandoan.Contains(chandoan))
                            {
                                s_chandoanmoi = s_chandoan.Replace(chandoan, chandoanmoi);
                            }
                            else
                            {
                                if (String.IsNullOrEmpty(s_chandoanmoi))
                                {
                                    s_chandoanmoi = chandoanmoi;
                                }
                                else
                                {
                                    s_chandoanmoi += ";" + chandoanmoi;
                                }

                            }
                            if (s_maicdmoi != s_maicd)
                            {
                                m.execute_data("update " + user + s_thang + ".xn_phieu_chitiet set maicd='" + s_maicdmoi + "' where id=" + s_id);
                            }
                            if (s_chandoanmoi != s_chandoan)
                            {
                                m.execute_data("update " + user + s_thang + ".xn_phieu_chitiet set chandoan='" + s_chandoanmoi + "' where id=" + s_id);
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
        }
        private void XoaThongTinDayCong(string loaibn,string mabn, string maql, string ngayvao, string ngayra)
        {
            
            string sql_m38 = "", sql_xml = "";
            sql_m38 = "select id from " + user + thangrv + ".v_m38ll where mabn=" + mabn + " and maql=" + maql +" and to_char(ngayra,'dd/mm/yyyy hh24:mi')='"+ ngayra +"'";
            sql_xml = "select ma_lk from " + user + thangrv + ".m_xml1 where mabn=" + mabn + " and maql=" + maql + " and to_char(ngayra,'dd/mm/yyyy hh24:mi')='" + ngayra + "'";
            DataSet ds_m38 = m.get_data(sql_m38);
            DataSet ds_xml = m.get_data(sql_xml);
            if (ds_m38 != null && ds_m38.Tables[0].Rows.Count > 0)
            {
                string id = ds_m38.Tables[0].Rows[0][0].ToString();
                m.execute_data("update " + user + thangrv + ".v_m38ll set ngayqt='',done=0,gui=0 where id=" + id);
                string sql_bhytxml = "select * from " + user + "xml" + thangrv + ".bhytxml where id=" + id;
                DataSet ds_bhytxml = m.get_data(sql_bhytxml);
                if (ds_bhytxml != null && ds_bhytxml.Tables[0].Rows.Count > 0)
                {
                    m.execute_data("delete " + user + "xml" + thangrv + ".bhytxml where id=" + id);
                }
            }
            if (ds_xml != null && ds_xml.Tables[0].Rows.Count > 0)
            {
                string ma_lk = ds_xml.Tables[0].Rows[0][0].ToString();
                string xml1 = "select * from " + user + thangrv + ".m_xml1 where ma_lk=" + ma_lk;
                string xml2 = "select * from " + user + thangrv + ".m_xml2 where ma_lk=" + ma_lk;
                string xml3 = "select * from " + user + thangrv + ".m_xml3 where ma_lk=" + ma_lk;
                string xml4 = "select * from " + user + thangrv + ".m_xml4 where ma_lk=" + ma_lk;
                string xml5 = "select * from " + user + thangrv + ".m_xml5 where ma_lk=" + ma_lk;
                if (m.get_data(xml5) != null && m.get_data(xml5).Tables[0].Rows.Count > 0)
                {
                    m.execute_data("delete " + user + thangrv + ".m_xml5 where ma_lk=" + ma_lk);
                }
                if (m.get_data(xml4) != null && m.get_data(xml4).Tables[0].Rows.Count > 0)
                {
                    m.execute_data("delete " + user + thangrv + ".m_xml4 where ma_lk=" + ma_lk);
                }
                if (m.get_data(xml3) != null && m.get_data(xml3).Tables[0].Rows.Count > 0)
                {
                    m.execute_data("delete " + user + thangrv + ".m_xml3 where ma_lk=" + ma_lk);
                }
                if (m.get_data(xml2) != null && m.get_data(xml2).Tables[0].Rows.Count > 0)
                {
                    m.execute_data("delete " + user + thangrv + ".m_xml2 where ma_lk=" + ma_lk);
                }
                if (m.get_data(xml1) != null && m.get_data(xml1).Tables[0].Rows.Count > 0)
                {
                    m.execute_data("delete " + user + thangrv + ".m_xml1 where ma_lk=" + ma_lk);
                }
                        
            }
        }
        
        private void update_Chidinh(string mabn,string chandoancu,string maicdcu,string chandoanmoi,string maicdmoi,string mavaovien, string ngayvao, string ngayra, string loaibn)
        {
            string sql = "",thangrv1= thangrv;
            DataTable ds_chidinh = new DataTable();
            DataTable ds_chidinh_vv = new DataTable();
            DataTable ds_chidinh_rv = new DataTable();
            bool kethuc = checkKetThuc(mabn, mavaovien, loaibn);
            if (thangrv == thangvv)
            {
                sql = "select * from " + user + thangvv + ".v_chidinh where mabn=" + mabn + " and mavaovien=" + mavaovien;
                ds_chidinh = m.get_data(sql).Tables[0];
                foreach (DataRow r in ds_chidinh.Rows)
                {
                    string id = r["id"].ToString();
                    string icd = r["maicd"].ToString();
                    string chandoan = r["chandoan"].ToString();
                    if (chandoancu.Length < chandoan.Length && chandoan.Substring(0, chandoancu.Length) == chandoancu)
                    {
                        chandoan = chandoanmoi + chandoan.Replace(chandoan.Substring(0, chandoancu.Length), "");
                    }
                    
                    m.execute_data("update "+ user + thangvv +".v_chidinh set maicd='"+ maicdmoi + "',chandoan ='"+ chandoan +"' where id ="+ id );
                }
            }
            else
            {
                ds_chidinh_vv = m.get_data("select * from " + user + thangvv + ".v_chidinh where mabn=" + mabn + " and mavaovien=" + mavaovien).Tables[0];
                foreach (DataRow r1 in ds_chidinh_vv.Rows)
                {
                    string id = r1["id"].ToString();
                    string icd = r1["maicd"].ToString();
                    string chandoan = r1["chandoan"].ToString();
                    if (chandoan.Substring(0, chandoancu.Length) == chandoancu)
                    {
                        chandoan = chandoanmoi + chandoan.Replace(chandoan.Substring(0, chandoancu.Length), "");
                    }

                    m.execute_data("update " + user + thangvv + ".v_chidinh set maicd='" + maicdmoi + "',chandoan ='" + chandoan + "' where id =" + id);
                }
                if (!kethuc)
                {
                    thangrv1 = DateTime.Now.ToString("MMyy");
                }
                ds_chidinh_rv = m.get_data("select * from " + user + thangrv1 + ".v_chidinh where mabn=" + mabn + " and mavaovien=" + mavaovien).Tables[0];
                foreach (DataRow r2 in ds_chidinh_rv.Rows)
                {
                    string id = r2["id"].ToString();
                    string icd = r2["maicd"].ToString();
                    string chandoan = r2["chandoan"].ToString();
                    if (chandoan.Substring(0, chandoancu.Length) == chandoancu)
                    {
                        chandoan = chandoanmoi + chandoan.Replace(chandoan.Substring(0, chandoancu.Length), "");
                    }

                    m.execute_data("update " + user + thangrv1 + ".v_chidinh set maicd='" + maicdmoi + "',chandoan ='" + chandoan + "' where id =" + id);
                }
            }
            
        }

        private bool checkKetThuc(string mabn, string mavaovien, string loaibn)
        {
            bool kethuc = false;
            if(loaibn == "Ngoại trú")
            {
                DataTable inchiphi = m.get_data("select * from " + user + thangvv + ".inchiphipk where mavaovien=" + mavaovien).Tables[0];
                if(inchiphi.Rows.Count > 0)
                {
                    kethuc = true;
                }
            }else
            {
                DataTable kt = m.get_data("select * from "+ user +".benhandt where mabn="+ mabn +" and mavaovien="+ mavaovien +" and ngayrv is not null").Tables[0];
                if (kt.Rows.Count > 0)
                {
                    kethuc = true;
                }
            }
            return kethuc;
        }
    }
}
