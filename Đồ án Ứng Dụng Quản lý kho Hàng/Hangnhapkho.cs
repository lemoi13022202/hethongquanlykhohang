using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class Hangnhapkho : Form
    {
        private SqlConnection Ketnoi;
        private SqlDataAdapter Bodocghi;
        private SqlCommand Bolenh;
        private DataSet Dulieu;

        public Hangnhapkho()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                // Sửa G.Gia thành PN.Gia
                string sqlSelected = @"
                    SELECT PN.SoPhieuNhap AS SoPhieu, NV.TenNhanVien AS NguoiNhap, PN.NgayThanhToan AS NgayNhap, 
                           KM.TenKhoManh AS MaKho, HH.TenHang AS MaHang, HN.SoLuongNhap AS SoLuongThuc, PN.Gia AS Gia,
                           HN.SoLuongGiu AS SoLuongDat
                    FROM PHIEUNHAP PN
                    INNER JOIN HANGNHAP HN ON PN.SoPhieuNhap = HN.SoPhieuNhap
                    INNER JOIN NHANVIEN NV ON PN.MaNguoiThanhToan = NV.MaNhanVien
                    INNER JOIN KHOMANH KM ON PN.MaKhoManh = KM.MaKhoManh
                    INNER JOIN HANGHOA HH ON HN.MaHang = HH.MaHang";

                using (Bodocghi = new SqlDataAdapter(sqlSelected, Ketnoi))
                {
                    Dulieu = new DataSet();
                    Bodocghi.Fill(Dulieu);
                    dgvDanhsachhangnhapkho.DataSource = Dulieu.Tables[0];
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
                // Tải dữ liệu cho cbxNguoinhap từ bảng NHANVIEN
                string sqlNguoiNhap = "SELECT MaNhanVien, TenNhanVien FROM NHANVIEN";
                using (SqlDataAdapter da = new SqlDataAdapter(sqlNguoiNhap, Ketnoi))
                {
                    DataTable dtNguoiNhap = new DataTable();
                    da.Fill(dtNguoiNhap);
                    cbxNguoinhap.DataSource = dtNguoiNhap;
                    cbxNguoinhap.DisplayMember = "TenNhanVien";
                    cbxNguoinhap.ValueMember = "MaNhanVien";
                }

                // Tải dữ liệu cho cbxMakho từ bảng KHOMANH
                string sqlMaKho = "SELECT MaKhoManh, TenKhoManh FROM KHOMANH";
                using (SqlDataAdapter da = new SqlDataAdapter(sqlMaKho, Ketnoi))
                {
                    DataTable dtMaKho = new DataTable();
                    da.Fill(dtMaKho);
                    cbxMakho.DataSource = dtMaKho;
                    cbxMakho.DisplayMember = "TenKhoManh";
                    cbxMakho.ValueMember = "MaKhoManh";
                }

                // Tải dữ liệu cho cbxMahang từ bảng HANGHOA
                string sqlMaHang = "SELECT MaHang, TenHang FROM HANGHOA";
                using (SqlDataAdapter da = new SqlDataAdapter(sqlMaHang, Ketnoi))
                {
                    DataTable dtMaHang = new DataTable();
                    da.Fill(dtMaHang);
                    cbxMahang.DataSource = dtMaHang;
                    cbxMahang.DisplayMember = "TenHang";
                    cbxMahang.ValueMember = "MaHang";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Hangnhapkho_Load(object sender, EventArgs e)
        {
            string chuoiKN = "Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True";
            Ketnoi = new SqlConnection(chuoiKN);
            try
            {
                Ketnoi.Open();
                LoadData();
                LoadComboBoxData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Ketnoi.State == ConnectionState.Open)
                    Ketnoi.Close();
            }
        }

        private void btnNhapMoi_Click(object sender, EventArgs e)
        {
            txtSophieu.Text = "";
            cbxNguoinhap.SelectedIndex = -1;
            dtpNgaynhap.Value = DateTime.Now;
            cbxMakho.SelectedIndex = -1;
            cbxMahang.SelectedIndex = -1;
            txtSodathang.Text = "";
            txtSothucnhap.Text = "";
            txtDongia.Text = "";
            txtLydonhaphang.Text = "";
        }

        private void btnTaophieu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSophieu.Text) ||
                cbxNguoinhap.SelectedIndex == -1 ||
                cbxMakho.SelectedIndex == -1 ||
                cbxMahang.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtSodathang.Text) ||
                string.IsNullOrWhiteSpace(txtSothucnhap.Text) ||
                string.IsNullOrWhiteSpace(txtDongia.Text) ||
                string.IsNullOrWhiteSpace(txtLydonhaphang.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ketnoi.Open();

                // Insert into PHIEUNHAP first (bao gồm cột Gia)
                string sqlInsertPhieuNhap = @"
                    INSERT INTO PHIEUNHAP (SoPhieuNhapHopDong, NgayThanhToan, MaNguoiThanhToan, MaKhoManh, LyDoNhap, Gia)
                    VALUES (@SoPhieuNhapHopDong, @NgayThanhToan, @MaNguoiThanhToan, @MaKhoManh, @LyDoNhap, @Gia);
                    SELECT SCOPE_IDENTITY();";

                using (Bolenh = new SqlCommand(sqlInsertPhieuNhap, Ketnoi))
                {
                    Bolenh.Parameters.AddWithValue("@SoPhieuNhapHopDong", int.Parse(txtSophieu.Text));
                    Bolenh.Parameters.AddWithValue("@NgayThanhToan", dtpNgaynhap.Value);
                    Bolenh.Parameters.AddWithValue("@MaNguoiThanhToan", int.Parse(cbxNguoinhap.SelectedValue.ToString()));
                    Bolenh.Parameters.AddWithValue("@MaKhoManh", cbxMakho.SelectedValue.ToString());
                    Bolenh.Parameters.AddWithValue("@LyDoNhap", txtLydonhaphang.Text);
                    Bolenh.Parameters.AddWithValue("@Gia", decimal.Parse(txtDongia.Text));

                    int soPhieuNhap = Convert.ToInt32(Bolenh.ExecuteScalar());

                    // Insert into HANGNHAP (xóa DonGia)
                    string sqlInsertHangNhap = @"
                        INSERT INTO HANGNHAP (SoPhieuNhap, MaHang, SoLuongNhap, SoLuongGiu)
                        VALUES (@SoPhieuNhap, @MaHang, @SoLuongNhap, @SoLuongGiu)";

                    using (Bolenh = new SqlCommand(sqlInsertHangNhap, Ketnoi))
                    {
                        Bolenh.Parameters.AddWithValue("@SoPhieuNhap", soPhieuNhap);
                        Bolenh.Parameters.AddWithValue("@MaHang", cbxMahang.SelectedValue.ToString());
                        Bolenh.Parameters.AddWithValue("@SoLuongNhap", int.Parse(txtSothucnhap.Text));
                        Bolenh.Parameters.AddWithValue("@SoLuongGiu", int.Parse(txtSodathang.Text));

                        int rowsAffected = Bolenh.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Tạo phiếu nhập kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            btnNhapMoi_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Không thể tạo phiếu nhập kho!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số cho Số phiếu, Số lượng, và Giá!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSophieu.Text))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập kho cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu nhập kho này không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Ketnoi.Open();

                    // Delete from HANGNHAP first due to foreign key constraints
                    string sqlDeleteHangNhap = "DELETE FROM HANGNHAP WHERE SoPhieuNhap = @SoPhieuNhap";
                    using (Bolenh = new SqlCommand(sqlDeleteHangNhap, Ketnoi))
                    {
                        Bolenh.Parameters.AddWithValue("@SoPhieuNhap", int.Parse(txtSophieu.Text));
                        Bolenh.ExecuteNonQuery();
                    }

                    // Then delete from PHIEUNHAP
                    string sqlDeletePhieuNhap = "DELETE FROM PHIEUNHAP WHERE SoPhieuNhap = @SoPhieuNhap";
                    using (Bolenh = new SqlCommand(sqlDeletePhieuNhap, Ketnoi))
                    {
                        Bolenh.Parameters.AddWithValue("@SoPhieuNhap", int.Parse(txtSophieu.Text));
                        int rowsAffected = Bolenh.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa phiếu nhập kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            btnNhapMoi_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy phiếu nhập kho để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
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
            if (string.IsNullOrWhiteSpace(txtSophieu.Text))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập kho cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn sửa thông tin phiếu nhập kho này không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Ketnoi.Open();

                    // Update PHIEUNHAP (bao gồm Gia)
                    string sqlUpdatePhieuNhap = @"
                        UPDATE PHIEUNHAP 
                        SET NgayThanhToan = @NgayThanhToan, MaNguoiThanhToan = @MaNguoiThanhToan, 
                            MaKhoManh = @MaKhoManh, LyDoNhap = @LyDoNhap, Gia = @Gia
                        WHERE SoPhieuNhap = @SoPhieuNhap";

                    using (Bolenh = new SqlCommand(sqlUpdatePhieuNhap, Ketnoi))
                    {
                        Bolenh.Parameters.AddWithValue("@SoPhieuNhap", int.Parse(txtSophieu.Text));
                        Bolenh.Parameters.AddWithValue("@NgayThanhToan", dtpNgaynhap.Value);
                        Bolenh.Parameters.AddWithValue("@MaNguoiThanhToan", int.Parse(cbxNguoinhap.SelectedValue.ToString()));
                        Bolenh.Parameters.AddWithValue("@MaKhoManh", cbxMakho.SelectedValue.ToString());
                        Bolenh.Parameters.AddWithValue("@LyDoNhap", txtLydonhaphang.Text);
                        Bolenh.Parameters.AddWithValue("@Gia", decimal.Parse(txtDongia.Text));
                        Bolenh.ExecuteNonQuery();
                    }

                    // Update HANGNHAP (xóa DonGia)
                    string sqlUpdateHangNhap = @"
                        UPDATE HANGNHAP 
                        SET MaHang = @MaHang, SoLuongNhap = @SoLuongNhap, SoLuongGiu = @SoLuongGiu
                        WHERE SoPhieuNhap = @SoPhieuNhap";

                    using (Bolenh = new SqlCommand(sqlUpdateHangNhap, Ketnoi))
                    {
                        Bolenh.Parameters.AddWithValue("@SoPhieuNhap", int.Parse(txtSophieu.Text));
                        Bolenh.Parameters.AddWithValue("@MaHang", cbxMahang.SelectedValue.ToString());
                        Bolenh.Parameters.AddWithValue("@SoLuongNhap", int.Parse(txtSothucnhap.Text));
                        Bolenh.Parameters.AddWithValue("@SoLuongGiu", int.Parse(txtSodathang.Text));

                        int rowsAffected = Bolenh.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật phiếu nhập kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            btnNhapMoi_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy phiếu nhập kho để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Vui lòng nhập đúng định dạng số cho Số phiếu, Số lượng, và Giá!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

       /* private void btnLuuphieuNK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSophieu.Text) ||
                cbxMakho.SelectedItem == null ||
                cbxNguoinhap.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtLydonhaphang.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin phiếu nhập kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ketnoi.Open();

                // Insert into PHIEUNHAP only (bao gồm Gia)
                string sqlInsert = @"
                    INSERT INTO PHIEUNHAP (SoPhieuNhapHopDong, NgayThanhToan, MaNguoiThanhToan, MaKhoManh, LyDoNhap, Gia)
                    VALUES (@SoPhieuNhapHopDong, @NgayThanhToan, @MaNguoiThanhToan, @MaKhoManh, @LyDoNhap, @Gia)";

                using (Bolenh = new SqlCommand(sqlInsert, Ketnoi))
                {
                    Bolenh.Parameters.AddWithValue("@SoPhieuNhapHopDong", int.Parse(txtSophieu.Text));
                    Bolenh.Parameters.AddWithValue("@NgayThanhToan", dtpNgaynhap.Value);
                    Bolenh.Parameters.AddWithValue("@MaNguoiThanhToan", int.Parse(cbxNguoinhap.SelectedValue.ToString()));
                    Bolenh.Parameters.AddWithValue("@MaKhoManh", cbxMakho.SelectedValue.ToString());
                    Bolenh.Parameters.AddWithValue("@LyDoNhap", txtLydonhaphang.Text);
                    Bolenh.Parameters.AddWithValue("@Gia", decimal.Parse(txtDongia.Text));

                    int rowsAffected = Bolenh.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Lưu phiếu nhập kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        btnNhapMoi_Click(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Lưu phiếu nhập kho thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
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
        }*/

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        
    }
}