using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class QuanLyKhachHang : Form
    {
        private SqlConnection Ketnoi;
        private SqlDataAdapter Bodocghi;
        private DataSet Dulieu;

        public QuanLyKhachHang()
        {
            InitializeComponent();
        }

        private void QuanLyKhachHang_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                LoadComboBoxData();
                LoadCustomerData();
            }
        }

        private void LoadComboBoxData()
        {
            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "SELECT MaKhachHang, TenKhachHang FROM KHACHHANG";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, Ketnoi))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cbxNhapThongTinKhachHang.DataSource = dt;
                        cbxNhapThongTinKhachHang.DisplayMember = "TenKhachHang";
                        cbxNhapThongTinKhachHang.ValueMember = "MaKhachHang";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomerData()
        {
            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "SELECT MaKhachHang, TenKhachHang, DiaChi, SoDienThoai, LuotMua, TongChiTieu, LaKhachQuen FROM KHACHHANG";
                    Bodocghi = new SqlDataAdapter(sql, Ketnoi);
                    Dulieu = new DataSet();
                    Bodocghi.Fill(Dulieu, "KHACHHANG");
                    if (Dulieu.Tables["KHACHHANG"].Rows.Count > 0)
                    {
                        dgvDanhSachKhachHang.DataSource = Dulieu.Tables["KHACHHANG"];
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu trong bảng KHACHHANG!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvDanhSachKhachHang.DataSource = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPurchaseHistory(string maKhachHang)
        {
            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "SELECT * FROM LICHSUMUAHANG WHERE MaKhachHang = @MaKhachHang";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, Ketnoi))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@MaKhachHang", maKhachHang);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            dgvBangLichSuMuaHang.DataSource = dt;
                        }
                        else
                        {
                            MessageBox.Show("Khách hàng này chưa có lịch sử mua hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgvBangLichSuMuaHang.DataSource = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch sử mua hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            using (var form = new FormThemKhachHang())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadComboBoxData();
                    LoadCustomerData();
                }
            }
        }

        private void btnUuTien_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Lưu Tiền chưa được triển khai!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // TODO: Implement saving money/credits for the customer
        }

        private void btnGuiThongBao_Click_1(object sender, EventArgs e)
        {
            if (cbxNhapThongTinKhachHang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để gửi thông báo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Đã gửi thông báo đến khách hàng {cbxNhapThongTinKhachHang.Text}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // TODO: Implement actual notification sending logic (e.g., SMS, email)
        }

        private void btnCapNhatKhachHangSauMuaHang_Click(object sender, EventArgs e)
        {
            if (cbxNhapThongTinKhachHang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "UPDATE KHACHHANG SET SoDienThoai = @SoDienThoai, Khach = @Khach WHERE MaKhachHang = @MaKhachHang";
                    using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                    {
                        cmd.Parameters.Add(new SqlParameter("@MaKhachHang", SqlDbType.NVarChar, 10) { Value = cbxNhapThongTinKhachHang.SelectedValue });
                        cmd.Parameters.Add(new SqlParameter("@SoDienThoai", SqlDbType.NVarChar, 15) { Value = txtSoDienThoai.Text });
                        cmd.Parameters.Add(new SqlParameter("@Khach", SqlDbType.Bit) { Value = chbxGiamGiaTangQua.Checked });

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật thông tin khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadCustomerData();
                        }
                        else
                        {
                            MessageBox.Show("Không có dữ liệu nào được cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChinhSua_Click_1(object sender, EventArgs e)
        {
            if (dgvDanhSachKhachHang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKhachHang = dgvDanhSachKhachHang.SelectedRows[0].Cells["MaKhachHang"].Value.ToString();
            using (var form = new FormChinhSuaKhachHang(maKhachHang))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadComboBoxData();
                    LoadCustomerData();
                }
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (dgvDanhSachKhachHang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                    {
                        Ketnoi.Open();
                        string sql = "DELETE FROM KHACHHANG WHERE MaKhachHang = @MaKhachHang";
                        using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                        {
                            cmd.Parameters.AddWithValue("@MaKhachHang", dgvDanhSachKhachHang.SelectedRows[0].Cells["MaKhachHang"].Value);
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadComboBoxData();
                                LoadCustomerData();
                                dgvBangLichSuMuaHang.DataSource = null; // Clear purchase history
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy khách hàng để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXemLichSu_Click_1(object sender, EventArgs e)
        {
            if (dgvDanhSachKhachHang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xem lịch sử!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKhachHang = dgvDanhSachKhachHang.SelectedRows[0].Cells["MaKhachHang"].Value.ToString();
            LoadPurchaseHistory(maKhachHang);
        }

        private void btnTaoUuDai_Click_1(object sender, EventArgs e)
        {
            if (dgvDanhSachKhachHang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để tạo ưu đãi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKhachHang = dgvDanhSachKhachHang.SelectedRows[0].Cells["MaKhachHang"].Value.ToString();
            MessageBox.Show($"Tạo ưu đãi cho khách hàng {maKhachHang}. Chức năng chưa được triển khai!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // TODO: Implement creating discounts/offers for the customer
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void dgvDanhSachKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDanhSachKhachHang.Rows.Count)
            {
                DataGridViewRow selectedRow = dgvDanhSachKhachHang.Rows[e.RowIndex];
                string maKhachHang = selectedRow.Cells["MaKhachHang"].Value?.ToString();
                if (!string.IsNullOrEmpty(maKhachHang))
                {
                    cbxNhapThongTinKhachHang.SelectedValue = maKhachHang;
                    txtSoDienThoai.Text = selectedRow.Cells["SoDienThoai"].Value?.ToString();
                    chbxGiamGiaTangQua.Checked = Convert.ToBoolean(selectedRow.Cells["Khach"].Value);
                }
            }
        }

        private void dgvBangLichSuMuaHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // No action needed for now, as this DataGridView is for display only
        }
    }

    // Form to add a new customer
    public class FormThemKhachHang : Form
    {
        private TextBox txtMaKhachHang = new TextBox();
        private TextBox txtTenKhachHang = new TextBox();
        private TextBox txtDiaChi = new TextBox();
        private TextBox txtSoDienThoai = new TextBox();
        private Button btnLuu = new Button();
        private Button btnHuy = new Button();

        public FormThemKhachHang()
        {
            this.Text = "Thêm Khách Hàng";
            this.Size = new System.Drawing.Size(300, 250);

            Label lblMaKhachHang = new Label { Text = "Mã Khách Hàng:", Location = new System.Drawing.Point(10, 10) };
            txtMaKhachHang.Location = new System.Drawing.Point(120, 10);
            Label lblTenKhachHang = new Label { Text = "Tên Khách Hàng:", Location = new System.Drawing.Point(10, 40) };
            txtTenKhachHang.Location = new System.Drawing.Point(120, 40);
            Label lblDiaChi = new Label { Text = "Địa Chỉ:", Location = new System.Drawing.Point(10, 70) };
            txtDiaChi.Location = new System.Drawing.Point(120, 70);
            Label lblSoDienThoai = new Label { Text = "Số Điện Thoại:", Location = new System.Drawing.Point(10, 100) };
            txtSoDienThoai.Location = new System.Drawing.Point(120, 100);

            btnLuu.Text = "Lưu";
            btnLuu.Location = new System.Drawing.Point(50, 150);
            btnLuu.Click += BtnLuu_Click;
            btnHuy.Text = "Hủy";
            btnHuy.Location = new System.Drawing.Point(150, 150);
            btnHuy.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblMaKhachHang, txtMaKhachHang, lblTenKhachHang, txtTenKhachHang, lblDiaChi, txtDiaChi, lblSoDienThoai, txtSoDienThoai, btnLuu, btnHuy });
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKhachHang.Text) || string.IsNullOrWhiteSpace(txtTenKhachHang.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) || string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "INSERT INTO KHACHHANG (MaKhachHang, TenKhachHang, DiaChi, SoDienThoai, LuotMua, TongChiTieu, LaKhachQuen) " +
                                 "VALUES (@MaKhachHang, @TenKhachHang, @DiaChi, @SoDienThoai, 0, 0, 0)";
                    using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaKhachHang", txtMaKhachHang.Text);
                        cmd.Parameters.AddWithValue("@TenKhachHang", txtTenKhachHang.Text);
                        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                        cmd.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoai.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                        else
                        {
                            MessageBox.Show("Thêm không thành công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Form to edit an existing customer
    public class FormChinhSuaKhachHang : Form
    {
        private TextBox txtMaKhachHang = new TextBox();
        private TextBox txtTenKhachHang = new TextBox();
        private TextBox txtDiaChi = new TextBox();
        private TextBox txtSoDienThoai = new TextBox();
        private Button btnLuu = new Button();
        private Button btnHuy = new Button();

        public FormChinhSuaKhachHang(string maKhachHang)
        {
            this.Text = "Chỉnh Sửa Khách Hàng";
            this.Size = new System.Drawing.Size(300, 250);

            Label lblMaKhachHang = new Label { Text = "Mã Khách Hàng:", Location = new System.Drawing.Point(10, 10) };
            txtMaKhachHang.Location = new System.Drawing.Point(120, 10);
            txtMaKhachHang.ReadOnly = true;
            Label lblTenKhachHang = new Label { Text = "Tên Khách Hàng:", Location = new System.Drawing.Point(10, 40) };
            txtTenKhachHang.Location = new System.Drawing.Point(120, 40);
            Label lblDiaChi = new Label { Text = "Địa Chỉ:", Location = new System.Drawing.Point(10, 70) };
            txtDiaChi.Location = new System.Drawing.Point(120, 70);
            Label lblSoDienThoai = new Label { Text = "Số Điện Thoại:", Location = new System.Drawing.Point(10, 100) };
            txtSoDienThoai.Location = new System.Drawing.Point(120, 100);

            btnLuu.Text = "Lưu";
            btnLuu.Location = new System.Drawing.Point(50, 150);
            btnLuu.Click += BtnLuu_Click;
            btnHuy.Text = "Hủy";
            btnHuy.Location = new System.Drawing.Point(150, 150);
            btnHuy.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblMaKhachHang, txtMaKhachHang, lblTenKhachHang, txtTenKhachHang, lblDiaChi, txtDiaChi, lblSoDienThoai, txtSoDienThoai, btnLuu, btnHuy });

            LoadCustomerData(maKhachHang);
        }

        private void LoadCustomerData(string maKhachHang)
        {
            try
            {
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "SELECT * FROM KHACHHANG WHERE MaKhachHang = @MaKhachHang";
                    using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaKhachHang", maKhachHang);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtMaKhachHang.Text = reader["MaKhachHang"].ToString();
                                txtTenKhachHang.Text = reader["TenKhachHang"].ToString();
                                txtDiaChi.Text = reader["DiaChi"].ToString();
                                txtSoDienThoai.Text = reader["SoDienThoai"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhachHang.Text) || string.IsNullOrWhiteSpace(txtDiaChi.Text) || string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "UPDATE KHACHHANG SET TenKhachHang = @TenKhachHang, DiaChi = @DiaChi, SoDienThoai = @SoDienThoai WHERE MaKhachHang = @MaKhachHang";
                    using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaKhachHang", txtMaKhachHang.Text);
                        cmd.Parameters.AddWithValue("@TenKhachHang", txtTenKhachHang.Text);
                        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                        cmd.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoai.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                        else
                        {
                            MessageBox.Show("Cập nhật không thành công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}