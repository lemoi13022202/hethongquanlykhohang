using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class Hangxuatkho : Form
    {
        SqlConnection Ketnoi;
        SqlDataAdapter Bodocghi;
        SqlCommand Bolenh;
        DataSet Dulieu;

        public Hangxuatkho()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                string sqlSelected = @"
                    SELECT HX.MaHangXuat, HX.SoPhieuXuat, HX.MaHang, HX.SoLuongXuat, HX.MaNhanVien, 
                           PX.NgayXuat, PX.NgayYat, HH.TenHang, NV.TenNhanVien
                    FROM HANGXUAT HX
                    JOIN PHIEUXUAT PX ON HX.SoPhieuXuat = PX.SoPhieuXuat
                    JOIN HANGHOA HH ON HX.MaHang = HH.MaHang
                    JOIN NHANVIEN NV ON HX.MaNhanVien = NV.MaNhanVien";

                Bodocghi = new SqlDataAdapter(sqlSelected, Ketnoi);
                Dulieu = new DataSet();
                Bodocghi.Fill(Dulieu);
                dgvDanhsachhangXuatkho.DataSource = Dulieu.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static class DatabaseHelper
        {
            private static string connectionString = "Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True";

            public static DataTable GetData(string query)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        private void LoadComboBoxData()
        {
            try
            {
                // Load MaKhoManh for "Xuất kho cho" (Export to warehouse)
                cbxMathukho.DataSource = DatabaseHelper.GetData("SELECT MaKhoManh, TenKhoManh FROM KHOMANH");
                cbxMathukho.DisplayMember = "TenKhoManh";
                cbxMathukho.ValueMember = "MaKhoManh";

                // Load MaNhanVien for "Nhân viên" (Employee)
                cbxManhanvien.DataSource = DatabaseHelper.GetData("SELECT MaNhanVien, TenNhanVien FROM NHANVIEN");
                cbxManhanvien.DisplayMember = "TenNhanVien";
                cbxManhanvien.ValueMember = "MaNhanVien";

                // Load MaHang for "Mã hàng" (Product Code)
                cbxMahang.DataSource = DatabaseHelper.GetData("SELECT MaHang, TenHang FROM HANGHOA");
                cbxMahang.DisplayMember = "TenHang";
                cbxMahang.ValueMember = "MaHang";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Hangxuatkho_Load(object sender, EventArgs e)
        {
            string chuoiKN = "Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True";
            Ketnoi = new SqlConnection(chuoiKN);
            LoadComboBoxData();
            LoadData();
        }

        private void btnTaophieu_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtSophieuxuat.Text) ||
                cbxManhanvien.SelectedItem == null ||
                cbxMahang.SelectedItem == null ||
                cbxMathukho.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtSoluong.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (Ketnoi.State == ConnectionState.Closed)
                    Ketnoi.Open();

                // Convert and validate numeric inputs
                int soPhieuXuatHopDong = int.Parse(txtSophieuxuat.Text);
                int soLuongXuat = int.Parse(txtSoluong.Text);

                // Insert into PHIEUXUAT first
                string sqlInsertPhieuXuat = @"
                    INSERT INTO PHIEUXUAT (SoPhieuXuatHopDong, NgayThanhToan, NgayYat, NgayXuat, MaNguoiThanhToan, MaHang)
                    VALUES (@SoPhieuXuatHopDong, @NgayThanhToan, @NgayYat, @NgayXuat, @MaNguoiThanhToan, @MaHang);
                    SELECT SCOPE_IDENTITY();";

                Bolenh = new SqlCommand(sqlInsertPhieuXuat, Ketnoi);
                Bolenh.Parameters.AddWithValue("@SoPhieuXuatHopDong", soPhieuXuatHopDong);
                Bolenh.Parameters.AddWithValue("@NgayThanhToan", dtpNgay.Value);
                Bolenh.Parameters.AddWithValue("@NgayYat", dtpNgayxuat.Value);
                Bolenh.Parameters.AddWithValue("@NgayXuat", dtpNgayxuat.Value);
                Bolenh.Parameters.AddWithValue("@MaNguoiThanhToan", cbxManhanvien.SelectedValue);
                Bolenh.Parameters.AddWithValue("@MaHang", cbxMahang.SelectedValue);

                int soPhieuXuat = Convert.ToInt32(Bolenh.ExecuteScalar());

                // Insert into HANGXUAT
                string sqlInsertHangXuat = @"
                    INSERT INTO HANGXUAT (SoPhieuXuat, MaHang, SoLuongXuat, MaNhanVien)
                    VALUES (@SoPhieuXuat, @MaHang, @SoLuongXuat, @MaNhanVien)";

                Bolenh = new SqlCommand(sqlInsertHangXuat, Ketnoi);
                Bolenh.Parameters.AddWithValue("@SoPhieuXuat", soPhieuXuat);
                Bolenh.Parameters.AddWithValue("@MaHang", cbxMahang.SelectedValue);
                Bolenh.Parameters.AddWithValue("@SoLuongXuat", soLuongXuat);
                Bolenh.Parameters.AddWithValue("@MaNhanVien", cbxManhanvien.SelectedValue);

                int rowsAffected = Bolenh.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Tạo phiếu xuất kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Không thể tạo phiếu xuất kho. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException )
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ cho 'Số phiếu xuất kho' và 'Số lượng'!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Ketnoi.State == ConnectionState.Open)
                    Ketnoi.Close();
            }
        }

        private void btnNhapmoi_Click(object sender, EventArgs e)
        {
            txtSophieuxuat.Clear();
            txtSoluong.Clear();
            cbxManhanvien.SelectedIndex = -1;
            cbxMahang.SelectedIndex = -1;
            cbxMathukho.SelectedIndex = -1;
            dtpNgay.Value = DateTime.Now;
            dtpNgayxuat.Value = DateTime.Now;
            txtSophieuxuat.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSophieuxuat.Text))
            {
                MessageBox.Show("Vui lòng nhập số phiếu xuất kho cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu xuất kho này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (Ketnoi.State == ConnectionState.Closed)
                        Ketnoi.Open();

                    string sqlDeleteHangXuat = "DELETE FROM HANGXUAT WHERE SoPhieuXuat = @SoPhieuXuat";
                    Bolenh = new SqlCommand(sqlDeleteHangXuat, Ketnoi);
                    Bolenh.Parameters.AddWithValue("@SoPhieuXuat", int.Parse(txtSophieuxuat.Text));
                    Bolenh.ExecuteNonQuery();

                    string sqlDeletePhieuXuat = "DELETE FROM PHIEUXUAT WHERE SoPhieuXuat = @SoPhieuXuat";
                    Bolenh = new SqlCommand(sqlDeletePhieuXuat, Ketnoi);
                    Bolenh.Parameters.AddWithValue("@SoPhieuXuat", int.Parse(txtSophieuxuat.Text));
                    int rowsAffected = Bolenh.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa phiếu xuất kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phiếu xuất kho để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (Ketnoi.State == ConnectionState.Open)
                        Ketnoi.Close();
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSophieuxuat.Text))
            {
                MessageBox.Show("Vui lòng nhập số phiếu xuất kho cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn sửa thông tin phiếu xuất kho này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (Ketnoi.State == ConnectionState.Closed)
                        Ketnoi.Open();

                    // Update PHIEUXUAT
                    string sqlUpdatePhieuXuat = @"
                        UPDATE PHIEUXUAT 
                        SET NgayThanhToan = @NgayThanhToan, NgayYat = @NgayYat, NgayXuat = @NgayXuat, 
                            MaNguoiThanhToan = @MaNguoiThanhToan, MaHang = @MaHang
                        WHERE SoPhieuXuat = @SoPhieuXuat";

                    Bolenh = new SqlCommand(sqlUpdatePhieuXuat, Ketnoi);
                    Bolenh.Parameters.AddWithValue("@SoPhieuXuat", int.Parse(txtSophieuxuat.Text));
                    Bolenh.Parameters.AddWithValue("@NgayThanhToan", dtpNgay.Value);
                    Bolenh.Parameters.AddWithValue("@NgayYat", dtpNgayxuat.Value);
                    Bolenh.Parameters.AddWithValue("@NgayXuat", dtpNgayxuat.Value);
                    Bolenh.Parameters.AddWithValue("@MaNguoiThanhToan", cbxManhanvien.SelectedValue);
                    Bolenh.Parameters.AddWithValue("@MaHang", cbxMahang.SelectedValue);
                    Bolenh.ExecuteNonQuery();

                    // Update HANGXUAT
                    string sqlUpdateHangXuat = @"
                        UPDATE HANGXUAT 
                        SET MaHang = @MaHang, SoLuongXuat = @SoLuongXuat, MaNhanVien = @MaNhanVien
                        WHERE SoPhieuXuat = @SoPhieuXuat";

                    Bolenh = new SqlCommand(sqlUpdateHangXuat, Ketnoi);
                    Bolenh.Parameters.AddWithValue("@SoPhieuXuat", int.Parse(txtSophieuxuat.Text));
                    Bolenh.Parameters.AddWithValue("@MaHang", cbxMahang.SelectedValue);
                    Bolenh.Parameters.AddWithValue("@SoLuongXuat", int.Parse(txtSoluong.Text));
                    Bolenh.Parameters.AddWithValue("@MaNhanVien", cbxManhanvien.SelectedValue);

                    int rowsAffected = Bolenh.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật phiếu xuất kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phiếu xuất kho để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (Ketnoi.State == ConnectionState.Open)
                        Ketnoi.Close();
                }
            }
        }




        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSophieuxuat.Text))
            {
                MessageBox.Show("Vui lòng nhập số phiếu xuất kho cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn sửa thông tin phiếu xuất kho này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (Ketnoi.State == ConnectionState.Closed)
                        Ketnoi.Open();

                    // Update PHIEUXUAT
                    string sqlUpdatePhieuXuat = @"
                        UPDATE PHIEUXUAT 
                        SET NgayThanhToan = @NgayThanhToan, NgayYat = @NgayYat, NgayXuat = @NgayXuat, 
                            MaNguoiThanhToan = @MaNguoiThanhToan, MaHang = @MaHang
                        WHERE SoPhieuXuat = @SoPhieuXuat";

                    Bolenh = new SqlCommand(sqlUpdatePhieuXuat, Ketnoi);
                    Bolenh.Parameters.AddWithValue("@SoPhieuXuat", int.Parse(txtSophieuxuat.Text));
                    Bolenh.Parameters.AddWithValue("@NgayThanhToan", dtpNgay.Value);
                    Bolenh.Parameters.AddWithValue("@NgayYat", dtpNgayxuat.Value);
                    Bolenh.Parameters.AddWithValue("@NgayXuat", dtpNgayxuat.Value);
                    Bolenh.Parameters.AddWithValue("@MaNguoiThanhToan", cbxManhanvien.SelectedValue);
                    Bolenh.Parameters.AddWithValue("@MaHang", cbxMahang.SelectedValue);
                    Bolenh.ExecuteNonQuery();

                    // Update HANGXUAT
                    string sqlUpdateHangXuat = @"
                        UPDATE HANGXUAT 
                        SET MaHang = @MaHang, SoLuongXuat = @SoLuongXuat, MaNhanVien = @MaNhanVien
                        WHERE SoPhieuXuat = @SoPhieuXuat";

                    Bolenh = new SqlCommand(sqlUpdateHangXuat, Ketnoi);
                    Bolenh.Parameters.AddWithValue("@SoPhieuXuat", int.Parse(txtSophieuxuat.Text));
                    Bolenh.Parameters.AddWithValue("@MaHang", cbxMahang.SelectedValue);
                    Bolenh.Parameters.AddWithValue("@SoLuongXuat", int.Parse(txtSoluong.Text));
                    Bolenh.Parameters.AddWithValue("@MaNhanVien", cbxManhanvien.SelectedValue);

                    int rowsAffected = Bolenh.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật phiếu xuất kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phiếu xuất kho để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (Ketnoi.State == ConnectionState.Open)
                        Ketnoi.Close();
                }
            }
        }

        private void btnLuuphieuNK_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtSophieuxuat.Text) ||
                cbxManhanvien.SelectedItem == null ||
                cbxMahang.SelectedItem == null ||
                cbxMathukho.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtSoluong.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin phiếu xuất kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (Ketnoi.State == ConnectionState.Closed)
                    Ketnoi.Open();

                // Convert and validate numeric inputs
                int soPhieuXuatHopDong = int.Parse(txtSophieuxuat.Text);
                int soLuongXuat = int.Parse(txtSoluong.Text);

                // Insert into PHIEUXUAT first
                string sqlInsertPhieuXuat = @"
                    INSERT INTO PHIEUXUAT (SoPhieuXuatHopDong, NgayThanhToan, NgayXuat, MaNguoiThanhToan, MaHang, MaKhoManh)
                    VALUES (@SoPhieuXuatHopDong, @NgayThanhToan, @NgayXuat, @MaNguoiThanhToan, @MaHang, @MaKhoManh);
                    SELECT SCOPE_IDENTITY();";

                using (Bolenh = new SqlCommand(sqlInsertPhieuXuat, Ketnoi))
                {
                    Bolenh.Parameters.AddWithValue("@SoPhieuXuatHopDong", soPhieuXuatHopDong);
                    Bolenh.Parameters.AddWithValue("@NgayThanhToan", dtpNgay.Value);
                    Bolenh.Parameters.AddWithValue("@NgayXuat", dtpNgayxuat.Value);
                    Bolenh.Parameters.AddWithValue("@MaNguoiThanhToan", cbxManhanvien.SelectedValue);
                    Bolenh.Parameters.AddWithValue("@MaHang", cbxMahang.SelectedValue);
                    Bolenh.Parameters.AddWithValue("@MaKhoManh", cbxMathukho.SelectedValue);

                    int soPhieuXuat = Convert.ToInt32(Bolenh.ExecuteScalar());

                    // Insert into HANGXUAT
                    string sqlInsertHangXuat = @"
                        INSERT INTO HANGXUAT (SoPhieuXuat, MaHang, SoLuongXuat, MaNhanVien)
                        VALUES (@SoPhieuXuat, @MaHang, @SoLuongXuat, @MaNhanVien)";

                    using (SqlCommand cmdHangXuat = new SqlCommand(sqlInsertHangXuat, Ketnoi))
                    {
                        cmdHangXuat.Parameters.AddWithValue("@SoPhieuXuat", soPhieuXuat);
                        cmdHangXuat.Parameters.AddWithValue("@MaHang", cbxMahang.SelectedValue);
                        cmdHangXuat.Parameters.AddWithValue("@SoLuongXuat", soLuongXuat);
                        cmdHangXuat.Parameters.AddWithValue("@MaNhanVien", cbxManhanvien.SelectedValue);

                        int rowsAffected = cmdHangXuat.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Lưu phiếu xuất kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            btnNhapmoi_Click(sender, e); // Reset form
                        }
                        else
                        {
                            MessageBox.Show("Lưu phiếu xuất kho thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (FormatException )
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ cho 'Số phiếu xuất kho' và 'Số lượng'!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Ketnoi.State == ConnectionState.Open)
                    Ketnoi.Close();
            }
        }

        private void dgvDanhsachhangXuatkho_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}