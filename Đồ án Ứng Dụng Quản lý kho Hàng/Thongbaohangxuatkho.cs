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
    public partial class Thongbaohangxuatkho: Form
    {
        private SqlConnection Ketnoi;
        private SqlDataAdapter Bodocghi;
        private DataSet Dulieu;

        public Thongbaohangxuatkho()
        {
            InitializeComponent();
        }
        private void LoadData()
        {
            try
            {
                // Sử dụng INNER JOIN để liên kết PHIEUXUAT, CHITIETPHIEUXUAT và HANGHOA
                string sqlSelected = "SELECT PX.SoPhieuXuat, PX.NgayXuat, PX.MaHang, HH.TenHang, CTPX.SoLuongXuat " +
                                     "FROM PHIEUXUAT PX " +
                                     "INNER JOIN CHITIETPHIEUXUAT CTPX ON PX.SoPhieuXuat = CTPX.SoPhieuXuat " +
                                     "INNER JOIN HANGHOA HH ON PX.MaHang = HH.MaHang";

                using (Bodocghi = new SqlDataAdapter(sqlSelected, Ketnoi))
                {
                    Dulieu = new DataSet();
                    Bodocghi.Fill(Dulieu);
                    dgvBaoCaoXuat.DataSource = Dulieu.Tables[0];

                    // Đặt tiêu đề cột
                    dgvBaoCaoXuat.Columns["SoPhieuXuat"].HeaderText = "Số Phiếu Xuất";
                    dgvBaoCaoXuat.Columns["NgayXuat"].HeaderText = "Ngày Xuất";
                    dgvBaoCaoXuat.Columns["MaHang"].HeaderText = "Mã Hàng";
                    dgvBaoCaoXuat.Columns["TenHang"].HeaderText = "Tên Hàng";
                    dgvBaoCaoXuat.Columns["SoLuongXuat"].HeaderText = "Số Lượng Xuất";
                    dgvBaoCaoXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
                DateTime tuNgay = dtpTungay.Value;
                DateTime denNgay = dtpDenngay.Value;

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
                string sql = "SELECT PX.SoPhieuXuat, PX.NgayXuat, PX.MaHang, HH.TenHang, CTPX.SoLuongXuat " +
                             "FROM PHIEUXUAT PX " +
                             "INNER JOIN CHITIETPHIEUXUAT CTPX ON PX.SoPhieuXuat = CTPX.SoPhieuXuat " +
                             "INNER JOIN HANGHOA HH ON PX.MaHang = HH.MaHang " +
                             "WHERE PX.NgayXuat BETWEEN @TuNgay AND @DenNgay";

                using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                {
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvBaoCaoXuat.DataSource = dt;

                        // Đặt lại tiêu đề cột
                        dgvBaoCaoXuat.Columns["SoPhieuXuat"].HeaderText = "Số Phiếu Xuất";
                        dgvBaoCaoXuat.Columns["NgayXuat"].HeaderText = "Ngày Xuất";
                        dgvBaoCaoXuat.Columns["MaHang"].HeaderText = "Mã Hàng";
                        dgvBaoCaoXuat.Columns["TenHang"].HeaderText = "Tên Hàng";
                        dgvBaoCaoXuat.Columns["SoLuongXuat"].HeaderText = "Số Lượng Xuất";
                        dgvBaoCaoXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }

                MessageBox.Show($"Thống kê xuất hàng từ {tuNgay.ToShortDateString()} đến {denNgay.ToShortDateString()}",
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

        private void Thongbaohangxuatkho_Load(object sender, EventArgs e)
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
                MessageBox.Show("Lỗi khi khởi tạo form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Ketnoi.State == ConnectionState.Open)
                    Ketnoi.Close();
            }
        }
    }
}
