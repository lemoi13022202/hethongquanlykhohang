using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class fromTaikhoan : Form
    {
        private SqlConnection Ketnoi;

        public fromTaikhoan()
        {
            InitializeComponent();
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string tentaikhoan = txtTentaikhoan.Text.Trim();
            string matkhau = txtMatkhau.Text.Trim();

            if (string.IsNullOrEmpty(tentaikhoan) || string.IsNullOrEmpty(matkhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string connectionString = "Data Source=MOILE;Initial Catalog=QuanLyKhoHang2402;Integrated Security=True;TrustServerCertificate=True";
                using (Ketnoi = new SqlConnection(connectionString))
                {
                    Ketnoi.Open();

                    string checkColumnQuery = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'NHANVIEN' AND COLUMN_NAME = 'MatKhau'";
                    using (SqlCommand checkCmd = new SqlCommand(checkColumnQuery, Ketnoi))
                    {
                        int columnCount = (int)checkCmd.ExecuteScalar();
                        if (columnCount == 0)
                        {
                            MessageBox.Show("Cột MatKhau không tồn tại trong bảng NHANVIEN. Vui lòng thêm cột này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string sqlQuery = "SELECT COUNT(*) FROM NHANVIEN WHERE TenNhanVien = @TenNhanVien AND MatKhau = @MatKhau";
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@TenNhanVien", tentaikhoan);
                        cmd.Parameters.AddWithValue("@MatKhau", matkhau);

                        int count = (int)cmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Form1 mainForm = new Form1();
                            mainForm.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Đăng nhập không thành công. Vui lòng kiểm tra lại tên tài khoản hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
           
        

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    builder.Append(hash[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
        private void chkShowMatkhau_CheckedChanged(object sender, EventArgs e)
        {
            // Khi tích checkbox (true), hiển thị mật khẩu; khi bỏ tích (false), ẩn mật khẩu
            txtMatkhau.UseSystemPasswordChar = !chkShowMatkhau.Checked;
        }
    }
}