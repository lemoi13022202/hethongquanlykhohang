using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class Hangtonkho : Form
    {
        private SqlConnection Ketnoi;
        private SqlDataAdapter Bodocghi;
        private DataSet Dulieu;

        public Hangtonkho()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                if (Ketnoi.State != ConnectionState.Open)
                    Ketnoi.Open();

                // Truy vấn tính tồn kho
                string sqlSelected = @"
                    SELECT 
                        HH.MaHang, 
                        HH.TenHang,
                        ISNULL(SUM(CTPN.SoLuongNhap), 0) AS SoLuongNhap,
                        ISNULL(SUM(CTPX.SoLuongXuat), 0) AS SoLuongXuat,
                        (ISNULL(SUM(CTPN.SoLuongNhap), 0) - ISNULL(SUM(CTPX.SoLuongXuat), 0)) AS TonKho
                    FROM HANGHOA HH
                    LEFT JOIN (
                        SELECT CTPN.MaHang, SUM(CTPN.SoLuongNhap) AS SoLuongNhap
                        FROM CHITIETPHIEUNHAP CTPN
                        INNER JOIN PHIEUNHAP PN ON CTPN.SoPhieuNhap = PN.SoPhieuNhap
                        GROUP BY CTPN.MaHang
                    ) CTPN ON HH.MaHang = CTPN.MaHang
                    LEFT JOIN (
                        SELECT CTPX.MaHang, SUM(CTPX.SoLuongXuat) AS SoLuongXuat
                        FROM CHITIETPHIEUXUAT CTPX
                        INNER JOIN PHIEUXUAT PX ON CTPX.SoPhieuXuat = PX.SoPhieuXuat
                        GROUP BY CTPX.MaHang
                    ) CTPX ON HH.MaHang = CTPX.MaHang
                    GROUP BY HH.MaHang, HH.TenHang";

                using (Bodocghi = new SqlDataAdapter(sqlSelected, Ketnoi))
                {
                    Dulieu = new DataSet();
                    Bodocghi.Fill(Dulieu);
                    dgvHangton.DataSource = Dulieu.Tables[0];

                    // Đặt tiêu đề cột
                    dgvHangton.Columns["MaHang"].HeaderText = "Mã Hàng";
                    dgvHangton.Columns["TenHang"].HeaderText = "Tên Hàng";
                    dgvHangton.Columns["SoLuongNhap"].HeaderText = "Số Lượng Nhập";
                    dgvHangton.Columns["SoLuongXuat"].HeaderText = "Số Lượng Xuất";
                    dgvHangton.Columns["TonKho"].HeaderText = "Tồn Kho";
                    dgvHangton.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Ketnoi.State == ConnectionState.Open)
                    Ketnoi.Close();
            }
        }

        private void btnBaocao_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime tuNgay = dtpTungay.Value;
                DateTime denNgay = dtpDenngay.Value;

                // Kiểm tra ngày hợp lệ
                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (Ketnoi.State != ConnectionState.Open)
                    Ketnoi.Open();

                // Truy vấn tính tồn kho theo khoảng thời gian
                string sql = @"
                    SELECT 
                        HH.MaHang, 
                        HH.TenHang,
                        ISNULL(SUM(CTPN.SoLuongNhap), 0) AS SoLuongNhap,
                        ISNULL(SUM(CTPX.SoLuongXuat), 0) AS SoLuongXuat,
                        (ISNULL(SUM(CTPN.SoLuongNhap), 0) - ISNULL(SUM(CTPX.SoLuongXuat), 0)) AS TonKho
                    FROM HANGHOA HH
                    LEFT JOIN (
                        SELECT CTPN.MaHang, SUM(CTPN.SoLuongNhap) AS SoLuongNhap
                        FROM CHITIETPHIEUNHAP CTPN
                        INNER JOIN PHIEUNHAP PN ON CTPN.SoPhieuNhap = PN.SoPhieuNhap
                        WHERE PN.NgayNhap BETWEEN @TuNgay AND @DenNgay
                        GROUP BY CTPN.MaHang
                    ) CTPN ON HH.MaHang = CTPN.MaHang
                    LEFT JOIN (
                        SELECT CTPX.MaHang, SUM(CTPX.SoLuongXuat) AS SoLuongXuat
                        FROM CHITIETPHIEUXUAT CTPX
                        INNER JOIN PHIEUXUAT PX ON CTPX.SoPhieuXuat = PX.SoPhieuXuat
                        WHERE PX.NgayXuat BETWEEN @TuNgay AND @DenNgay
                        GROUP BY CTPX.MaHang
                    ) CTPX ON HH.MaHang = CTPX.MaHang
                    GROUP BY HH.MaHang, HH.TenHang";

                using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvHangton.DataSource = dt;

                        // Đặt tiêu đề cột
                        dgvHangton.Columns["MaHang"].HeaderText = "Mã Hàng";
                        dgvHangton.Columns["TenHang"].HeaderText = "Tên Hàng";
                        dgvHangton.Columns["SoLuongNhap"].HeaderText = "Số Lượng Nhập";
                        dgvHangton.Columns["SoLuongXuat"].HeaderText = "Số Lượng Xuất";
                        dgvHangton.Columns["TonKho"].HeaderText = "Tồn Kho";
                        dgvHangton.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }

                MessageBox.Show($"Báo cáo tồn kho từ {tuNgay.ToShortDateString()} đến {denNgay.ToShortDateString()}",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Ketnoi.State == ConnectionState.Open)
                    Ketnoi.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Hangtonkho_Load(object sender, EventArgs e)
        {
            string chuoiKN = "Data Source=MOILE;Initial Catalog=QuanLyKhoHang2402;Integrated Security=True;TrustServerCertificate=True";
            Ketnoi = new SqlConnection(chuoiKN);
            try
            {
                // Load initial data when the form loads
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi tạo form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}