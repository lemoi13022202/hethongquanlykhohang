using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class Form1 : Form
    {
        

        public Form1()
        {
            InitializeComponent();
        }
        

       
        

        private void tÀIKHOẢNToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            fromTaikhoan taikhoan = new fromTaikhoan();
            taikhoan.ShowDialog();
        }

        private void đỎITÀIKHOÀNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoiMatKhauTaiKhoan DoiMKTK = new DoiMatKhauTaiKhoan();
            DoiMKTK.ShowDialog();
        }

        private void cẬPNHẬTKHOHÀNGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Capnhatkhohang khohang = new Capnhatkhohang();
            khohang.ShowDialog();
        }

        private void cẬPNHẬTTHÔNGTINHÀNGToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Capnhatthongtinhang capnhat = new Capnhatthongtinhang();
            capnhat.ShowDialog();
        }

        private void hÀNGNHẬPKHOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hangnhapkho nhapkho = new Hangnhapkho();
            nhapkho.ShowDialog();
        }

        private void hÀNGXUẤTKHOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hangxuatkho xuatkho = new Hangxuatkho();
            xuatkho.ShowDialog();
        }

        private void tHANHTOÁNToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ThanhToan thtoan = new ThanhToan();
            thtoan.ShowDialog();
        }

        private void bÁOCÁONHẬPToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Thongbaohangnhapkho baocaonhapkho = new Thongbaohangnhapkho();
            baocaonhapkho.ShowDialog();
        }

        private void bÁOCÁOXUẤTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Thongbaohangxuatkho baocaoxuatkho = new Thongbaohangxuatkho();
            baocaoxuatkho.ShowDialog();
        }

        private void bÁOCÁOHÀNGTỒNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hangtonkho Hangton = new Hangtonkho();
            Hangton.ShowDialog();
        }

        private void tÌMHÀNGNHẬPToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Timhangnhapkho Timhang = new Timhangnhapkho();
            Timhang.ShowDialog();
        }

        private void tÌMHÀNGXUẤTToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            Timhangxuatkho Timhangxuat = new Timhangxuatkho();
            Timhangxuat.ShowDialog();
        }

        private void qUẢNLÝNHÂNVIÊNToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            QuanLyNhanVien QuanLyNV = new QuanLyNhanVien();
            QuanLyNV.ShowDialog();
        }

        private void qUẢNLÝKHÁCHHÀNGToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            QuanLyKhachHang QuanLyKH = new QuanLyKhachHang();
            QuanLyKH.ShowDialog();
        }

        private void xUẤTHOÁĐƠNToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            QuanLyXuatHoaDon QuanLyXHD = new QuanLyXuatHoaDon();
            QuanLyXHD.ShowDialog();
        }

        private void nGÀYHOẠTĐỘNGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLyNgayHoatDong QuanLyNgayHD = new QuanLyNgayHoatDong();
            QuanLyNgayHD.ShowDialog();
        }
    }
}