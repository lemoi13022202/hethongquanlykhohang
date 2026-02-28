using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class Thongbaohangnhapkho : Form
    {
        private SqlConnection Ketnoi;
        private SqlDataAdapter Bodocghi;
        private DataSet Dulieu;

        public Thongbaohangnhapkho()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                // Sử dụng INNER JOIN để liên kết PHIEUNHAP và HANGHOA
                string sqlSelected = "SELECT PN.SoPhieuNhap, PN.NgayThanhToan, PN.MaHang, HH.TenHang, PN.SoLuongNhap " +
                                     "FROM PHIEUNHAP PN INNER JOIN HANGHOA HH ON PN.MaHang = HH.MaHang";

                using (Bodocghi = new SqlDataAdapter(sqlSelected, Ketnoi))
                {
                    Dulieu = new DataSet();
                    Bodocghi.Fill(Dulieu);
                    dgvBaoCao.DataSource = Dulieu.Tables[0];

                    // Đặt tiêu đề cột
                    dgvBaoCao.Columns["SoPhieuNhap"].HeaderText = "Số Phiếu Nhập";
                    dgvBaoCao.Columns["NgayThanhToan"].HeaderText = "Ngày Thanh Toán";
                    dgvBaoCao.Columns["MaHang"].HeaderText = "Mã Hàng";
                    dgvBaoCao.Columns["TenHang"].HeaderText = "Tên Hàng";
                    dgvBaoCao.Columns["SoLuongNhap"].HeaderText = "Số Lượng Nhập";
                    dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBaocao_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime tuNgay = dateTimePicker1.Value;
                DateTime denNgay = dateTimePicker2.Value;

                // Kiểm tra ngày hợp lệ
                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Mở kết nối nếu chưa mở
                if (Ketnoi.State != ConnectionState.Open)
                    Ketnoi.Open();

                // Truy vấn dữ liệu theo khoảng thời gian
                string sql = "SELECT PN.SoPhieuNhap, PN.NgayThanhToan, PN.MaHang, HH.TenHang, PN.SoLuongNhap " +
                             "FROM PHIEUNHAP PN INNER JOIN HANGHOA HH ON PN.MaHang = HH.MaHang " +
                             "WHERE PN.NgayThanhToan BETWEEN @TuNgay AND @DenNgay";

                using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvBaoCao.DataSource = dt;

                        // Đặt lại tiêu đề cột
                        dgvBaoCao.Columns["SoPhieuNhap"].HeaderText = "Số Phiếu Nhập";
                        dgvBaoCao.Columns["NgayThanhToan"].HeaderText = "Ngày Thanh Toán";
                        dgvBaoCao.Columns["MaHang"].HeaderText = "Mã Hàng";
                        dgvBaoCao.Columns["TenHang"].HeaderText = "Tên Hàng";
                        dgvBaoCao.Columns["SoLuongNhap"].HeaderText = "Số Lượng Nhập";
                        dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }

                MessageBox.Show($"Thống kê nhập hàng từ {tuNgay.ToShortDateString()} đến {denNgay.ToShortDateString()}",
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
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void Thongbaohangnhapkho_Load(object sender, EventArgs e)
        {
            string chuoiKN = "Data Source=MOILE;Initial Catalog=QuanLyKhoHang2402;Integrated Security=True;TrustServerCertificate=True";
            Ketnoi = new SqlConnection(chuoiKN);
            try
            {
                Ketnoi.Open();
                LoadData();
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
    }
}