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
    
    public partial class frmPTTT : DevComponents.DotNetBar.Office2007Form
    {
        private static LibHIS.AccessData m;
        private DataSet ds = new DataSet();
        string user = "", mabn="", strNgay="",l_mamau,l_ngay, task="",s_makpmoi="",s_madoituong="",strMamau="";
        private long l_id, l_mavv, l_maql, l_idkhoa;
        private DataTable dtbs, ttpttt;
        private AutoCompleteStringCollection auto_bs= new AutoCompleteStringCollection();
        private AutoCompleteStringCollection auto_mau = new AutoCompleteStringCollection();
        private AutoCompleteStringCollection auto_cd = new AutoCompleteStringCollection();
        public frmPTTT()
        {
            InitializeComponent();
            m = Program.dal;
            user = m.user;
        }

        private void frmPTTT_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtMaBN;
            txtMaBN.Focus();
            cbNguoiBenh.SelectedIndex = 0;
            dtbs = m.get_data("select ma,hoten from " + user + ".dmbs where nhom not in (" + LibHIS.Constant.nghiviec + ") order by ma").Tables[0];
            cbTenThucTe.DisplayMember = "TEN";
            cbTenThucTe.ValueMember = "MA";
            f_AutoComplete_bs();
            f_AutoComplete_pttt();
            f_AutoComplete_cd();
            cbPhuongphap.DisplayMember = "TEN";
            cbPhuongphap.ValueMember = "MA";
            cbPhuongphap.DataSource = m.get_data("select * from " + user + ".dmmete order by ma").Tables[0];

            cbDoituong.DisplayMember = "DOITUONG";
            cbDoituong.ValueMember = "MADOITUONG";
            cbDoituong.DataSource = m.get_data("select * from " + user + ".doituong order by madoituong").Tables[0];
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTenBSChiDinh_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDanhSach_Click(object sender, EventArgs e)
        {
            frmDsPttt f = new frmDsPttt();
            f.ShowDialog();
            f.ShowInTaskbar = false;
        }

        private void txtMaBN_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                mabn = txtMaBN.Text.Trim();
                thongtin_bn();
                emty_object();
                load_treeView();
            }
        }

        private void trDspttt_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Action == TreeViewAction.ByMouse)
            {
                emty_object();
                try
                {
                    string s = e.Node.FullPath.Trim();
                    
                    int iPos = s.IndexOf("/");
                    strNgay = s.Substring(iPos - 2, 16);
                    strMamau = s.Substring(16 + iPos - 2 + 1);
                    l_id = long.Parse(e.Node.Tag.ToString());
                    load_pttt(strNgay, s.Substring(16 + iPos - 2 + 1));
                    //ena_object(false);
                    btnSua.Enabled = true;
                }
                catch { }
            }
        }
        private void load_pttt(String s_ngay, String s_mamau)
        {
            if (string.IsNullOrEmpty(s_ngay)) return;
            string s_sql = "", s_ngaykt = "";
            l_mamau = s_mamau;
            l_ngay = s_ngay;
            s_sql = "select * from " + user + m.mmyy(s_ngay) + ".pttt where to_char(ngay,'dd/mm/yyyy hh24:mi')='" + s_ngay + "' and mabn='" + mabn + "' and mamau='" + s_mamau + "' and id=" + l_id;
            ttpttt = m.get_data(s_sql).Tables[0];
            foreach (DataRow r in m.get_data(s_sql).Tables[0].Rows)
            {
                l_mavv = long.Parse(r["mavaovien"].ToString());
                l_maql = long.Parse(r["maql"].ToString());
                l_idkhoa = long.Parse(r["idkhoa"].ToString());
                s_ngay = Utility.DateToString("dd/MM/yyyy HH:mm", DateTime.Parse(r["ngay"].ToString()));
                if (r["ngaykt"].ToString() != "") s_ngaykt = Utility.DateToString("dd/MM/yyyy HH:mm", DateTime.Parse(r["ngaykt"].ToString()));
                else s_ngaykt = s_ngay;
                msNgayBD.Text = s_ngay.Substring(0, 10);
                msGioBD.Text = s_ngay.Substring(11);
                msNGayKT.Text = s_ngaykt.Substring(0, 10);
                msGioKT.Text = s_ngaykt.Substring(11);
                txtMaCDTruoc.Text = r["MAICDT"].ToString();
                txtTenCDTruoc.Text = r["CHANDOANT"].ToString();
                txtMaCDSau.Text = r["MAICDS"].ToString();
                txtTenCDSau.Text = r["CHANDOANS"].ToString();
                load_dmkp();
                cbKhoaPhong.SelectedValue = r["makp"].ToString();
                txtTenPPTT.Text = r["tenpt"].ToString();
                txtMaPPTT.Text = r["mapt"].ToString();
                gan_text(r["ptv"].ToString(), txtMaPTVChinh, txtTenPTVChinh);
                gan_text(r["phu1"].ToString(), txtMaPTVPhu1, txtTenPTVPhu1);
                gan_text(r["phu2"].ToString(), txtTenPTVPhu2, txtTenPTVPhu2);
                gan_text(r["bsgayme"].ToString(), txtMaBSGaMe, txtTenBSGayMe);
                gan_text(r["ktvgayme"].ToString(), txtMaDDGayMe1, txtTenDDGayMe1);
                gan_text(r["hoisuc"].ToString(), txtMaVongTrong, txtTenVongTrong);
                gan_text(r["dungcu"].ToString(), txtMaVongNgoai, txtTenVongNgoai);
                txtMaPhuongphap.Text = r["phuongphap"].ToString();
                cbPhuongphap.SelectedValue = r["phuongphap"].ToString();
                cbDoituong.SelectedValue = r["madoituong"].ToString();
                txtMaThucTe.Text = r["mamau"].ToString();
                load_mau(txtMaThucTe.Text.Substring(0, 6));
                cbTenThucTe.SelectedValue = txtMaThucTe.Text;
            }
         }

        private void cbKhoaPhong_SelectedValueChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                s_makpmoi = cb.SelectedValue.ToString();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            ena_object(true);
            btnMoi.Enabled = false;
            btnDanhSach.Enabled = false;
            btnSua.Enabled = false;
            task = "update";
        }

        private void txtMaPPTT_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txtTenPPTT.Text = f_gan_pttt(txtMaPPTT.Text);
            }
        }

        private void txtMaThucTe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                load_mau(txtMaThucTe.Text.Substring(0, 6));
                cbTenThucTe.SelectedValue = txtMaThucTe.Text;
                txtTenPPTT.Text = f_gan_pttt(txtMaThucTe.Text);
                txtMaPPTT.Text = txtMaThucTe.Text;
            }
        }

        private void txtMaPTVChinh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_text(txtMaPTVChinh.Text, txtMaPTVChinh, txtTenPTVChinh);
            }
        }

        private void txtMaPTVPhu1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_text(txtMaPTVPhu1.Text, txtMaPTVPhu1, txtTenPTVPhu1);
            }
        }

        private void txtMaPTVPhu2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_text(txtMaPTVPhu2.Text, txtMaPTVPhu2, txtTenPTVPhu2);
            }
        }

        private void txtMaBSGaMe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_text(txtMaBSGaMe.Text, txtMaBSGaMe, txtTenBSGayMe);
            }
        }

        private void txtMaDDGayMe1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_text(txtMaDDGayMe1.Text, txtMaDDGayMe1, txtTenDDGayMe1);
            }
        }

        private void txtMaDDGayMe2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_text(txtMaDDGayMe2.Text, txtMaDDGayMe2, txtTenDDGayMe2);
            }
        }

        private void txtMaVongTrong_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_text(txtMaVongTrong.Text, txtMaVongTrong, txtTenVongTrong);
            }
        }

        private void txtMaVongNgoai_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_text(txtMaVongNgoai.Text, txtMaVongNgoai, txtTenVongNgoai);
            }
        }

        private void ena_object(bool ena)
        {
            //txtMaPPTT.Enabled = ena;
            //txtTenPPTT.Enabled = ena;
            txtMaThucTe.Enabled = ena;
            cbTenThucTe.Enabled = ena;
            txtMaPTVChinh.Enabled = ena;
            txtTenPTVChinh.Enabled = ena;
            txtMaPTVPhu1.Enabled = ena;
            txtTenPTVPhu1.Enabled = ena;
            txtMaPTVPhu2.Enabled = ena;
            txtTenPTVPhu2.Enabled = ena;
            txtMaPhuongphap.Enabled = ena;
            cbPhuongphap.Enabled = ena;
            txtMaBSGaMe.Enabled = ena;
            txtTenBSGayMe.Enabled = ena;
            txtMaVongNgoai.Enabled = ena;
            txtTenVongNgoai.Enabled = ena;
            txtMaVongTrong.Enabled = ena;
            txtTenVongTrong.Enabled = ena;
            txtMaDDGayMe1.Enabled = ena;
            txtTenDDGayMe1.Enabled = ena;
            txtMaDDGayMe2.Enabled = ena;
            txtTenDDGayMe2.Enabled = ena;
            btnLuu.Enabled = ena;
            cbKhoaPhong.Enabled = ena;
            cbDoituong.Enabled = ena;
            txtTenCDSau.Enabled = ena;
            txtTenCDTruoc.Enabled = ena;
            txtMaCDSau.Enabled = ena;
            txtMaCDTruoc.Enabled = ena;
            btnBoqua.Enabled = ena;
            if (ena)
            {
                txtMaBN.Enabled = false;
                btnMoi.Enabled = false;
                btnSua.Enabled = false;
                
            }
            else
            {
                txtMaBN.Enabled = true;
                btnMoi.Enabled = true;
                btnSua.Enabled = true;
            }
        }
        private void emty_object()
        {
            txtMaPPTT.Text = "";
            txtTenPPTT.Text = "";
            txtMaPTVChinh.Text = "";
            txtTenPTVChinh.Text = "";
            txtMaPTVPhu1.Text = "";
            txtTenPTVPhu1.Text = "";
            txtMaPTVPhu2.Text = "";
            txtTenPTVPhu2.Text = "";
            txtMaPhuongphap.Text = "";
            txtMaBSGaMe.Text = "";
            txtTenBSGayMe.Text = "";
            txtMaVongNgoai.Text = "";
            txtTenVongNgoai.Text = "";
            txtMaVongTrong.Text = "";
            txtTenVongTrong.Text = "";
            txtMaDDGayMe1.Text = "";
            txtTenDDGayMe1.Text = "";
            txtMaDDGayMe2.Text = "";
            txtTenDDGayMe2.Text = "";
            txtTenCDSau.Text = "";
            txtTenCDTruoc.Text = "";
            txtMaCDSau.Text = "";
            txtMaCDTruoc.Text = "";
            
        }
        private void txtTenPTVChinh_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtTenPTVChinh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_mabs(txtTenPTVChinh.Text, txtMaPTVChinh);
            }
        }

        private void msNgayBD_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtTenPTVPhu1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_mabs(txtTenPTVPhu1.Text, txtMaPTVPhu1);
            }
        }

        private void txtTenPTVPhu2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_mabs(txtTenPTVPhu2.Text, txtMaPTVPhu2);
            }
        }

        private void txtTenBSGayMe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_mabs(txtTenBSGayMe.Text, txtMaBSGaMe);
            }
        }

        private void txtTenDDGayMe1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_mabs(txtTenDDGayMe1.Text, txtMaDDGayMe1);
            }
        }

        private void txtTenDDGayMe2_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void txtTenDDGayMe2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_mabs(txtTenDDGayMe2.Text, txtMaDDGayMe2);
            }
        }

        private void txtTenVongTrong_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_mabs(txtTenVongTrong.Text, txtMaVongTrong);
            }
        }

        private void txtTenVongNgoai_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gan_mabs(txtTenVongNgoai.Text, txtMaVongNgoai);
            }
        }

        private void btnKetthuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbPhuongphap_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtMaPhuongphap.Text = cbPhuongphap.SelectedValue.ToString();
        }

        private void cbTenThucTe_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (task == "update") {
                f_updatePTTT();
            }
        }

        private void cbDoituong_SelectedValueChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedValue != null)
            {
                s_madoituong = cb.SelectedValue.ToString();
            }
        }

        private void cbTenThucTe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                String noidung = cbTenThucTe.Text;
                txtTenPPTT.Text = noidung;
                txtMaThucTe.Text = m.get_data("select mapt from "+ user +".dmpttt where noi_dung='"+ noidung + "'").Tables[0].Rows[0][0].ToString();
                txtMaPPTT.Text = m.get_data("select mapt from " + user + ".dmpttt where noi_dung='" + noidung + "'").Tables[0].Rows[0][0].ToString();
            }
        }

        private void txtTenCDTruoc_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                string chandoan = txtTenCDTruoc.Text.Trim();
                DataTable dtcd = new DataTable();
                dtcd = m.get_data("select * from "+ user +".icd10 where vviet ='" + chandoan +"'").Tables[0];
                if(dtcd != null && dtcd.Rows.Count >0)
                {
                    txtMaCDTruoc.Text = dtcd.Rows[0]["CICD10"].ToString();
                }
                else
                {
                    MessageBox.Show("Chẩn đoán không tồn tại");
                }
            }
        }

        private void txtTenCDSau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string chandoan = txtTenCDSau.Text.Trim();
                DataTable dtcd = new DataTable();
                dtcd = m.get_data("select * from " + user + ".icd10 where vviet ='" + chandoan + "'").Tables[0];
                if (dtcd != null && dtcd.Rows.Count > 0)
                {
                    txtMaCDSau.Text = dtcd.Rows[0]["CICD10"].ToString();
                }
                else
                {
                    MessageBox.Show("Chẩn đoán không tồn tại");
                }
            }
        }

        private void txtMaCDSau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string macd = txtMaCDSau.Text.Trim();
                DataTable dtcd = new DataTable();
                dtcd = m.get_data("select * from " + user + ".icd10 where cicd10 ='" + macd + "'").Tables[0];
                if (dtcd != null && dtcd.Rows.Count > 0)
                {
                    txtTenCDSau.Text = dtcd.Rows[0]["vviet"].ToString();
                }
                else
                {
                    MessageBox.Show("Chẩn đoán không tồn tại");
                }
            }
        }

        private void txtMaCDTruoc_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void txtMaCDTruoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string macd = txtMaCDTruoc.Text.Trim();
                DataTable dtcd = new DataTable();
                dtcd = m.get_data("select * from " + user + ".icd10 where cicd10 ='" + macd + "'").Tables[0];
                if (dtcd != null && dtcd.Rows.Count > 0)
                {
                    txtTenCDTruoc.Text = dtcd.Rows[0]["vviet"].ToString();
                }
                else
                {
                    MessageBox.Show("Chẩn đoán không tồn tại");
                }
            }
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {

        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            ena_object(false);
            load_pttt(strNgay, strMamau);
        }

        private void load_mau(string ma)
        {
            string sql;
            sql = "select ma,ten,mapt,mabs,makp,noidung,mavp from " + user + ".pttt_mau where ma like '%" + ma.Trim() + "%'";
            sql += " and substr(mapt,1,1)='T'";
            sql += " union all ";
            sql += "select mapt as ma,noi_dung as ten,mapt,null as mabs,null as makp,null as noidung,0 as mavp from " + user + ".dmpttt where mapt like '%" + ma.Trim() + "%'";
            sql += " and substr(mapt,1,1)='T'";
            DataSet dslmau = m.get_data(sql);
            cbTenThucTe.DataSource = dslmau.Tables[0];
        }
        private void gan_text(string s, TextBox ma, TextBox ten)
        {
            if (s != "")
            {
                ma.Text = s;
                DataRow r = m.getrowbyid(dtbs, "ma='" + s + "'");
                if (r != null) ten.Text = r["hoten"].ToString();
                else ten.Text = "";
            }
            else ten.Text = "";
        }
        private void load_dmkp()
        {
            DataTable dskp;
            cbKhoaPhong.DisplayMember = "TENKP";
            cbKhoaPhong.ValueMember = "MAKP";
            dskp = m.get_data("select * from " + user + ".btdkp_bv ").Tables[0];
            cbKhoaPhong.DataSource = dskp;
        }

        private void thongtin_bn()
        {
            DataTable ttbn;
            string s_sql = "select a.hoten, case when a.phai=1 then 'Nữ' when a.phai=0 then 'Nam' end as phai, a.namsinh, a.nam as nam,a.thon as thon,x.tenpxa as xa,q.tenquan as quan,t.tentt as tinh from " + user + ".btdbn a inner join " + user + ".btdpxa x on a.maphuongxa = x.maphuongxa inner join " + user + ".btdquan q on a.maqu = q.maqu  inner join " + user + ".btdtt t on a.matt = t.matt where a.mabn=" + mabn;
            ttbn = m.get_data(s_sql).Tables[0];
            txtHoTen.Text = ttbn.Rows[0]["hoten"].ToString();
            string thon = ttbn.Rows[0]["thon"].ToString();
            string pxa = ttbn.Rows[0]["xa"].ToString();
            string quan = ttbn.Rows[0]["quan"].ToString();
            string tinh = ttbn.Rows[0]["tinh"].ToString();
            string diachi = "";
            if (!String.IsNullOrEmpty(thon))
            {
                diachi = thon + ", " + pxa + ", " + quan + ", " + tinh;
            }
            else
            {
                diachi = pxa + ", " + quan + ", " + tinh;
            }
            txtDiaChi.Text = diachi;
            txtGioiTinh.Text = ttbn.Rows[0]["phai"].ToString();
            DateTime datenow = DateTime.Now;
            Int32 tuoi = datenow.Year - Convert.ToInt32(ttbn.Rows[0]["namsinh"]);
            txtTuoi.Text = tuoi.ToString();
        }
        private void load_treeView()
        {
            DataSet _dsPttt = new DataSet();
            trDspttt.Nodes.Clear();
            string sql = "";
            sql= "select a.id,a.ngay,to_char(a.ngay, 'yyyymmdd hh24:mi') as yyyymmdd,a.mamau,a.tenpt,a.userid,b.tenkp from  xxx.pttt a inner join "+ user +".btdkp_bv b on a.makp = b.makp where a.mabn = '" + mabn + "' order by a.id DESC";
            string[] nams = m.get_data("select nam from "+ user +".btdbn where mabn='"+ mabn +"'").Tables[0].Rows[0]["nam"].ToString().Split('+');
            Array.Reverse(nams);

            foreach (var nam in nams)
            {
                if (!String.IsNullOrEmpty(nam))
                {
                    string struser = "";
                        struser = m.user + nam;
                    
                        _dsPttt.Merge(m.get_data(sql.Replace("xxx.", struser + ".")));
                }
            }
            TreeNode node, node1, node2;
            _dsPttt.Tables[0].DefaultView.Sort = "ngay DESC";
            foreach (DataRow r in _dsPttt.Tables[0].Select("", "yyyymmdd"))
            {
                node = trDspttt.Nodes.Add(Utility.DateToString("dd/MM/yyyy HH:mm", DateTime.Parse(r["ngay"].ToString())) + " " + r["mamau"].ToString());
                node.Tag = r["id"].ToString();
                node1 = new TreeNode(r["tenpt"].ToString());
                node2 = new TreeNode(r["tenkp"].ToString());
                node.Nodes.Add(node1);
                node.Nodes.Add(node2);

            }
        }

        private void f_updatePTTT()
        {
            string sql = "update " + user + m.mmyy(l_ngay) + ".pttt";
            bool res = false;
            string s_update = "";            
            if (s_makpmoi != ttpttt.Rows[0]["makp"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update)){
                    s_update = s_update + ",makp = '" + s_makpmoi + "'";
                }
                else
                {
                    s_update = " set makp='" + s_makpmoi + "'";
                }
            }
            if (txtMaCDTruoc.Text != ttpttt.Rows[0]["maicdt"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",maicdt = '" + txtMaCDTruoc.Text + "',chandoant ='" + txtTenCDTruoc.Text.Trim() + "'";
                }
                else
                {
                    s_update = " set maicdt = '" + txtMaCDTruoc.Text + "',chandoant ='" + txtTenCDTruoc.Text.Trim() + "'";
                }
            }
            if (txtMaCDSau.Text != ttpttt.Rows[0]["maicds"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",maicds = '" + txtMaCDSau.Text + "',chandoans ='" + txtTenCDSau.Text.Trim() + "'";
                }
                else
                {
                    s_update = " set maicds = '" + txtMaCDSau.Text + "',chandoans ='" + txtTenCDSau.Text.Trim() + "'";
                }
            }
            if (txtMaPPTT.Text != ttpttt.Rows[0]["MAPT"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",mapt = '" + txtMaPPTT.Text + "',tenpt ='"+ f_gan_pttt(txtMaPPTT.Text) +"', mamau='"+ txtMaPPTT.Text +"'";
                }
                else
                {
                    s_update = " set mapt='" + txtMaPPTT.Text + "',tenpt ='" + f_gan_pttt(txtMaPPTT.Text) + "', mamau='" + txtMaPPTT.Text + "'";
                }
            }

            if (txtMaPhuongphap.Text != ttpttt.Rows[0]["phuongphap"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",phuongphap = '" + txtMaPhuongphap.Text + "'";
                }
                else
                {
                    s_update = " set phuongphap='" + txtMaPhuongphap.Text + "'";
                }
            }
            if (txtMaPTVChinh.Text != ttpttt.Rows[0]["PTV"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",ptv = '" + txtMaPTVChinh.Text + "'";
                }
                else
                {
                    s_update = " set ptv='" + txtMaPTVChinh.Text + "'";
                }
            }
            if (txtMaPTVPhu1.Text != ttpttt.Rows[0]["phu1"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",phu1 = '" + txtMaPTVPhu1.Text + "'";
                }
                else
                {
                    s_update = " set phu1='" + txtMaPTVPhu1.Text + "'";
                }
            }
            if (txtMaPTVPhu2.Text != ttpttt.Rows[0]["phu2"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",phu2 = '" + txtMaPTVPhu2.Text + "'";
                }
                else
                {
                    s_update = " set phu2='" + txtMaPTVPhu2.Text + "'";
                }
            }
            if (txtMaBSGaMe.Text != ttpttt.Rows[0]["bsgayme"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",bsgayme = '" + txtMaBSGaMe.Text + "'";
                }
                else
                {
                    s_update = " set bsgayme='" + txtMaBSGaMe.Text + "'";
                }
            }
            if (txtMaVongTrong.Text != ttpttt.Rows[0]["hoisuc"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",hoisuc = '" + txtMaVongTrong.Text + "'";
                }
                else
                {
                    s_update = " set hoisuc='" + txtMaVongTrong.Text + "'";
                }
            }
            if (txtMaVongNgoai.Text != ttpttt.Rows[0]["dungcu"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",dungcu = '" + txtMaVongNgoai.Text + "'";
                }
                else
                {
                    s_update = " set dungcu='" + txtMaVongNgoai.Text + "'";
                }
            }
            if (s_madoituong != ttpttt.Rows[0]["madoituong"].ToString())
            {
                if (!String.IsNullOrEmpty(s_update))
                {
                    s_update = s_update + ",madoituong = '" + s_madoituong + "'";
                }
                else
                {
                    s_update = " set madoituong='" + s_madoituong + "'";
                }
            }
            if (!String.IsNullOrEmpty(s_update))
            {
                sql = sql + " " + s_update + " where to_char(ngay,'dd/mm/yyyy hh24:mi')='" + l_ngay + "' and mabn='" + mabn + "' and mamau='" + l_mamau + "' and id=" + l_id;
                res = m.execute_data(sql);
            }

            if (res)
            {
                MessageBox.Show("Chỉnh sửa thành công");
                ena_object(false);
                btnSua.Enabled = true;
                btnMoi.Enabled = true;
                btnDanhSach.Enabled = true;
                btnLuu.Enabled = false;
            }
        }

        private String f_gan_pttt(String mapt)
        {
            String tenpt = "";
            String sql = "select * from " + user + ".dmpttt where mapt='" + mapt + "'";
            DataTable dt_pttt = new DataTable();
            dt_pttt = m.get_data(sql).Tables[0];
            if (dt_pttt != null && dt_pttt.Rows.Count >0)
            {
                tenpt = dt_pttt.Rows[0]["noi_dung"].ToString();
            }
            return tenpt;
        }

        private void f_AutoComplete_bs()
        {

            DataSet ds_bs = m.get_data("select ma,hoten from " + user + ".dmbs where nhom not in (" + LibHIS.Constant.nghiviec + ") order by ma");
            if (ds_bs.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds_bs.Tables[0].Rows)
                {
                    auto_bs.Add(r["hoten"].ToString());
                }
            }
            txtTenPTVChinh.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenPTVChinh.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenPTVChinh.AutoCompleteCustomSource = auto_bs;

            txtTenPTVPhu1.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenPTVPhu1.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenPTVPhu1.AutoCompleteCustomSource = auto_bs;

            txtTenBSGayMe.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenBSGayMe.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenBSGayMe.AutoCompleteCustomSource = auto_bs;

            txtTenPTVPhu2.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenPTVPhu2.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenPTVPhu2.AutoCompleteCustomSource = auto_bs;

            txtTenDDGayMe1.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenDDGayMe1.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenDDGayMe1.AutoCompleteCustomSource = auto_bs;

            txtTenDDGayMe2.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenDDGayMe2.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenDDGayMe2.AutoCompleteCustomSource = auto_bs;

            txtTenVongNgoai.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenVongNgoai.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenVongNgoai.AutoCompleteCustomSource = auto_bs;

            txtTenVongTrong.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenVongTrong.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenVongTrong.AutoCompleteCustomSource = auto_bs;
        }

        private void f_AutoComplete_pttt()
        {

            DataSet ds_mau = m.get_data("select noi_dung from " + user + ".dmpttt order by noi_dung");
            if (ds_mau.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds_mau.Tables[0].Rows)
                {
                    auto_mau.Add(r["noi_dung"].ToString());
                }
            }
            cbTenThucTe.AutoCompleteMode = AutoCompleteMode.Suggest;
            cbTenThucTe.AutoCompleteSource = AutoCompleteSource.CustomSource;
            cbTenThucTe.AutoCompleteCustomSource = auto_mau;
        }

        private void f_AutoComplete_cd()
        {

            DataSet ds_cd = m.get_data("select vviet from " + user + ".icd10 order by vviet");
            if (ds_cd.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds_cd.Tables[0].Rows)
                {
                    auto_cd.Add(r["vviet"].ToString());
                }
            }
            txtTenCDTruoc.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenCDTruoc.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenCDTruoc.AutoCompleteCustomSource = auto_cd;
            txtTenCDSau.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtTenCDSau.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTenCDSau.AutoCompleteCustomSource = auto_cd;
        }
        private void gan_mabs(string s, TextBox ma)
        {
            if (s != "")
            {
                //ma.Text = s;
                DataRow r = m.getrowbyid(dtbs, "hoten='" + s + "'");
                if (r != null) ma.Text = r["ma"].ToString();
                else ma.Text = "";
            }
            else ma.Text = "";
        }

    }
}
