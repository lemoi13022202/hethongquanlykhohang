using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class DoiMatKhauTaiKhoan : Form
    {
        private SqlConnection Ketnoi;

        public DoiMatKhauTaiKhoan()
        {
            InitializeComponent();
        }

        private void btnDoimatkhau_Click(object sender, EventArgs e)
        {
            // Validate input fields
            string tenTaiKhoan = txtTenTaiKhoan.Text.Trim();
            string matKhauHienTai = txtMatKhauHienTai.Text.Trim();
            string matKhauMoi = txtMatKhauMoi.Text.Trim();
            string xacNhanMatKhau = txtXacNhanMatKhau.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenTaiKhoan) ||
                string.IsNullOrWhiteSpace(matKhauHienTai) ||
                string.IsNullOrWhiteSpace(matKhauMoi) ||
                string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if the new password and confirm password match
            if (matKhauMoi != xacNhanMatKhau)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận mật khẩu không khớp!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string connectionString = "Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True";
                using (Ketnoi = new SqlConnection(connectionString))
                {
                    Ketnoi.Open();

                    // Check if the MatKhau column exists in the NHANVIEN table
                    string checkColumnQuery = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'NHANVIEN' AND COLUMN_NAME = 'MatKhau'";
                    using (SqlCommand checkColumnCmd = new SqlCommand(checkColumnQuery, Ketnoi))
                    {
                        int columnCount = (int)checkColumnCmd.ExecuteScalar();
                        if (columnCount == 0)
                        {
                            MessageBox.Show("Cột MatKhau không tồn tại trong bảng NHANVIEN. Vui lòng thêm cột này!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Verify the current username and password
                    string checkSql = "SELECT COUNT(*) FROM NHANVIEN WHERE TenNhanVien = @TenNhanVien AND MatKhau = @MatKhauHienTai";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, Ketnoi))
                    {
                        checkCmd.Parameters.AddWithValue("@TenNhanVien", tenTaiKhoan);
                        checkCmd.Parameters.AddWithValue("@MatKhauHienTai", matKhauHienTai);

                        int count = (int)checkCmd.ExecuteScalar();
                        if (count == 0)
                        {
                            MessageBox.Show("Tên tài khoản hoặc mật khẩu hiện tại không đúng!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Update the password
                    string updateSql = "UPDATE NHANVIEN SET MatKhau = @MatKhauMoi WHERE TenNhanVien = @TenNhanVien";
                    using (SqlCommand updateCmd = new SqlCommand(updateSql, Ketnoi))
                    {
                        updateCmd.Parameters.AddWithValue("@TenNhanVien", tenTaiKhoan);
                        updateCmd.Parameters.AddWithValue("@MatKhauMoi", matKhauMoi);

                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Clear input fields
                            txtTenTaiKhoan.Clear();
                            txtMatKhauHienTai.Clear();
                            txtMatKhauMoi.Clear();
                            txtXacNhanMatKhau.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Đổi mật khẩu không thành công. Vui lòng thử lại!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void chkHienThiMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            // Khi tích checkbox (true), hiển thị mật khẩu; khi bỏ tích (false), ẩn mật khẩu
            txtMatKhauHienTai.UseSystemPasswordChar = !chkHienThiMatKhau.Checked;
            txtMatKhauMoi.UseSystemPasswordChar = !chkHienThiMatKhau.Checked;
            txtXacNhanMatKhau.UseSystemPasswordChar = !chkHienThiMatKhau.Checked;
        }
    }
}