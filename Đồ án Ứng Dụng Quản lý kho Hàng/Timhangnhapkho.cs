using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class Timhangnhapkho : Form
    {
        private SqlConnection Ketnoi;
        private SqlDataAdapter Bodocghi;
        private DataSet Dulieu;

        public Timhangnhapkho()
        {
            InitializeComponent();
        }

        private void LoadData(string maHang = "", string soPhieuNhap = "", DateTime? ngayNhap = null)
        {
            try
            {
                string connectionString = "Data Source=MOILE;Initial Catalog=QuanLyKhoHang2402;Integrated Security=True;TrustServerCertificate=True";
                using (Ketnoi = new SqlConnection(connectionString))
                {
                    Ketnoi.Open();

                    string sqlSelected = @"
                        SELECT HN.MaHangNhap, HN.SoPhieuNhap, HN.MaHang, HN.SoLuongNhap, 
                               PN.NgayThanhToan, PN.MaNguoiThanhToan, HH.TenHang, NV.TenNhanVien
                        FROM HANGNHAP HN
                        JOIN PHIEUNHAP PN ON HN.SoPhieuNhap = PN.SoPhieuNhap
                        JOIN HANGHOA HH ON HN.MaHang = HH.MaHang
                        JOIN NHANVIEN NV ON PN.MaNguoiThanhToan = NV.MaNhanVien
                        WHERE (@MaHang = '' OR HN.MaHang = @MaHang)
                          AND (@SoPhieuNhap = '' OR HN.SoPhieuNhap = @SoPhieuNhap)
                          AND (@NgayNhap IS NULL OR CAST(PN.NgayThanhToan AS DATE) = CAST(@NgayNhap AS DATE))";

                    using (Bodocghi = new SqlDataAdapter(sqlSelected, Ketnoi))
                    {
                        Bodocghi.SelectCommand.Parameters.AddWithValue("@MaHang", maHang);
                        Bodocghi.SelectCommand.Parameters.AddWithValue("@SoPhieuNhap", soPhieuNhap);
                        Bodocghi.SelectCommand.Parameters.AddWithValue("@NgayNhap", (object)ngayNhap ?? DBNull.Value);

                        Dulieu = new DataSet();
                        Bodocghi.Fill(Dulieu);

                        // Bind data to the appropriate DataGridView based on the search criterion
                        if (!string.IsNullOrEmpty(maHang))
                        {
                            dgvDanhsachmahang.DataSource = Dulieu.Tables[0];
                        }
                        else if (!string.IsNullOrEmpty(soPhieuNhap))
                        {
                            dgvDanhsachsophieu.DataSource = Dulieu.Tables[0];
                        }
                        else if (ngayNhap.HasValue)
                        {
                            dgvDanhsachngaynhap.DataSource = Dulieu.Tables[0];
                        }
                        else
                        {
                            // If no specific criterion, update all grids (e.g., on form load)
                            dgvDanhsachmahang.DataSource = Dulieu.Tables[0];
                            dgvDanhsachsophieu.DataSource = Dulieu.Tables[0];
                            dgvDanhsachngaynhap.DataSource = Dulieu.Tables[0];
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
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT MaHang, TenHang FROM HANGHOA";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            cbxMahang.DataSource = dt;
                            cbxMahang.DisplayMember = "TenHang"; // Hiển thị tên hàng
                            cbxMahang.ValueMember = "MaHang";    // Giá trị là mã hàng
                        }
                        else
                        {
                            MessageBox.Show("Không có dữ liệu hàng hóa để hiển thị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Timhangnhapkho_Load(object sender, EventArgs e)
        {
            string chuoiKN = "Data Source=MOILE;Initial Catalog=QuanLyKhoHang2402;Integrated Security=True;TrustServerCertificate=True";
            Ketnoi = new SqlConnection(chuoiKN);
            LoadComboBoxData();
            LoadData(); // Tải toàn bộ dữ liệu hàng nhập khi form khởi động
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            if (cbxMahang.SelectedIndex == -1 || string.IsNullOrEmpty(cbxMahang.SelectedValue?.ToString()))
            {
                MessageBox.Show("Vui lòng chọn mã hàng để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHang = cbxMahang.SelectedValue.ToString();
            LoadData(maHang: maHang);
        }

        private void btnTimkiemSophieunhap_Click(object sender, EventArgs e)
        {
            string soPhieuNhap = txtSophieunhap.Text.Trim(); // Corrected to txtSoPhieuNhap

            if (string.IsNullOrEmpty(soPhieuNhap))
            {
                MessageBox.Show("Vui lòng nhập số phiếu nhập để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(soPhieuNhap, out int soPhieu))
            {
                MessageBox.Show("Số phiếu nhập phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadData(soPhieuNhap: soPhieuNhap);
        }

        private void btnTimkiemngaynhap_Click(object sender, EventArgs e)
        {
            string ngayNhapStr = txtNgayNhap.Text.Trim();

            if (string.IsNullOrEmpty(ngayNhapStr))
            {
                MessageBox.Show("Vui lòng nhập ngày nhập để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DateTime.TryParse(ngayNhapStr, out DateTime ngayNhap))
            {
                MessageBox.Show("Định dạng ngày không hợp lệ! Vui lòng dùng định dạng dd/MM/yyyy.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadData(ngayNhap: ngayNhap);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close(); // Đóng form hiện tại
            }
        }
    }
}