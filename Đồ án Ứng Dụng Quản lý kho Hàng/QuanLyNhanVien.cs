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
using Microsoft.VisualBasic;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class QuanLyNhanVien : Form
    {
        private SqlConnection Ketnoi;
        private DataSet Dulieu;
        private string chuoiKN = "Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True";

        public QuanLyNhanVien()
        {
            InitializeComponent();
            Ketnoi = new SqlConnection(chuoiKN);
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                Ketnoi.Open();
                // Tải danh sách nhân viên vào dgvDanhSachNhanVien
                string sqlNhanVien = @"
                    SELECT N.MaNhanVien, N.TenNhanVien, N.NgaySinh, N.GioiTinh, N.DiaChi, N.SoDienThoai, C.TenChucVu, K.TenKho, K.MaKho AS TenKho, K.MaKho
                    FROM NHANVIEN N 
                    JOIN CHUCVU C ON N.MaChucVu = C.MaChucVu
                    LEFT JOIN KHO K ON N.MaKho = K.MaKho";
                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlNhanVien, Ketnoi))
                {
                    Dulieu = new DataSet();
                    adapter.Fill(Dulieu, "NHANVIEN");
                    dgvDanhSachNhanVien.DataSource = Dulieu.Tables["NHANVIEN"];
                }

                // Tải danh sách Mã Nhân Viên vào cbxMaNhanVien
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT MaNhanVien FROM NHANVIEN", Ketnoi))
                {
                    DataTable dtMaNhanVien = new DataTable();
                    adapter.Fill(dtMaNhanVien);
                    cbxMaNhanVien.DataSource = dtMaNhanVien;
                    cbxMaNhanVien.DisplayMember = "MaNhanVien";
                    cbxMaNhanVien.ValueMember = "MaNhanVien";
                    cbxMaNhanVien.Enabled = true;
                }

                // Tải danh sách Chức vụ vào cbxMaChucVu
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT MaChucVu, TenChucVu FROM CHUCVU", Ketnoi))
                {
                    DataTable dtChucVu = new DataTable();
                    adapter.Fill(dtChucVu);
                    cbxMaChucVu.DataSource = dtChucVu;
                    cbxMaChucVu.DisplayMember = "TenChucVu";
                    cbxMaChucVu.ValueMember = "MaChucVu";
                    cbxMaChucVu.Enabled = true;
                }

                // Tải danh sách Kho vào cbxMaKho
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT MaKho, TenKho AS TenKho FROM KHO", Ketnoi))
                {
                    DataTable dtKho = new DataTable();
                    adapter.Fill(dtKho);
                    cbxMaKho.DataSource = dtKho;
                    cbxMaKho.DisplayMember = "TenKho";
                    cbxMaKho.ValueMember = "MaKho";
                    cbxMaKho.Enabled = true;
                }

                // Tải danh sách Sự kiện vào cbxChonSuKien
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT MaSuKien, TenSuKien FROM SUKIENNHANVIEN", Ketnoi))
                {
                    DataTable dtSuKien = new DataTable();
                    adapter.Fill(dtSuKien);
                    cbxChonSuKien.DataSource = dtSuKien;
                    cbxChonSuKien.DisplayMember = "TenSuKien";
                    cbxChonSuKien.ValueMember = "MaSuKien";
                    cbxChonSuKien.Enabled = true;
                }

                // Tải bảng ngày nghỉ và vi phạm vào dgvBangNgayNghiVaViPham
                string sqlNgayNghi = @"
                    SELECT MaSuKien, MaNhanVien, TenSuKien, NgayBatDau, NgayKetThuc, PhuCap
                    FROM SUKIENNHANVIEN
                    WHERE MaNhanVien = @MaNhanVien";
                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlNgayNghi, Ketnoi))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue?.ToString() ?? "");
                    DataTable dtNgayNghi = new DataTable();
                    adapter.Fill(dtNgayNghi);
                    dgvBangNgayNghiVaViPham.DataSource = dtNgayNghi;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Ketnoi.Close();
            }
        }

        private void QuanLyNhanVien_Load(object sender, EventArgs e)
        {
            dtpLichLamViec.Value = DateTime.Now;
            // Thêm giá trị cho cbxGioiTinh
            cbxGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ" });
        }

        private void cbxMaNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxMaNhanVien.SelectedIndex != -1)
            {
                try
                {
                    Ketnoi.Open();
                    // Lấy thông tin nhân viên để hiển thị lên các control
                    string sql = @"
                        SELECT MaNhanVien, TenNhanVien, NgaySinh, GioiTinh, DiaChi, SoDienThoai, MaChucVu, MaKho
                        FROM NHANVIEN
                        WHERE MaNhanVien = @MaNhanVien";
                    using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue.ToString());
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtMaNhanVien.Text = reader["MaNhanVien"].ToString();
                                txtHoTen.Text = reader["TenNhanVien"].ToString();
                                dtpNgaySinh.Value = Convert.ToDateTime(reader["NgaySinh"]);
                                cbxGioiTinh.SelectedItem = reader["GioiTinh"].ToString();
                                txtDiaChi.Text = reader["DiaChi"].ToString();
                                txtSoDienThoai.Text = reader["SoDienThoai"].ToString();
                                cbxMaChucVu.SelectedValue = reader["MaChucVu"].ToString();
                                cbxMaKho.SelectedValue = reader["MaKho"].ToString();
                            }
                        }
                    }

                    // Cập nhật bảng ngày nghỉ và vi phạm
                    string sqlNgayNghi = @"
                        SELECT MaSuKien, MaNhanVien, TenSuKien, NgayBatDau, NgayKetThuc, PhuCap
                        FROM SUKIENNHANVIEN
                        WHERE MaNhanVien = @MaNhanVien";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sqlNgayNghi, Ketnoi))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue?.ToString() ?? "");
                        DataTable dtNgayNghi = new DataTable();
                        adapter.Fill(dtNgayNghi);
                        dgvBangNgayNghiVaViPham.DataSource = dtNgayNghi;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật thông tin nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Ketnoi.Close();
                }
            }
        }

        private void btnXacNhanNgayLe_Click(object sender, EventArgs e)
        {
            if (cbxMaNhanVien.SelectedIndex == -1 || cbxChonSuKien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã Nhân Viên và Sự Kiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ketnoi.Open();
                string sql = @"
                    INSERT INTO SUKIENNHANVIEN (MaSuKien, MaNhanVien, TenSuKien, NgayBatDau, NgayKetThuc, PhuCap)
                    VALUES (@MaSuKien, @MaNhanVien, @TenSuKien, @NgayBatDau, @NgayKetThuc, @PhuCap)";
                using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@MaSuKien", "SK" + DateTime.Now.ToString("yyyyMMddHHmmss"));
                    cmd.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@TenSuKien", "Ngày lễ");
                    cmd.Parameters.AddWithValue("@NgayBatDau", dtpLichLamViec.Value);
                    cmd.Parameters.AddWithValue("@NgayKetThuc", dtpLichLamViec.Value.AddDays(1));
                    cmd.Parameters.AddWithValue("@PhuCap", 500000);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Xác nhận ngày lễ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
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

        private void btnXacNhanTangCa_Click(object sender, EventArgs e)
        {
            if (cbxMaNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã Nhân Viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ketnoi.Open();
                string sql = @"
                    INSERT INTO SUKIENNHANVIEN (MaSuKien, MaNhanVien, TenSuKien, NgayBatDau, NgayKetThuc, PhuCap)
                    VALUES (@MaSuKien, @MaNhanVien, @TenSuKien, @NgayBatDau, @NgayKetThuc, @PhuCap)";
                using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@MaSuKien", "SKTC" + DateTime.Now.ToString("yyyyMMddHHmmss"));
                    cmd.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@TenSuKien", "Tăng ca");
                    cmd.Parameters.AddWithValue("@NgayBatDau", dtpLichLamViec.Value);
                    cmd.Parameters.AddWithValue("@NgayKetThuc", dtpLichLamViec.Value.AddHours(2));
                    cmd.Parameters.AddWithValue("@PhuCap", 200000);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Xác nhận tăng ca thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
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

        private void btnXacNhanTinhToan_Click(object sender, EventArgs e)
        {
            if (cbxMaNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã Nhân Viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ketnoi.Open();
                string sqlSuKien = @"
                    SELECT SUM(DATEDIFF(DAY, NgayBatDau, NgayKetThuc)) AS SoNgayNghi, 
                           SUM(CASE WHEN TenSuKien = 'Tăng ca' THEN DATEDIFF(HOUR, NgayBatDau, NgayKetThuc) ELSE 0 END) AS GioTangCa
                    FROM SUKIENNHANVIEN
                    WHERE MaNhanVien = @MaNhanVien AND MONTH(NgayBatDau) = @Thang AND YEAR(NgayBatDau) = @Nam";
                int soNgayNghi = 0, gioTangCa = 0;
                using (SqlCommand cmd = new SqlCommand(sqlSuKien, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@Thang", dtpLichLamViec.Value.Month);
                    cmd.Parameters.AddWithValue("@Nam", dtpLichLamViec.Value.Year);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            soNgayNghi = reader["SoNgayNghi"] != DBNull.Value ? (int)reader["SoNgayNghi"] : 0;
                            gioTangCa = reader["GioTangCa"] != DBNull.Value ? (int)reader["GioTangCa"] : 0;
                        }
                    }
                }

                string sqlLuongCoBan = "SELECT LuongCoBan FROM CHUCVU C JOIN NHANVIEN N ON C.MaChucVu = N.MaChucVu WHERE N.MaNhanVien = @MaNhanVien";
                decimal luongCoBan = 0;
                using (SqlCommand cmd = new SqlCommand(sqlLuongCoBan, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue.ToString());
                    luongCoBan = (decimal)cmd.ExecuteScalar();
                }

                int soNgayLam = 26 - soNgayNghi;
                decimal luongThang = (luongCoBan / 26) * soNgayLam;
                decimal luongTangCa = gioTangCa * 50000;
                decimal thuong = 1000000;
                decimal phat = soNgayNghi * 200000;
                decimal tongLuong = luongThang + luongTangCa + thuong - phat;

                string sqlLuong = @"
                    INSERT INTO LUONG (MaLuong, MaNhanVien, ThangNam, SoNgayLam, SoNgayNghi, GioTangCa, Phat, Thuong, TongLuong)
                    VALUES (@MaLuong, @MaNhanVien, @ThangNam, @SoNgayLam, @SoNgayNghi, @GioTangCa, @Phat, @Thuong, @TongLuong)";
                using (SqlCommand cmd = new SqlCommand(sqlLuong, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@MaLuong", "L" + DateTime.Now.ToString("yyyyMMddHHmmss"));
                    cmd.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@ThangNam", new DateTime(dtpLichLamViec.Value.Year, dtpLichLamViec.Value.Month, 1));
                    cmd.Parameters.AddWithValue("@SoNgayLam", soNgayLam);
                    cmd.Parameters.AddWithValue("@SoNgayNghi", soNgayNghi);
                    cmd.Parameters.AddWithValue("@GioTangCa", gioTangCa);
                    cmd.Parameters.AddWithValue("@Phat", phat);
                    cmd.Parameters.AddWithValue("@Thuong", thuong);
                    cmd.Parameters.AddWithValue("@TongLuong", tongLuong);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Tính lương thành công! Tổng lương: {tongLuong:N0} VNĐ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ||
                cbxGioiTinh.SelectedIndex == -1 ||
                cbxMaChucVu.SelectedIndex == -1 ||
                cbxMaKho.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ketnoi.Open();

                string sql = @"
                    INSERT INTO NHANVIEN (MaNhanVien, TenNhanVien, NgaySinh, GioiTinh, DiaChi, SoDienThoai, MaChucVu, MaKho)
                    VALUES (@MaNhanVien, @TenNhanVien, @NgaySinh, @GioiTinh, @DiaChi, @SoDienThoai, @MaChucVu, @MaKho)";

                using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", txtMaNhanVien.Text);
                    cmd.Parameters.AddWithValue("@TenNhanVien", txtHoTen.Text);
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                    cmd.Parameters.AddWithValue("@GioiTinh", cbxGioiTinh.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                    cmd.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoai.Text);
                    cmd.Parameters.AddWithValue("@MaChucVu", cbxMaChucVu.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@MaKho", cbxMaKho.SelectedValue.ToString());

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        txtMaNhanVien.Text = "";
                        txtHoTen.Text = "";
                        dtpNgaySinh.Value = DateTime.Now;
                        cbxGioiTinh.SelectedIndex = -1;
                        txtDiaChi.Text = "";
                        txtSoDienThoai.Text = "";
                        cbxMaChucVu.SelectedIndex = -1;
                        cbxMaKho.SelectedIndex = -1;
                    }
                    else
                    {
                        MessageBox.Show("Không thể thêm nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng cho các trường!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnChinhSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text) || cbxMaNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã Nhân Viên để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn sửa thông tin nhân viên này không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Ketnoi.Open();

                    string sql = @"
                        UPDATE NHANVIEN
                        SET TenNhanVien = @TenNhanVien, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, DiaChi = @DiaChi, SoDienThoai = @SoDienThoai, MaChucVu = @MaChucVu, MaKho = @MaKho
                        WHERE MaNhanVien = @MaNhanVien";

                    using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaNhanVien", txtMaNhanVien.Text);
                        cmd.Parameters.AddWithValue("@TenNhanVien", txtHoTen.Text);
                        cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                        cmd.Parameters.AddWithValue("@GioiTinh", cbxGioiTinh.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                        cmd.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoai.Text);
                        cmd.Parameters.AddWithValue("@MaChucVu", cbxMaChucVu.SelectedValue?.ToString());
                        cmd.Parameters.AddWithValue("@MaKho", cbxMaKho.SelectedValue?.ToString());

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Sửa thông tin nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhân viên để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cbxMaNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã Nhân Viên để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Ketnoi.Open();
                    string sql = "DELETE FROM NHANVIEN WHERE MaNhanVien = @MaNhanVien";
                    using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue.ToString());
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Xóa nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            btnXacNhanTinhToan_Click(sender, e);
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            if (cbxMaNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã Nhân Viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Ketnoi.Open();
                string sql = @"
                    SELECT MaLuong, MaNhanVien, ThangNam, SoNgayLam, SoNgayNghi, GioTangCa, Phat, Thuong, TongLuong
                    FROM LUONG
                    WHERE MaNhanVien = @MaNhanVien";
                using (SqlDataAdapter adapter = new SqlDataAdapter(sql, Ketnoi))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue.ToString());
                    DataTable dtLuong = new DataTable();
                    adapter.Fill(dtLuong);
                    if (dtLuong.Rows.Count > 0)
                    {
                        dgvDanhSachNhanVien.DataSource = dtLuong;
                        MessageBox.Show("Báo cáo lương đã được hiển thị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu lương cho nhân viên này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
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