using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class Timhangxuatkho : Form
    {
        private SqlConnection Ketnoi;
        private SqlDataAdapter Bodocghi;
        private DataSet Dulieu;

        public Timhangxuatkho()
        {
            InitializeComponent();
        }

        private void LoadData(string maHang = "", string soPhieuXuat = "", DateTime? ngayXuat = null)
        {
            try
            {
                string connectionString = "Data Source=MOILE;Initial Catalog=QuanLyKhoHang2402;Integrated Security=True;TrustServerCertificate=True";
                using (Ketnoi = new SqlConnection(connectionString))
                {
                    Ketnoi.Open();

                    string sqlSelected = @"
                        SELECT HX.MaHangXuat, HX.SoPhieuXuat, HX.MaHang, HX.SoLuongXuat, 
                               PX.NgayXuat, PX.MaNguoiThanhToan, HH.TenHang, NV.TenNhanVien
                        FROM HANGXUAT HX
                        JOIN PHIEUXUAT PX ON HX.SoPhieuXuat = PX.SoPhieuXuat
                        JOIN HANGHOA HH ON HX.MaHang = HH.MaHang
                        JOIN NHANVIEN NV ON PX.MaNguoiThanhToan = NV.MaNhanVien
                        WHERE (@MaHang = '' OR HX.MaHang = @MaHang)
                          AND (@SoPhieuXuat = '' OR HX.SoPhieuXuat = @SoPhieuXuat)
                          AND (@NgayXuat IS NULL OR CAST(PX.NgayXuat AS DATE) = CAST(@NgayXuat AS DATE))";

                    using (Bodocghi = new SqlDataAdapter(sqlSelected, Ketnoi))
                    {
                        Bodocghi.SelectCommand.Parameters.AddWithValue("@MaHang", maHang);
                        Bodocghi.SelectCommand.Parameters.AddWithValue("@SoPhieuXuat", soPhieuXuat);
                        Bodocghi.SelectCommand.Parameters.AddWithValue("@NgayXuat", (object)ngayXuat ?? DBNull.Value);

                        Dulieu = new DataSet();
                        Bodocghi.Fill(Dulieu);

                        // Bind data to the appropriate DataGridView based on the search criterion
                        if (!string.IsNullOrEmpty(maHang))
                        {
                            dgvDanhsachmahang.DataSource = Dulieu.Tables[0];
                        }
                        else if (!string.IsNullOrEmpty(soPhieuXuat))
                        {
                            dgvDanhsachsophieu.DataSource = Dulieu.Tables[0];
                        }
                        else if (ngayXuat.HasValue)
                        {
                            dgvDanhsachngayxuat.DataSource = Dulieu.Tables[0];
                        }
                        else
                        {
                            // If no specific criterion, update all grids (e.g., on form load)
                            dgvDanhsachmahang.DataSource = Dulieu.Tables[0];
                            dgvDanhsachsophieu.DataSource = Dulieu.Tables[0];
                            dgvDanhsachngayxuat.DataSource = Dulieu.Tables[0];
                        }

                        if (Dulieu.Tables[0].Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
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
                string connectionString = "Data Source=MOILE;Initial Catalog=QuanLyKhoHang2402;Integrated Security=True;TrustServerCertificate=True";
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new ConfigurationErrorsException("Chuỗi kết nối 'QuanLyKhoHangConnection' không được tìm thấy trong cấu hình.");
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MaHang, TenHang FROM HANGHOA";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            cbxMahangxuat.DataSource = dt;
                            cbxMahangxuat.DisplayMember = "TenHang"; // Display the item name
                            cbxMahangxuat.ValueMember = "MaHang";    // Use MaHang as the value
                        }
                        else
                        {
                            MessageBox.Show("Không có dữ liệu hàng hóa để hiển thị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (ConfigurationErrorsException ex)
            {
                MessageBox.Show($"Lỗi cấu hình: {ex.Message}. Vui lòng kiểm tra file App.config và xóa mục trùng lặp 'QuanLyKhoHangConnection'.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi kết nối SQL Server: {ex.Message}. Vui lòng kiểm tra máy chủ 'MOILE' và cấu hình SQL Server.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnTimkiemMH_Click(object sender, EventArgs e)
        {
            if (cbxMahangxuat.SelectedIndex == -1 || string.IsNullOrEmpty(cbxMahangxuat.SelectedValue?.ToString()))
            {
                MessageBox.Show("Vui lòng chọn mã hàng để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHang = cbxMahangxuat.SelectedValue.ToString();
            LoadData(maHang: maHang);
        }

        private void Timhangxuatkho_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                LoadComboBoxData();
                LoadData();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cbxMahangxuat.SelectedIndex = -1;
            txtSophieuxuat.Clear();
            // Assuming txtNgayXuat is a TextBox for now
            txtNgayXuat.Text = DateTime.Now.ToString("dd/MM/yyyy");
            LoadData();
        }

        private void btnTimKiemSoPhieuXuat_Click(object sender, EventArgs e)
        {
            string soPhieuXuat = txtSophieuxuat.Text.Trim();

            if (string.IsNullOrEmpty(soPhieuXuat))
            {
                MessageBox.Show("Vui lòng nhập số phiếu xuất để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(soPhieuXuat, out int soPhieu))
            {
                MessageBox.Show("Số phiếu xuất phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadData(soPhieuXuat: soPhieuXuat);
        }

        private void btnTimkiemngayxuat_Click(object sender, EventArgs e)
        {
            string ngayXuatStr = txtNgayXuat.Text.Trim();

            if (string.IsNullOrEmpty(ngayXuatStr))
            {
                MessageBox.Show("Vui lòng nhập ngày xuất để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DateTime.TryParse(ngayXuatStr, out DateTime ngayXuat))
            {
                MessageBox.Show("Định dạng ngày không hợp lệ! Vui lòng dùng định dạng dd/MM/yyyy.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadData(ngayXuat: ngayXuat);
        }
    }
}