using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class ThanhToan : Form
    {
        private SqlConnection Ketnoi;
        private DataSet Dulieu;
        private string chuoiKN; // Chuỗi kết nối toàn cục
        private int maNhanVien; // Mã nhân viên toàn cục
        private string moTa;    // Mô tả hoạt động toàn cục

        public ThanhToan()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                // Sửa câu truy vấn để lấy dữ liệu từ THANHTOAN và CHITIETDONHANG
                string sqlSelected = @"
            SELECT 
                T.SoPhieu, 
                T.LoaiPhieu, 
                T.NgayThanhToan, 
                T.MaNguoiThanhToan, 
                T.MaHang, 
                C.SoLuong, 
                C.DonGia,
                T.TongTien,   
                (C.SoLuong * C.DonGia) AS TongTien
            FROM THANHTOAN T
            LEFT JOIN PHIEUXUAT P ON T.SoPhieuXuat = P.SoPhieuXuat
            LEFT JOIN CHITIETDONHANG C ON P.SoPhieuXuat = C.MaPhieuXuat
            WHERE T.MaHang = C.MaHang OR C.MaHang IS NULL";

                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlSelected, Ketnoi))
                {
                    Dulieu = new DataSet();
                    adapter.Fill(Dulieu);
                    dgvDanhSachThanhToan.DataSource = Dulieu.Tables[0];
                }

                // Tải dữ liệu cho ComboBox Mã hàng
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT Mahang FROM HANGHOA", Ketnoi))
                {
                    DataTable dtMaHang = new DataTable();
                    adapter.Fill(dtMaHang);
                    cbxMaHang.DataSource = dtMaHang;
                    cbxMaHang.DisplayMember = "Mahang";
                    cbxMaHang.ValueMember = "Mahang";
                    cbxMaHang.Enabled = true;
                }

                // Tải danh sách Người thanh toán dựa trên Loại phiếu
                LoadNguoiThanhToan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNguoiThanhToan()
        {
            try
            {
                string sqlNguoiThanhToan = cbxLoaiPhieu.SelectedItem.ToString() == "Nhập"
                    ? "SELECT MaNhanVien AS MaNguoiThanhToan, TenNhanVien AS TenNguoiThanhToan FROM NHANVIEN"
                    : "SELECT MaKhachHang AS MaNguoiThanhToan, TenKhachHang AS TenNguoiThanhToan FROM KHACHHANG";

                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlNguoiThanhToan, Ketnoi))
                {
                    DataTable dtNguoiThanhToan = new DataTable();
                    adapter.Fill(dtNguoiThanhToan);
                    cbxNguoiThanhToan.DataSource = dtNguoiThanhToan;
                    cbxNguoiThanhToan.DisplayMember = "TenNguoiThanhToan"; // Sửa thành tên cột thực tế
                    cbxNguoiThanhToan.ValueMember = "MaNguoiThanhToan";   // Sửa thành tên cột thực tế
                    cbxNguoiThanhToan.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách người thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbxLoaiPhieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadNguoiThanhToan();
        }

        private void CbxMaHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxMaHang.SelectedValue != null)
            {
                try
                {
                    string sqlHangHoa = "SELECT Tenhang FROM HANGHOA WHERE Mahang = @Mahang";
                    using (SqlCommand cmd = new SqlCommand(sqlHangHoa, Ketnoi))
                    {
                        if (Ketnoi.State != ConnectionState.Open) Ketnoi.Open();
                        cmd.Parameters.AddWithValue("@Mahang", cbxMaHang.SelectedValue.ToString());
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtTenHang.Text = reader["Tenhang"].ToString();
                            }
                        }
                        Ketnoi.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải thông tin hàng hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void TinhTongTien(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtSoLuong.Text) && !string.IsNullOrEmpty(txtDonGia.Text))
                {
                    if (int.TryParse(txtSoLuong.Text, out int soLuong) && decimal.TryParse(txtDonGia.Text, out decimal donGia))
                    {
                        decimal tongTien = soLuong * donGia;
                        txtTongTien.Text = tongTien.ToString("N0");
                    }
                    else
                    {
                        txtTongTien.Text = "0";
                    }
                }
                else
                {
                    txtTongTien.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tính tổng tiền: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTongTien.Text = "0";
            }
        }

        private void ThanhToan_Load(object sender, EventArgs e)
        {
            chuoiKN = "Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True";
            Ketnoi = new SqlConnection(chuoiKN);
            Ketnoi.Open();

            // Giả sử maNhanVien được lấy từ thông tin đăng nhập hoặc textbox
            maNhanVien = 1; // Gán giá trị mặc định, thay bằng logic thực tế
            moTa = "Hoạt động thanh toán"; // Gán giá trị mặc định, có thể lấy từ textbox

            // Khởi tạo danh sách Loại phiếu
            cbxLoaiPhieu.Items.AddRange(new string[] { "Nhập", "Xuất" });
            cbxLoaiPhieu.SelectedIndex = 0; // Mặc định chọn "Nhập"

            LoadData();
            Ketnoi.Close();

            // Gán sự kiện tính tổng tiền
            txtSoLuong.TextChanged += TinhTongTien;
            txtDonGia.TextChanged += TinhTongTien;
            // Gán sự kiện thay đổi mã hàng
            cbxMaHang.SelectedIndexChanged += CbxMaHang_SelectedIndexChanged;
            // Gán sự kiện thay đổi loại phiếu
            cbxLoaiPhieu.SelectedIndexChanged += CbxLoaiPhieu_SelectedIndexChanged;
        }

        private void btnThanhtoan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoPhieu.Text) || cbxLoaiPhieu.SelectedIndex == -1 ||
                cbxNguoiThanhToan.SelectedIndex == -1 || cbxMaHang.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) || string.IsNullOrWhiteSpace(txtDonGia.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ketnoi.Open();
                string sqlInsert = "INSERT INTO THANHTOAN (SoPhieu, LoaiPhieu, NgayThanhToan, MaNguoiThanhToan, MaHang, SoLuong, DonGia, TongTien) " +
                                   "VALUES (@SoPhieu, @LoaiPhieu, @NgayThanhToan, @MaNguoiThanhToan, @MaHang, @SoLuong, @DonGia, @TongTien)";
                using (SqlCommand cmd = new SqlCommand(sqlInsert, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@SoPhieu", txtSoPhieu.Text);
                    cmd.Parameters.AddWithValue("@LoaiPhieu", cbxLoaiPhieu.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@NgayThanhToan", dtpNgayThanhToan.Value);
                    cmd.Parameters.AddWithValue("@MaNguoiThanhToan", cbxNguoiThanhToan.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@MaHang", cbxMaHang.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@SoLuong", int.Parse(txtSoLuong.Text));
                    cmd.Parameters.AddWithValue("@DonGia", decimal.Parse(txtDonGia.Text));
                    cmd.Parameters.AddWithValue("@TongTien", decimal.Parse(txtTongTien.Text.Replace(",", "")));

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Thanh toán thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Ketnoi.Close();
            }
        }

        private void btnNhapmoi_Click(object sender, EventArgs e)
        {
            txtSoPhieu.Clear();
            txtSoLuong.Clear();
            txtDonGia.Clear();
            txtTongTien.Clear();
            txtTenHang.Clear();
            txtTongTien.Clear();
            cbxLoaiPhieu.SelectedIndex = 0;
            cbxNguoiThanhToan.SelectedIndex = -1;
            cbxMaHang.SelectedIndex = -1;
            dtpNgayThanhToan.Value = DateTime.Now;
            txtSoPhieu.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoPhieu.Text))
            {
                MessageBox.Show("Vui lòng chọn giao dịch cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa giao dịch này không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Ketnoi.Open();
                    string sqlDelete = "DELETE FROM THANHTOAN WHERE SoPhieu = @SoPhieu";
                    using (SqlCommand cmd = new SqlCommand(sqlDelete, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@SoPhieu", txtSoPhieu.Text);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa giao dịch thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy giao dịch để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Ketnoi.Close();
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoPhieu.Text))
            {
                MessageBox.Show("Vui lòng chọn giao dịch cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(chuoiKN))
                {
                    conn.Open();
                    string sqlUpdate = "UPDATE THANHTOAN SET LoaiPhieu = @LoaiPhieu, NgayThanhToan = @NgayThanhToan, MaNguoiThanhToan = @MaNguoiThanhToan, " +
                                      "MaHang = @MaHang, SoLuong = @SoLuong, DonGia = @DonGia, TongTien = @TongTien WHERE SoPhieu = @SoPhieu";
                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@SoPhieu", SqlDbType.Int) { Value = int.Parse(txtSoPhieu.Text) });
                        cmd.Parameters.Add(new SqlParameter("@LoaiPhieu", SqlDbType.NVarChar) { Value = cbxLoaiPhieu.SelectedItem.ToString() });
                        cmd.Parameters.Add(new SqlParameter("@NgayThanhToan", SqlDbType.Date) { Value = dtpNgayThanhToan.Value });
                        cmd.Parameters.Add(new SqlParameter("@MaNguoiThanhToan", SqlDbType.Int) { Value = int.Parse(cbxNguoiThanhToan.SelectedValue.ToString()) });
                        cmd.Parameters.Add(new SqlParameter("@MaHang", SqlDbType.NVarChar) { Value = cbxMaHang.SelectedValue.ToString() });
                        cmd.Parameters.Add(new SqlParameter("@SoLuong", SqlDbType.Int) { Value = int.Parse(txtSoLuong.Text) });
                        cmd.Parameters.Add(new SqlParameter("@DonGia", SqlDbType.Decimal) { Value = decimal.Parse(txtDonGia.Text) });
                        cmd.Parameters.Add(new SqlParameter("@TongTien", SqlDbType.Decimal) { Value = decimal.Parse(txtTongTien.Text.Replace(",", "")) });

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            btnNhapmoi_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogActivity_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(chuoiKN))
                {
                    conn.Open();
                    string sqlLog = "INSERT INTO LichSuHoatDong (MaNhanVien, ThoiGianHoatDong, MoTa) VALUES (@MaNhanVien, @ThoiGian, @MoTa)";
                    using (SqlCommand cmd = new SqlCommand(sqlLog, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@MaNhanVien", SqlDbType.Int) { Value = maNhanVien });
                        cmd.Parameters.Add(new SqlParameter("@ThoiGian", SqlDbType.DateTime) { Value = DateTime.Now });
                        cmd.Parameters.Add(new SqlParameter("@MoTa", SqlDbType.NVarChar) { Value = moTa });
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi log: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}