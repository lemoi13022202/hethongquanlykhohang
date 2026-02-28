using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class Capnhatkhohang : Form
    {
        // Hàm khởi tạo form Capnhatkhohang
        public Capnhatkhohang()
        {
            InitializeComponent(); // Khởi tạo các thành phần giao diện của form
        }

        // Cấu hình DataGridView để hiển thị dữ liệu
        private void ConfigureDataGridView()
        {
            // Xóa thiết lập cột thủ công vì chúng ta đang liên kết với một nguồn dữ liệu
            // Cho phép DataGridView tự động tạo cột dựa trên dữ liệu từ nguồn
            dgvDanhsachkhohang.AutoGenerateColumns = true;
        }

        // Tải dữ liệu từ bảng KHO và hiển thị lên DataGridView
        private void LoadData()
        {
            try
            {
                // Kết nối đến cơ sở dữ liệu SQL Server
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open(); // Mở kết nối đến cơ sở dữ liệu
                    // Truy vấn SQL để lấy dữ liệu từ bảng KHO và liên kết với bảng NHOMHANG
                    // Thêm cột TenHang vào truy vấn
                    string sqlSelected = "SELECT KHO.Makho, KHO.Tenkho, KHO.Diadiem, KHO.MaNhomHang, KHO.TenHang " +
                                        "FROM KHO " +
                                        "LEFT JOIN NHOMHANG ON KHO.MaNhomHang = NHOMHANG.MaNhomHang";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sqlSelected, Ketnoi))
                    {
                        DataSet Dulieu = new DataSet(); // Tạo DataSet để chứa dữ liệu
                        adapter.Fill(Dulieu); // Đổ dữ liệu từ truy vấn vào DataSet
                        // Kiểm tra xem có dữ liệu trong bảng KHO hay không
                        if (Dulieu.Tables.Count > 0 && Dulieu.Tables[0].Rows.Count > 0)
                        {
                            // Gán dữ liệu từ DataSet vào DataGridView để hiển thị
                            dgvDanhsachkhohang.DataSource = Dulieu.Tables[0];

                            // Tùy chỉnh tiêu đề cột của DataGridView để hiển thị tiếng Việt
                            dgvDanhsachkhohang.Columns["Makho"].HeaderText = "Mã kho hàng";
                            dgvDanhsachkhohang.Columns["Tenkho"].HeaderText = "Tên kho hàng";
                            dgvDanhsachkhohang.Columns["Diadiem"].HeaderText = "Địa điểm";
                            dgvDanhsachkhohang.Columns["MaNhomHang"].HeaderText = "Mã Nhóm Hàng";
                            // Thêm tiêu đề cho cột TenHang
                            dgvDanhsachkhohang.Columns["TenHang"].HeaderText = "Tên Hàng Hóa";
                        }
                        else
                        {
                            // Hiển thị thông báo nếu không có dữ liệu trong bảng KHO
                            MessageBox.Show("Không có dữ liệu trong bảng KHO!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Xóa dữ liệu trong DataGridView
                            dgvDanhsachkhohang.DataSource = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có vấn đề khi tải dữ liệu
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tải dữ liệu vào ComboBox để hiển thị danh sách nhóm hàng
        private void LoadComboBoxData()
        {
            try
            {
                // Kết nối đến cơ sở dữ liệu SQL Server
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open(); // Mở kết nối đến cơ sở dữ liệu
                    // Truy vấn SQL để lấy mã và tên nhóm hàng từ bảng NHOMHANG
                    string sqlManhom = "SELECT MaNhomHang, TenNhomHang FROM NHOMHANG";
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlManhom, Ketnoi))
                    {
                        DataTable dtManhom = new DataTable(); // Tạo DataTable để chứa dữ liệu nhóm hàng
                        da.Fill(dtManhom); // Đổ dữ liệu từ truy vấn vào DataTable
                        // Gán dữ liệu vào ComboBox
                        cbxMaNhomHang.DataSource = dtManhom; // Nguồn dữ liệu cho ComboBox
                        cbxMaNhomHang.DisplayMember = "TenNhomHang"; // Hiển thị tên nhóm hàng
                        cbxMaNhomHang.ValueMember = "MaNhomHang"; // Giá trị thực tế là mã nhóm hàng
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có vấn đề khi tải dữ liệu cho ComboBox
                MessageBox.Show("Lỗi khi tải dữ liệu cho ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện khi form được tải lên
        private void Capnhatkhohang_Load(object sender, EventArgs e)
        {
            // Kiểm tra nếu không phải đang ở chế độ thiết kế (DesignMode)
            if (!DesignMode)
            {
                LoadComboBoxData(); // Tải dữ liệu vào ComboBox
                LoadData(); // Tải dữ liệu vào DataGridView
            }
        }

        // Xử lý sự kiện khi nhấn nút "Nhập mới" để thêm kho mới
        private void btnNhapMoi_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem các trường nhập liệu có trống hay không
            if (string.IsNullOrWhiteSpace(txtMakho.Text) || string.IsNullOrWhiteSpace(txtTenkho.Text) ||
                string.IsNullOrWhiteSpace(txtDiadiem.Text) || string.IsNullOrWhiteSpace(txtTenHang.Text) || cbxMaNhomHang.SelectedIndex == -1)
            {
                // Hiển thị thông báo nếu thông tin chưa đầy đủ
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra xem mã kho có phải là số hay không
            if (!int.TryParse(txtMakho.Text, out int makho))
            {
                // Hiển thị thông báo lỗi nếu mã kho không phải là số
                MessageBox.Show("Mã kho phải là số!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Kết nối đến cơ sở dữ liệu SQL Server
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open(); // Mở kết nối đến cơ sở dữ liệu
                    // Truy vấn SQL để chèn một kho mới vào bảng KHO
                    string sqlInsert = "INSERT INTO KHO (Makho, Tenkho, Diadiem, MaNhomHang, TenHang) VALUES (@Makho, @Tenkho, @Diadiem, @MaNhomHang, @TenHang)";
                    using (SqlCommand cmd = new SqlCommand(sqlInsert, Ketnoi))
                    {
                        // Thêm các tham số vào truy vấn để tránh SQL Injection
                        cmd.Parameters.AddWithValue("@Makho", makho);
                        cmd.Parameters.AddWithValue("@Tenkho", txtTenkho.Text);
                        cmd.Parameters.AddWithValue("@Diadiem", txtDiadiem.Text);
                        cmd.Parameters.AddWithValue("@MaNhomHang", cbxMaNhomHang.SelectedValue);
                        cmd.Parameters.AddWithValue("@TenHang", txtTenHang.Text);
                        // Thực thi truy vấn và kiểm tra số dòng bị ảnh hưởng
                        int rowAffected = cmd.ExecuteNonQuery();
                        if (rowAffected > 0)
                        {
                            // Hiển thị thông báo thành công nếu thêm kho thành công
                            MessageBox.Show("Thêm kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Xóa các trường nhập liệu sau khi thêm thành công
                            txtMakho.Clear();
                            txtTenkho.Clear();
                            txtDiadiem.Clear();
                            cbxMaNhomHang.SelectedIndex = -1;
                            txtTenHang.Clear();
                            LoadData(); // Làm mới DataGridView để hiển thị dữ liệu mới
                        }
                        else
                        {
                            // Hiển thị thông báo lỗi nếu không thêm được kho
                            MessageBox.Show("Thêm không thành công.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có vấn đề khi thêm kho
                MessageBox.Show("Lỗi khi thêm kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện khi nhấn nút "Sửa" để cập nhật thông tin kho
        private void btnSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem mã kho có được nhập hay không
            if (string.IsNullOrWhiteSpace(txtMakho.Text))
            {
                // Hiển thị thông báo nếu mã kho chưa được nhập
                MessageBox.Show("Vui lòng chọn hoặc nhập mã kho cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra xem mã kho có phải là số hay không
            if (!int.TryParse(txtMakho.Text, out int makho))
            {
                // Hiển thị thông báo lỗi nếu mã kho không phải là số
                MessageBox.Show("Mã kho phải là số!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Kết nối đến cơ sở dữ liệu SQL Server
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open(); // Mở kết nối đến cơ sở dữ liệu
                    // Truy vấn SQL để cập nhật thông tin kho trong bảng KHO
                    string sqlUpdate = "UPDATE KHO SET Tenkho = @Tenkho, Diadiem = @Diadiem, MaNhomHang = @MaNhomHang, TenHang = @TenHang WHERE Makho = @Makho";
                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, Ketnoi))
                    {
                        // Thêm các tham số vào truy vấn để tránh SQL Injection
                        cmd.Parameters.AddWithValue("@Makho", makho);
                        cmd.Parameters.AddWithValue("@Tenkho", txtTenkho.Text);
                        cmd.Parameters.AddWithValue("@Diadiem", txtDiadiem.Text);
                        cmd.Parameters.AddWithValue("@MaNhomHang", cbxMaNhomHang.SelectedValue);
                        cmd.Parameters.AddWithValue("@TenHang", txtTenHang.Text);
                        // Thực thi truy vấn và kiểm tra số dòng bị ảnh hưởng
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            // Hiển thị thông báo thành công nếu cập nhật thành công
                            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData(); // Làm mới DataGridView để hiển thị dữ liệu đã cập nhật
                        }
                        else
                        {
                            // Hiển thị thông báo nếu không có dữ liệu nào được cập nhật
                            MessageBox.Show("Không có dữ liệu nào được cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có vấn đề khi cập nhật kho
                MessageBox.Show("Lỗi thao tác CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện khi nhấn nút "Xóa" để xóa một kho
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem mã kho có được nhập hay không
            if (string.IsNullOrWhiteSpace(txtMakho.Text))
            {
                // Hiển thị thông báo nếu mã kho chưa được nhập
                MessageBox.Show("Vui lòng chọn kho cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra xem mã kho có phải là số hay không
            if (!int.TryParse(txtMakho.Text, out int makho))
            {
                // Hiển thị thông báo lỗi nếu mã kho không phải là số
                MessageBox.Show("Mã kho phải là số!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Hiển thị hộp thoại xác nhận trước khi xóa
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa kho này không?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Kết nối đến cơ sở dữ liệu SQL Server
                    using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                    {
                        Ketnoi.Open(); // Mở kết nối đến cơ sở dữ liệu
                        // Truy vấn SQL để xóa kho khỏi bảng KHO
                        string sqlDelete = "DELETE FROM KHO WHERE Makho = @Makho";
                        using (SqlCommand cmd = new SqlCommand(sqlDelete, Ketnoi))
                        {
                            // Thêm tham số vào truy vấn để tránh SQL Injection
                            cmd.Parameters.AddWithValue("@Makho", makho);
                            // Thực thi truy vấn và kiểm tra số dòng bị ảnh hưởng
                            int rowAffected = cmd.ExecuteNonQuery();
                            if (rowAffected > 0)
                            {
                                // Hiển thị thông báo thành công nếu xóa thành công
                                MessageBox.Show("Xóa kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                // Xóa các trường nhập liệu sau khi xóa thành công
                                txtMakho.Clear();
                                txtTenkho.Clear();
                                txtDiadiem.Clear();
                                cbxMaNhomHang.SelectedIndex = -1;
                                txtTenHang.Clear();
                                LoadData(); // Làm mới DataGridView để hiển thị dữ liệu mới
                            }
                            else
                            {
                                // Hiển thị thông báo lỗi nếu không tìm thấy kho để xóa
                                MessageBox.Show("Không tìm thấy kho để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Hiển thị thông báo lỗi nếu có vấn đề khi xóa kho
                    MessageBox.Show("Lỗi thao tác CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Xử lý sự kiện khi nhấn nút "Thoát" để đóng form
        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại xác nhận trước khi thoát
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close(); // Đóng form
            }
        }

        // Xử lý sự kiện khi nhấn nút "Lưu kho" để thêm hoặc cập nhật kho
        private void btnLuukho_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem các trường nhập liệu có trống hay không
            if (string.IsNullOrWhiteSpace(txtMakho.Text) || string.IsNullOrWhiteSpace(txtTenkho.Text) ||
                string.IsNullOrWhiteSpace(txtDiadiem.Text) || string.IsNullOrWhiteSpace(txtTenHang.Text) || cbxMaNhomHang.SelectedIndex == -1)
            {
                // Hiển thị thông báo nếu thông tin chưa đầy đủ
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra xem mã kho có phải là số hay không
            if (!int.TryParse(txtMakho.Text, out int makho))
            {
                // Hiển thị thông báo lỗi nếu mã kho không phải là số
                MessageBox.Show("Mã kho phải là số!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Kết nối đến cơ sở dữ liệu SQL Server
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open(); // Mở kết nối đến cơ sở dữ liệu

                    // Kiểm tra xem Makho đã tồn tại chưa
                    string checkSql = "SELECT COUNT(*) FROM KHO WHERE Makho = @Makho";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, Ketnoi))
                    {
                        checkCmd.Parameters.AddWithValue("@Makho", makho);
                        int count = (int)checkCmd.ExecuteScalar(); // Đếm số lượng kho có mã tương ứng

                        if (count > 0)
                        {
                            // Cập nhật kho hiện có nếu mã kho đã tồn tại
                            string sqlUpdate = "UPDATE KHO SET Tenkho = @Tenkho, Diadiem = @Diadiem, MaNhomHang = @MaNhomHang, TenHang = @TenHang WHERE Makho = @Makho";
                            using (SqlCommand cmd = new SqlCommand(sqlUpdate, Ketnoi))
                            {
                                // Thêm các tham số vào truy vấn để tránh SQL Injection
                                cmd.Parameters.AddWithValue("@Makho", makho);
                                cmd.Parameters.AddWithValue("@Tenkho", txtTenkho.Text);
                                cmd.Parameters.AddWithValue("@Diadiem", txtDiadiem.Text);
                                cmd.Parameters.AddWithValue("@MaNhomHang", cbxMaNhomHang.SelectedValue);
                                cmd.Parameters.AddWithValue("@TenHang", txtTenHang.Text);
                                // Thực thi truy vấn và kiểm tra số dòng bị ảnh hưởng
                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    // Hiển thị thông báo thành công nếu cập nhật thành công
                                    MessageBox.Show("Cập nhật kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    // Hiển thị thông báo lỗi nếu không cập nhật được
                                    MessageBox.Show("Cập nhật không thành công.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        else
                        {
                            // Chèn kho mới nếu mã kho chưa tồn tại
                            string sqlInsert = "INSERT INTO KHO (Makho, Tenkho, Diadiem, MaNhomHang, TenHang) VALUES (@Makho, @Tenkho, @Diadiem, @MaNhomHang, @TenHang)";
                            using (SqlCommand cmd = new SqlCommand(sqlInsert, Ketnoi))
                            {
                                // Thêm các tham số vào truy vấn để tránh SQL Injection
                                cmd.Parameters.AddWithValue("@Makho", makho);
                                cmd.Parameters.AddWithValue("@Tenkho", txtTenkho.Text);
                                cmd.Parameters.AddWithValue("@Diadiem", txtDiadiem.Text);
                                cmd.Parameters.AddWithValue("@MaNhomHang", cbxMaNhomHang.SelectedValue);
                                cmd.Parameters.AddWithValue("@TenHang", txtTenHang.Text);
                                // Thực thi truy vấn và kiểm tra số dòng bị ảnh hưởng
                                int rowAffected = cmd.ExecuteNonQuery();
                                if (rowAffected > 0)
                                {
                                    // Hiển thị thông báo thành công nếu thêm thành công
                                    MessageBox.Show("Thêm kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    // Hiển thị thông báo lỗi nếu không thêm được
                                    MessageBox.Show("Thêm không thành công.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }

                    // Làm mới DataGridView để hiển thị dữ liệu mới
                    LoadData();

                    // Xóa các trường nhập liệu sau khi lưu thành công
                    txtMakho.Clear();
                    txtTenkho.Clear();
                    txtDiadiem.Clear();
                    cbxMaNhomHang.SelectedIndex = -1;
                    txtTenHang.Clear();
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có vấn đề khi lưu kho
                MessageBox.Show("Lỗi khi lưu kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện khi người dùng nhấp vào một ô trong DataGridView
        private void dgvDanhsachkhohang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem người dùng có nhấp vào một hàng hợp lệ hay không
            if (e.RowIndex >= 0 && e.RowIndex < dgvDanhsachkhohang.Rows.Count)
            {
                // Lấy hàng được chọn trong DataGridView
                DataGridViewRow selectedRow = dgvDanhsachkhohang.Rows[e.RowIndex];
                // Hiển thị dữ liệu của hàng được chọn lên các trường nhập liệu
                txtMakho.Text = selectedRow.Cells["Makho"].Value?.ToString() ?? "";
                txtTenkho.Text = selectedRow.Cells["Tenkho"].Value?.ToString() ?? "";
                txtDiadiem.Text = selectedRow.Cells["Diadiem"].Value?.ToString() ?? "";
                cbxMaNhomHang.SelectedValue = selectedRow.Cells["MaNhomHang"].Value?.ToString() ?? "";
                txtTenHang.Text = selectedRow.Cells["TenHang"].Value?.ToString() ?? ""; // Sửa để lấy giá trị từ cột TenHang
            }
        }
    }
}