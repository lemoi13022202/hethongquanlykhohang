using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class Capnhatthongtinhang : Form
    {
        private SqlConnection Ketnoi;
        private DataSet Dulieu;

        public Capnhatthongtinhang()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sqlSelected = "SELECT MaHang, TenHang, DonViTinh, MaNhomHang FROM HANGHOA";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sqlSelected, Ketnoi))
                    {
                        Dulieu = new DataSet();
                        adapter.Fill(Dulieu);
                        dgvDanhsachhang.DataSource = Dulieu.Tables[0];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxData()
        {
            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sqlManhom = "SELECT MaNhomHang, TenNhomHang FROM NHOMHANG";
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlManhom, Ketnoi))
                    {
                        DataTable dtManhom = new DataTable();
                        da.Fill(dtManhom);
                        cbxManhom.DataSource = dtManhom;
                        cbxManhom.DisplayMember = "TenNhomHang"; // Corrected to match the NHOMHANG table column
                        cbxManhom.ValueMember = "MaNhomHang";
                        cbxManhom.SelectedIndex = -1; // Set to -1 initially to avoid pre-selection
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Capnhatthongtinhang_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBoxData();
        }

        private void btnNhapMoi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMahang.Text) || string.IsNullOrWhiteSpace(txtTenhang.Text) ||
                string.IsNullOrWhiteSpace(txtDvt.Text) || cbxManhom.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin hàng hóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sqlInsert = "INSERT INTO HANGHOA (MaHang, TenHang, DonViTinh, MaNhomHang) VALUES (@MaHang, @TenHang, @DonViTinh, @MaNhomHang)";
                    using (SqlCommand cmd = new SqlCommand(sqlInsert, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaHang", txtMahang.Text);
                        cmd.Parameters.AddWithValue("@TenHang", txtTenhang.Text);
                        cmd.Parameters.AddWithValue("@DonViTinh", txtDvt.Text);
                        cmd.Parameters.AddWithValue("@MaNhomHang", cbxManhom.SelectedValue);

                        int rowAffected = cmd.ExecuteNonQuery();
                        if (rowAffected > 0)
                        {
                            MessageBox.Show("Thêm hàng hóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtMahang.Clear();
                            txtTenhang.Clear();
                            txtDvt.Clear();
                            cbxManhom.SelectedIndex = -1;
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Thêm không thành công.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm hàng hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMahang.Text))
            {
                MessageBox.Show("Vui lòng chọn hàng hóa cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa hàng hóa này không?", "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sqlDelete = "DELETE FROM HANGHOA WHERE MaHang = @MaHang";
                    using (SqlCommand cmd = new SqlCommand(sqlDelete, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaHang", txtMahang.Text);

                        int rowAffected = cmd.ExecuteNonQuery();
                        if (rowAffected > 0)
                        {
                            MessageBox.Show("Xóa hàng hóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtMahang.Clear();
                            txtTenhang.Clear();
                            txtDvt.Clear();
                            cbxManhom.SelectedIndex = -1;
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy hàng hóa để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thao tác CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMahang.Text))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập mã hàng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    // Fixed the column name from MaNhom to MaNhomHang
                    string sqlUpdate = "UPDATE HANGHOA SET TenHang = @TenHang, DonViTinh = @DonViTinh, MaNhomHang = @MaNhomHang WHERE MaHang = @MaHang";
                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaHang", txtMahang.Text);
                        cmd.Parameters.AddWithValue("@TenHang", txtTenhang.Text);
                        cmd.Parameters.AddWithValue("@DonViTinh", txtDvt.Text);
                        cmd.Parameters.AddWithValue("@MaNhomHang", cbxManhom.SelectedValue);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Không có dữ liệu nào được cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thao tác CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnLuuThongTinHang_Click(object sender, EventArgs e)
        {
            // Enhanced validation with specific checks
            if (string.IsNullOrWhiteSpace(txtMahang.Text))
            {
                MessageBox.Show("Vui lòng nhập mã hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenhang.Text))
            {
                MessageBox.Show("Vui lòng nhập tên hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDvt.Text))
            {
                MessageBox.Show("Vui lòng nhập đơn vị tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbxManhom.SelectedIndex == -1 || cbxManhom.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn mã nhóm hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();

                    // Check if MaHang already exists
                    string checkSql = "SELECT COUNT(*) FROM HANGHOA WHERE MaHang = @MaHang";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, Ketnoi))
                    {
                        checkCmd.Parameters.AddWithValue("@MaHang", txtMahang.Text);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            // Update existing goods
                            string sqlUpdate = "UPDATE HANGHOA SET TenHang = @TenHang, DonViTinh = @DonViTinh, MaNhomHang = @MaNhomHang WHERE MaHang = @MaHang";
                            using (SqlCommand cmd = new SqlCommand(sqlUpdate, Ketnoi))
                            {
                                cmd.Parameters.AddWithValue("@MaHang", txtMahang.Text);
                                cmd.Parameters.AddWithValue("@TenHang", txtTenhang.Text);
                                cmd.Parameters.AddWithValue("@DonViTinh", txtDvt.Text);
                                cmd.Parameters.AddWithValue("@MaNhomHang", cbxManhom.SelectedValue);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Cập nhật thông tin hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show("Cập nhật không thành công.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        else
                        {
                            // Insert new goods
                            string sqlInsert = "INSERT INTO HANGHOA (MaHang, TenHang, DonViTinh, MaNhomHang) VALUES (@MaHang, @TenHang, @DonViTinh, @MaNhomHang)";
                            using (SqlCommand cmd = new SqlCommand(sqlInsert, Ketnoi))
                            {
                                cmd.Parameters.AddWithValue("@MaHang", txtMahang.Text);
                                cmd.Parameters.AddWithValue("@TenHang", txtTenhang.Text);
                                cmd.Parameters.AddWithValue("@DonViTinh", txtDvt.Text);
                                cmd.Parameters.AddWithValue("@MaNhomHang", cbxManhom.SelectedValue);

                                int rowAffected = cmd.ExecuteNonQuery();
                                if (rowAffected > 0)
                                {
                                    MessageBox.Show("Thêm thông tin hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show("Thêm không thành công.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }

                    // Refresh the DataGridView
                    LoadData();

                    // Clear input fields
                    txtMahang.Clear();
                    txtTenhang.Clear();
                    txtDvt.Clear();
                    cbxManhom.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu thông tin hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}