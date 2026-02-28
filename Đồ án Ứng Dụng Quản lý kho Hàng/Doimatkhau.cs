using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;
using BCrypt.Net;
using System.Data;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class Doimatkhau : Form
    {
        private SqlConnection connection;
        private string username;

        public Doimatkhau(string username)
        {
            InitializeComponent();
            this.username = username;
        }

        private void Doimatkhau_Load(object sender, EventArgs e)
        {
            // Hiển thị tên tài khoản
            txtTentaikhoan.Text = username;

            // Khởi tạo kết nối
            string connectionString = ConfigurationManager.ConnectionStrings["QuanLyKhoHangConnection"]?.ConnectionString;
            if (string.IsNullOrEmpty(connectionString))
            {
                MessageBox.Show("Chuỗi kết nối không được tìm thấy trong App.config!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DisableFormControls();
                this.Close();
                return;
            }

            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo kết nối: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DisableFormControls();
                this.Close();
            }
        }

        private void DisableFormControls()
        {
            txtTentaikhoan.Enabled = false;
            txtMKhientai.Enabled = false;
            txtMKmoi.Enabled = false;
            txtXacnhanMK.Enabled = false;
            chkShowMatkhau.Enabled = false;
            btnDoimatkhau.Enabled = false;
        }

        private void btnDoimatkhau_Click(object sender, EventArgs e)
        {
            if (connection == null || connection.State != ConnectionState.Open)
            {
                MessageBox.Show("Không thể kết nối đến cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            string oldPassword = txtMKhientai.Text.Trim();
            string newPassword = txtMKmoi.Text.Trim();
            string confirmPassword = txtXacnhanMK.Text.Trim();

            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 6 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Kiểm tra mật khẩu cũ
                string query = "SELECT MatKhau FROM NHANVIEN WHERE TenNhanVien = @Username";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    object result = cmd.ExecuteScalar();
                    string currentPassword = result != null ? result.ToString() : string.Empty;

                    if (string.IsNullOrEmpty(currentPassword) || !BCrypt.Net.BCrypt.Verify(oldPassword, currentPassword))
                    {
                        MessageBox.Show("Mật khẩu cũ không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Mã hóa và cập nhật mật khẩu mới
                    string hashedNewPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
                    string updateQuery = "UPDATE NHANVIEN SET MatKhau = @NewPassword WHERE TenNhanVien = @Username";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, connection))
                    {
                        updateCmd.Parameters.AddWithValue("@NewPassword", hashedNewPassword);
                        updateCmd.Parameters.AddWithValue("@Username", username);
                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản để cập nhật!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi kết nối cơ sở dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkShowMatkhau_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = chkShowMatkhau.Checked;
            txtMKhientai.UseSystemPasswordChar = !isChecked; // Hiển thị khi tích, ẩn khi bỏ tích
            txtMKmoi.UseSystemPasswordChar = !isChecked;
            txtXacnhanMK.UseSystemPasswordChar = !isChecked;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (connection != null && connection.State != ConnectionState.Closed)
            {
                connection.Close();
            }
            base.OnFormClosing(e);
        }
    }
}