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
using LibHIS;

namespace MiniTool
{
    public partial class frmMain : Form
    {
        private System.Windows.Forms.MainMenu mainMenu1;
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.Menu = this.mainMenu1;
        }
        private bool IsLoaded(string frm)
        {
            Form[] afrm = this.MdiChildren;
            foreach (Form f in afrm)
            {
                if (f.Name.Equals(frm)) { f.Activate(); return true; }
            }
            return false;
        }
        private void contextMenuBar1_ItemClick(object sender, EventArgs e)
        {

        }

        private void tabStrip1_SelectedTabChanged(object sender, TabStripTabChangedEventArgs e)
        {

        }
        

        private void AddWindows(Form f)
        {
            bool isExist = false;
            Form selForm = null;
            Form[] frms = this.MdiChildren;
            foreach (Form frm in frms)
            {
                if (frm.Name == f.Name)
                {
                    isExist = true;
                    selForm = frm;
                    break;
                }
            }
            if (isExist)
                selForm.Activate();
            else
            {
                f.MdiParent = this;
                f.ShowInTaskbar = false;
                f.TopMost = true;
                if (f.WindowState == FormWindowState.Maximized) f.WindowState = FormWindowState.Maximized;
                else f.WindowState = FormWindowState.Maximized;
                f.Show();
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuItem6_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmNgtruChuyenphongkham")) return;
            AddWindows(new frmNgtruChuyenphongkham());
        }

        private void menuItem5_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmNgtrPKBN")) return;
            AddWindows(new frmNgtrPKBN());
        }

      

        private void menuItem2_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmBothongtinhoadon")) return;
            AddWindows(new frmBothongtinhoadon());
        }



        private void menuItem3_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmChinhBNDT")) return;
            AddWindows(new frmChinhBNDT());
        }

        private void menuItem7_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmXoaChiDinh")) return;
            AddWindows(new frmXoaChiDinh());
        }

        private void menuItem10_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmNgtruInchidinh")) return;
            AddWindows(new frmNgtruInchidinh());
        }

        private void menuItem13_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmSuaGioXN")) return;
            AddWindows(new frmSuaGioXN());
        }

        private void menuItem11_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmCapNhatTamUng")) return;
            AddWindows(new frmCapNhatTamUng());
        }

        private void menuItem14_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmSuaChanDoan")) return;
            AddWindows(new frmSuaChanDoan());
        }

        private void menuItem16_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmSoDe")) return;
            AddWindows(new frmSoDe());
        }

        private void menuItem17_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmPTTT")) return;
            AddWindows(new frmPTTT());
        }

        private void menuItem18_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmSuaTheBHYT")) return;
            AddWindows(new frmSuaTheBHYT());
        }

        private void menuItem19_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmChuyenKhoa")) return;
            AddWindows(new frmChuyenKhoa());
        }

        private void menuItem20_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmCapNhatGiaXang")) return;
            AddWindows(new frmCapNhatGiaXang());
        }

        private void menuItem21_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmCapNhatCDVV")) return;
            AddWindows(new frmCapNhatCDVV());
        }

        private void menuItem22_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmChinhGioNgtr")) return;
            AddWindows(new frmChinhGioNgtr());
        }

        private void menuItem23_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmCapNhatICDVM38")) return;
            AddWindows(new frmCapNhatICDVM38());
        }

        private void menuItem24_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmSuadoituongthuoc")) return;
            AddWindows(new frmSuadoituongthuoc());
        }
        private void menuItem26_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmKhoiPhucChiDinhToDieuTri")) return;
            AddWindows(new frmKhoiPhucChiDinhToDieuTri());
        }

        private void menuItem27_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmKhoiPhucThuocToDieuTri")) return;
            AddWindows(new frmKhoiPhucThuocToDieuTri());
        }

        private void menuItem28_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmThemChiDinhToDieuTri")) return;
            AddWindows(new frmThemChiDinhToDieuTri());
        }

        private void menuItem29_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmSuaDauSinhTon")) return;
            AddWindows(new frmSuaDauSinhTon());
        }

        private void menuItem27_Click_1(object sender, EventArgs e)
        {
            if (IsLoaded("frmTomTatBenhAn")) return;
            AddWindows(new frmTomTatBenhAn());
        }

        private void menuItem8_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmXoaChiDinh")) return;
            AddWindows(new frmXoaChiDinh());
        }

        private void menuItem30_Click(object sender, EventArgs e)
        {
            if (IsLoaded("frmMapDiaChi")) return;
            AddWindows(new frmMapDiaChi());
        }
    }
}
