using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class QuanLyXuatHoaDon : Form
    {
        private SqlConnection Ketnoi;
        private SqlDataAdapter Bodocghi;
        private DataSet Dulieu;

        public QuanLyXuatHoaDon()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                string chuoiKN = "Data Source=MOILE;Initial Catalog=QuanLyKhoHang2402;Integrated Security=True;TrustServerCertificate=True";
                Ketnoi = new SqlConnection(chuoiKN);
                Ketnoi.Open();

                // Tải danh sách hóa đơn xuất
                string sqlHoaDon = "SELECT * FROM HOADONXUAT";
                Bodocghi = new SqlDataAdapter(sqlHoaDon, Ketnoi);
                Dulieu = new DataSet();
                Bodocghi.Fill(Dulieu, "HOADONXUAT");
                dgvDanhSachHoaDon.DataSource = Dulieu.Tables["HOADONXUAT"];

                // Đặt tiêu đề cột cho danh sách hóa đơn
                if (dgvDanhSachHoaDon.Columns["MaHoaDonXuat"] != null)
                    dgvDanhSachHoaDon.Columns["MaHoaDonXuat"].HeaderText = "Mã Hóa Đơn";
                if (dgvDanhSachHoaDon.Columns["SoPhieuXuat"] != null)
                    dgvDanhSachHoaDon.Columns["SoPhieuXuat"].HeaderText = "Số Phiếu Xuất";
                if (dgvDanhSachHoaDon.Columns["TenHang"] != null)
                    dgvDanhSachHoaDon.Columns["TenHang"].HeaderText = "Tên Hàng";
                if (dgvDanhSachHoaDon.Columns["SoLuongXuat"] != null)
                    dgvDanhSachHoaDon.Columns["SoLuongXuat"].HeaderText = "Số Lượng Xuất";

                // Tải danh sách nhân viên vào ComboBox
                string sqlNhanVien = "SELECT MaNhanVien, TenNhanVien FROM NHANVIEN";
                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlNhanVien, Ketnoi))
                {
                    DataTable dtNhanVien = new DataTable();
                    adapter.Fill(dtNhanVien);
                    cbxNhanVien.DataSource = dtNhanVien;
                    cbxNhanVien.DisplayMember = "TenNhanVien";
                    cbxNhanVien.ValueMember = "MaNhanVien";
                }

                // Tải danh sách khách hàng vào ComboBox
                string sqlKhachHang = "SELECT MaKhachHang, TenKhachHang FROM KHACHHANG";
                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlKhachHang, Ketnoi))
                {
                    DataTable dtKhachHang = new DataTable();
                    adapter.Fill(dtKhachHang);
                    cbxKhachHang.DataSource = dtKhachHang;
                    cbxKhachHang.DisplayMember = "TenKhachHang";
                    cbxKhachHang.ValueMember = "MaKhachHang";
                }

                // Tải danh sách loại ưu đãi vào ComboBox
                cbxLoaiUuDai.Items.AddRange(new string[] { "Giảm giá 10%", "Tặng quà" });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUuDai_Click(object sender, EventArgs e)
        {
            if (cbxKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng để áp dụng ưu đãi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string loaiUuDai = cbxLoaiUuDai.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(loaiUuDai))
            {
                MessageBox.Show("Vui lòng chọn loại ưu đãi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            int maKhachHang = Convert.ToInt32(cbxKhachHang.SelectedValue);
            string sqlCheck = "SELECT LaKhachQuen FROM KHACHHANG WHERE MaKhachHang = @MaKhachHang";
            using (SqlCommand cmd = new SqlCommand(sqlCheck, Ketnoi))
            {
                cmd.Parameters.AddWithValue("@MaKhachHang", maKhachHang);
                bool laKhachQuen = Convert.ToBoolean(cmd.ExecuteScalar());

                if (laKhachQuen)
                {
                    MessageBox.Show($"Đã áp dụng ưu đãi: {loaiUuDai} cho khách hàng {cbxKhachHang.Text}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Khách hàng này không phải khách hàng quen thuộc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (Form formThem = new Form())
            {
                formThem.Text = "Thêm Hóa Đơn Xuất";
                formThem.Size = new Size(400, 400);

                Label lblMaHang = new Label { Text = "Mã Hàng:", Location = new Point(20, 20), AutoSize = true };
                ComboBox cbMaHang = new ComboBox { Location = new Point(120, 20), Size = new Size(200, 20) };
                string sqlHang = "SELECT MaHang, TenHang FROM HANGHOA";
                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlHang, Ketnoi))
                {
                    DataTable dtHang = new DataTable();
                    adapter.Fill(dtHang);
                    cbMaHang.DataSource = dtHang;
                    cbMaHang.DisplayMember = "TenHang";
                    cbMaHang.ValueMember = "MaHang";
                }

                Label lblSoLuong = new Label { Text = "Số Lượng:", Location = new Point(20, 60), AutoSize = true };
                TextBox txtSoLuong = new TextBox { Location = new Point(120, 60), Size = new Size(200, 20) };

                Label lblDonGia = new Label { Text = "Đơn Giá:", Location = new Point(20, 100), AutoSize = true };
                TextBox txtDonGia = new TextBox { Location = new Point(120, 100), Size = new Size(200, 20) };

                Button btnLuu = new Button { Text = "Lưu", Location = new Point(120, 140), Size = new Size(80, 30) };
                btnLuu.Click += (s, ev) =>
                {
                    if (cbMaHang.SelectedValue == null || string.IsNullOrWhiteSpace(txtSoLuong.Text) || string.IsNullOrWhiteSpace(txtDonGia.Text))
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int maKhachHang = Convert.ToInt32(cbxKhachHang.SelectedValue);
                    int maNhanVien = Convert.ToInt32(cbxNhanVien.SelectedValue);
                    string maHang = cbMaHang.SelectedValue.ToString();
                    int soLuong = Convert.ToInt32(txtSoLuong.Text);
                    decimal donGia = Convert.ToDecimal(txtDonGia.Text);

                    // Tạo phiếu xuất
                    string sqlPhieuXuat = "INSERT INTO PHIEUXUAT (SoPhieuXuatHopDong, NgayThanhToan, NgayYat, MaNguoiThanhToan, MaHang, MaKhachHang) " +
                                         "VALUES (@SoPhieuXuatHopDong, GETDATE(), GETDATE(), @MaNhanVien, @MaHang, @MaKhachHang); " +
                                         "SELECT SCOPE_IDENTITY();";
                    int soPhieuXuat;
                    using (SqlCommand cmd = new SqlCommand(sqlPhieuXuat, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@SoPhieuXuatHopDong", 1); // Giả sử
                        cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        cmd.Parameters.AddWithValue("@MaHang", maHang);
                        cmd.Parameters.AddWithValue("@MaKhachHang", maKhachHang);
                        soPhieuXuat = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Tạo chi tiết đơn hàng
                    string sqlChiTiet = "INSERT INTO CHITIETDONHANG (MaPhieuXuat, MaHang, SoLuong, DonGia) " +
                                       "VALUES (@MaPhieuXuat, @MaHang, @SoLuong, @DonGia)";
                    using (SqlCommand cmd = new SqlCommand(sqlChiTiet, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaPhieuXuat", soPhieuXuat);
                        cmd.Parameters.AddWithValue("@MaHang", maHang);
                        cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                        cmd.Parameters.AddWithValue("@DonGia", donGia);
                        cmd.ExecuteNonQuery();
                    }

                    // Tạo hóa đơn xuất
                    string sqlHoaDon = "INSERT INTO HOADONXUAT (SoPhieuXuat, TenHang, SoLuongXuat) " +
                                      "VALUES (@SoPhieuXuat, @TenHang, @SoLuongXuat)";
                    using (SqlCommand cmd = new SqlCommand(sqlHoaDon, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@SoPhieuXuat", soPhieuXuat);
                        cmd.Parameters.AddWithValue("@TenHang", cbMaHang.Text);
                        cmd.Parameters.AddWithValue("@SoLuongXuat", soLuong);
                        cmd.ExecuteNonQuery();
                    }

                    // Cập nhật thông tin khách hàng
                    decimal tongTien = soLuong * donGia;
                    CapNhatKhachHangSauMuaHang(maKhachHang, tongTien);

                    MessageBox.Show("Đã thêm hóa đơn xuất mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    formThem.Close();
                };

                formThem.Controls.AddRange(new Control[] { lblMaHang, cbMaHang, lblSoLuong, txtSoLuong, lblDonGia, txtDonGia, btnLuu });
                formThem.ShowDialog();
            }
        }

        private void btnChinhSua_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maHoaDonXuat = Convert.ToInt32(dgvDanhSachHoaDon.SelectedRows[0].Cells["MaHoaDonXuat"].Value);
            int soPhieuXuat = Convert.ToInt32(dgvDanhSachHoaDon.SelectedRows[0].Cells["SoPhieuXuat"].Value);
            string tenHang = dgvDanhSachHoaDon.SelectedRows[0].Cells["TenHang"].Value.ToString();
            int soLuongXuat = Convert.ToInt32(dgvDanhSachHoaDon.SelectedRows[0].Cells["SoLuongXuat"].Value);

            using (Form formChinhSua = new Form())
            {
                formChinhSua.Text = "Chỉnh Sửa Hóa Đơn Xuất";
                formChinhSua.Size = new Size(400, 300);

                Label lblTenHang = new Label { Text = "Tên Hàng:", Location = new Point(20, 20), AutoSize = true };
                TextBox txtTenHang = new TextBox { Location = new Point(120, 20), Size = new Size(200, 20), Text = tenHang };

                Label lblSoLuong = new Label { Text = "Số Lượng:", Location = new Point(20, 60), AutoSize = true };
                TextBox txtSoLuong = new TextBox { Location = new Point(120, 60), Size = new Size(200, 20), Text = soLuongXuat.ToString() };

                Button btnLuu = new Button { Text = "Lưu", Location = new Point(120, 100), Size = new Size(80, 30) };
                btnLuu.Click += (s, ev) =>
                {
                    if (string.IsNullOrWhiteSpace(txtTenHang.Text) || string.IsNullOrWhiteSpace(txtSoLuong.Text))
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sqlUpdate = "UPDATE HOADONXUAT SET TenHang = @TenHang, SoLuongXuat = @SoLuongXuat WHERE MaHoaDonXuat = @MaHoaDonXuat";
                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@TenHang", txtTenHang.Text);
                        cmd.Parameters.AddWithValue("@SoLuongXuat", Convert.ToInt32(txtSoLuong.Text));
                        cmd.Parameters.AddWithValue("@MaHoaDonXuat", maHoaDonXuat);
                        cmd.ExecuteNonQuery();
                    }

                    // Cập nhật chi tiết đơn hàng
                    string sqlUpdateChiTiet = "UPDATE CHITIETDONHANG SET SoLuong = @SoLuong WHERE MaPhieuXuat = @MaPhieuXuat";
                    using (SqlCommand cmd = new SqlCommand(sqlUpdateChiTiet, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@SoLuong", Convert.ToInt32(txtSoLuong.Text));
                        cmd.Parameters.AddWithValue("@MaPhieuXuat", soPhieuXuat);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Đã cập nhật hóa đơn xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    formChinhSua.Close();
                };

                formChinhSua.Controls.AddRange(new Control[] { lblTenHang, txtTenHang, lblSoLuong, txtSoLuong, btnLuu });
                formChinhSua.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maHoaDonXuat = Convert.ToInt32(dgvDanhSachHoaDon.SelectedRows[0].Cells["MaHoaDonXuat"].Value);
            int soPhieuXuat = Convert.ToInt32(dgvDanhSachHoaDon.SelectedRows[0].Cells["SoPhieuXuat"].Value);

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Xóa chi tiết đơn hàng
                string sqlDeleteChiTiet = "DELETE FROM CHITIETDONHANG WHERE MaPhieuXuat = @MaPhieuXuat";
                using (SqlCommand cmd = new SqlCommand(sqlDeleteChiTiet, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@MaPhieuXuat", soPhieuXuat);
                    cmd.ExecuteNonQuery();
                }

                // Xóa hóa đơn xuất
                string sqlDeleteHoaDon = "DELETE FROM HOADONXUAT WHERE MaHoaDonXuat = @MaHoaDonXuat";
                using (SqlCommand cmd = new SqlCommand(sqlDeleteHoaDon, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@MaHoaDonXuat", maHoaDonXuat);
                    cmd.ExecuteNonQuery();
                }

                // Xóa phiếu xuất
                string sqlDeletePhieuXuat = "DELETE FROM PHIEUXUAT WHERE SoPhieuXuat = @SoPhieuXuat";
                using (SqlCommand cmd = new SqlCommand(sqlDeletePhieuXuat, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@SoPhieuXuat", soPhieuXuat);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Đã xóa hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void btnTinhTien_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để tính tiền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soPhieuXuat = Convert.ToInt32(dgvDanhSachHoaDon.SelectedRows[0].Cells["SoPhieuXuat"].Value);
            string sqlTinhTien = "SELECT SUM(SoLuong * DonGia) AS TongTien FROM CHITIETDONHANG WHERE MaPhieuXuat = @MaPhieuXuat";
            using (SqlCommand cmd = new SqlCommand(sqlTinhTien, Ketnoi))
            {
                cmd.Parameters.AddWithValue("@MaPhieuXuat", soPhieuXuat);
                decimal tongTien = Convert.ToDecimal(cmd.ExecuteScalar());
                MessageBox.Show($"Tổng tiền: {tongTien:C}", "Tính Tiền", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soPhieuXuat = Convert.ToInt32(dgvDanhSachHoaDon.SelectedRows[0].Cells["SoPhieuXuat"].Value);
            string sqlHoaDon = "SELECT PX.NgayThanhToan, NV.TenNhanVien, KH.TenKhachHang, H.TenHang, H.SoLuongXuat, CTDH.DonGia " +
                              "FROM HOADONXUAT H " +
                              "INNER JOIN PHIEUXUAT PX ON H.SoPhieuXuat = PX.SoPhieuXuat " +
                              "INNER JOIN NHANVIEN NV ON PX.MaNguoiThanhToan = NV.MaNhanVien " +
                              "INNER JOIN KHACHHANG KH ON PX.MaKhachHang = KH.MaKhachHang " +
                              "INNER JOIN CHITIETDONHANG CTDH ON H.SoPhieuXuat = CTDH.MaPhieuXuat " +
                              "WHERE H.SoPhieuXuat = @SoPhieuXuat";
            using (SqlDataAdapter adapter = new SqlDataAdapter(sqlHoaDon, Ketnoi))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@SoPhieuXuat", soPhieuXuat);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string message = "HÓA ĐƠN XUẤT\n" +
                                    $"Ngày xuất: {row["NgayThanhToan"]}\n" +
                                    $"Nhân viên: {row["TenNhanVien"]}\n" +
                                    $"Khách hàng: {row["TenKhachHang"]}\n" +
                                    $"Tên hàng: {row["TenHang"]}\n" +
                                    $"Số lượng: {row["SoLuongXuat"]}\n" +
                                    $"Đơn giá: {row["DonGia"]:C}\n" +
                                    $"Tổng tiền: {(Convert.ToInt32(row["SoLuongXuat"]) * Convert.ToDecimal(row["DonGia"])):C}";
                    MessageBox.Show(message, "In Hóa Đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            string sqlBaoCao = "SELECT PX.NgayThanhToan, NV.TenNhanVien, KH.TenKhachHang, SUM(H.SoLuongXuat * CTDH.DonGia) AS TongTien " +
                              "FROM HOADONXUAT H " +
                              "INNER JOIN PHIEUXUAT PX ON H.SoPhieuXuat = PX.SoPhieuXuat " +
                              "INNER JOIN NHANVIEN NV ON PX.MaNguoiThanhToan = NV.MaNhanVien " +
                              "INNER JOIN KHACHHANG KH ON PX.MaKhachHang = KH.MaKhachHang " +
                              "INNER JOIN CHITIETDONHANG CTDH ON H.SoPhieuXuat = CTDH.MaPhieuXuat " +
                              "GROUP BY PX.NgayThanhToan, NV.TenNhanVien, KH.TenKhachHang";
            using (SqlDataAdapter adapter = new SqlDataAdapter(sqlBaoCao, Ketnoi))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                string message = "BÁO CÁO HÓA ĐƠN XUẤT\n";
                foreach (DataRow row in dt.Rows)
                {
                    message += $"Ngày: {row["NgayThanhToan"]}, Nhân viên: {row["TenNhanVien"]}, Khách hàng: {row["TenKhachHang"]}, Tổng tiền: {row["TongTien"]:C}\n";
                }
                MessageBox.Show(message, "Báo Cáo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Ketnoi.Close();
                this.Close();
            }
        }

        private void dgvDanhSachHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvDanhSachHoaDon.Rows[e.RowIndex].Selected = true;

                // Tải chi tiết đơn hàng vào bảng sản phẩm
                int soPhieuXuat = Convert.ToInt32(dgvDanhSachHoaDon.Rows[e.RowIndex].Cells["SoPhieuXuat"].Value);
                string sqlChiTiet = "SELECT MaChiTietDonHang, MaHang, SoLuong, DonGia FROM CHITIETDONHANG WHERE MaPhieuXuat = @MaPhieuXuat";
                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlChiTiet, Ketnoi))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@MaPhieuXuat", soPhieuXuat);
                    DataTable dtChiTiet = new DataTable();
                    adapter.Fill(dtChiTiet);
                    dgvBangSanPham.DataSource = dtChiTiet;

                    // Đặt tiêu đề cột cho bảng sản phẩm
                    if (dgvBangSanPham.Columns["MaChiTietDonHang"] != null)
                        dgvBangSanPham.Columns["MaChiTietDonHang"].HeaderText = "Mã Chi Tiết";
                    if (dgvBangSanPham.Columns["MaHang"] != null)
                        dgvBangSanPham.Columns["MaHang"].HeaderText = "Mã Hàng";
                    if (dgvBangSanPham.Columns["SoLuong"] != null)
                        dgvBangSanPham.Columns["SoLuong"].HeaderText = "Số Lượng";
                    if (dgvBangSanPham.Columns["DonGia"] != null)
                        dgvBangSanPham.Columns["DonGia"].HeaderText = "Đơn Giá";
                }
            }
        }

        private void dgvBangSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvBangSanPham.Rows[e.RowIndex].Selected = true;
            }
        }

        // Phương thức cập nhật thông tin khách hàng sau khi mua hàng
        private void CapNhatKhachHangSauMuaHang(int maKhachHang, decimal tongTienMua)
        {
            // Tăng lượt mua và tổng chi tiêu
            string sqlUpdate = "UPDATE KHACHHANG SET LuotMua = LuotMua + 1, TongChiTieu = TongChiTieu + @TongTien WHERE MaKhachHang = @MaKhachHang";
            using (SqlCommand cmd = new SqlCommand(sqlUpdate, Ketnoi))
            {
                cmd.Parameters.AddWithValue("@TongTien", tongTienMua);
                cmd.Parameters.AddWithValue("@MaKhachHang", maKhachHang);
                cmd.ExecuteNonQuery();
            }

            // Kiểm tra điều kiện để trở thành khách quen
            string sqlCheck = "SELECT LuotMua, TongChiTieu FROM KHACHHANG WHERE MaKhachHang = @MaKhachHang";
            using (SqlCommand cmd = new SqlCommand(sqlCheck, Ketnoi))
            {
                cmd.Parameters.AddWithValue("@MaKhachHang", maKhachHang);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int luotMua = reader.GetInt32(0);
                        decimal tongChiTieu = reader.GetDecimal(1);

                        // Điều kiện: Mua >= 5 lần hoặc tổng chi tiêu >= 5,000,000
                        bool laKhachQuen = luotMua >= 5 || tongChiTieu >= 5000000;
                        reader.Close();

                        string sqlUpdateQuen = "UPDATE KHACHHANG SET LaKhachQuen = @LaKhachQuen WHERE MaKhachHang = @MaKhachHang";
                        using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdateQuen, Ketnoi))
                        {
                            cmdUpdate.Parameters.AddWithValue("@LaKhachQuen", laKhachQuen ? 1 : 0);
                            cmdUpdate.Parameters.AddWithValue("@MaKhachHang", maKhachHang);
                            cmdUpdate.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }
}