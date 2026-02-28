using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    public partial class QuanLyNgayHoatDong : Form
    {
        private SqlConnection Ketnoi;
        private SqlDataAdapter Bodocghi;
        private DataSet Dulieu;

        public QuanLyNgayHoatDong()
        {
            InitializeComponent();
        }

        private void QuanLyNgayHoatDong_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                LoadComboBoxData();
                LoadActivityData();
                dtpNgayHoatDong.Value = DateTime.Now; // Set default date to today
            }
        }

        private void LoadComboBoxData()
        {
            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();

                    // Load MaHoatDong ComboBox
                    string sqlHoatDong = "SELECT MaHoatDong FROM HOATDONG";
                    using (SqlDataAdapter daHoatDong = new SqlDataAdapter(sqlHoatDong, Ketnoi))
                    {
                        DataTable dtHoatDong = new DataTable();
                        daHoatDong.Fill(dtHoatDong);
                        cbxMaHoatDong.DataSource = dtHoatDong;
                        cbxMaHoatDong.DisplayMember = "MaHoatDong";
                        cbxMaHoatDong.ValueMember = "MaHoatDong";
                    }

                    // Load MaNhanVien ComboBox
                    string sqlNhanVien = "SELECT MaNhanVien, TenNhanVien FROM NHANVIEN";
                    using (SqlDataAdapter daNhanVien = new SqlDataAdapter(sqlNhanVien, Ketnoi))
                    {
                        DataTable dtNhanVien = new DataTable();
                        daNhanVien.Fill(dtNhanVien);
                        cbxMaNhanVien.DataSource = dtNhanVien;
                        cbxMaNhanVien.DisplayMember = "TenNhanVien";
                        cbxMaNhanVien.ValueMember = "MaNhanVien";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadActivityData()
        {
            try
            {
                using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "SELECT MaHoatDong, NgayHoatDong, MaNhanVien, MoTa FROM HOATDONG";
                    Bodocghi = new SqlDataAdapter(sql, Ketnoi);
                    Dulieu = new DataSet();
                    Bodocghi.Fill(Dulieu, "HOATDONG");
                    if (Dulieu.Tables["HOATDONG"].Rows.Count > 0)
                    {
                        dgvLichSuHoatDong.DataSource = Dulieu.Tables["HOATDONG"];
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu trong bảng HOATDONG!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvLichSuHoatDong.DataSource = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu hoạt động: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (var form = new FormThemHoatDong())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadComboBoxData();
                    LoadActivityData();
                }
            }
        }

        private void btnChinhSua_Click(object sender, EventArgs e)
        {
            if (dgvLichSuHoatDong.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hoạt động để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHoatDong = dgvLichSuHoatDong.SelectedRows[0].Cells["MaHoatDong"].Value.ToString();
            using (var form = new FormChinhSuaHoatDong(maHoatDong))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadComboBoxData();
                    LoadActivityData();
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvLichSuHoatDong.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hoạt động để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa hoạt động này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                    {
                        Ketnoi.Open();
                        string sql = "DELETE FROM HOATDONG WHERE MaHoatDong = @MaHoatDong";
                        using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                        {
                            cmd.Parameters.AddWithValue("@MaHoatDong", dgvLichSuHoatDong.SelectedRows[0].Cells["MaHoatDong"].Value);
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Xóa hoạt động thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadComboBoxData();
                                LoadActivityData();
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy hoạt động để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void dgvLichSuHoatDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvLichSuHoatDong.Rows.Count)
            {
                DataGridViewRow selectedRow = dgvLichSuHoatDong.Rows[e.RowIndex];
                string maHoatDong = selectedRow.Cells["MaHoatDong"].Value?.ToString();
                if (!string.IsNullOrEmpty(maHoatDong))
                {
                    cbxMaHoatDong.SelectedValue = maHoatDong;
                    dtpNgayHoatDong.Value = Convert.ToDateTime(selectedRow.Cells["NgayHoatDong"].Value);
                    cbxMaNhanVien.SelectedValue = selectedRow.Cells["MaNhanVien"].Value?.ToString();
                    txtMoTa.Text = selectedRow.Cells["MoTa"].Value?.ToString();
                }
            }
        }
    }

    // Form to add a new activity
    public class FormThemHoatDong : Form
    {
        private TextBox txtMaHoatDong = new TextBox();
        private DateTimePicker dtpNgayHoatDong = new DateTimePicker();
        private ComboBox cbxMaNhanVien = new ComboBox();
        private TextBox txtMoTa = new TextBox();
        private Button btnLuu = new Button();
        private Button btnHuy = new Button();

        public FormThemHoatDong()
        {
            this.Text = "Thêm Hoạt Động";
            this.Size = new System.Drawing.Size(300, 250);

            Label lblMaHoatDong = new Label { Text = "Mã Hoạt Động:", Location = new System.Drawing.Point(10, 10) };
            txtMaHoatDong.Location = new System.Drawing.Point(120, 10);
            Label lblNgayHoatDong = new Label { Text = "Ngày Hoạt Động:", Location = new System.Drawing.Point(10, 40) };
            dtpNgayHoatDong.Location = new System.Drawing.Point(120, 40);
            Label lblMaNhanVien = new Label { Text = "Mã Nhân Viên:", Location = new System.Drawing.Point(10, 70) };
            cbxMaNhanVien.Location = new System.Drawing.Point(120, 70);
            cbxMaNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            Label lblMoTa = new Label { Text = "Mô Tả:", Location = new System.Drawing.Point(10, 100) };
            txtMoTa.Location = new System.Drawing.Point(120, 100);

            btnLuu.Text = "Lưu";
            btnLuu.Location = new System.Drawing.Point(50, 150);
            btnLuu.Click += BtnLuu_Click;
            btnHuy.Text = "Hủy";
            btnHuy.Location = new System.Drawing.Point(150, 150);
            btnHuy.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblMaHoatDong, txtMaHoatDong, lblNgayHoatDong, dtpNgayHoatDong, lblMaNhanVien, cbxMaNhanVien, lblMoTa, txtMoTa, btnLuu, btnHuy });

            LoadComboBoxData();
        }

        private void LoadComboBoxData()
        {
            try
            {
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "SELECT MaNhanVien, TenNhanVien FROM NHANVIEN";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, Ketnoi))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cbxMaNhanVien.DataSource = dt;
                        cbxMaNhanVien.DisplayMember = "TenNhanVien";
                        cbxMaNhanVien.ValueMember = "MaNhanVien";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHoatDong.Text) || cbxMaNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "INSERT INTO HOATDONG (MaHoatDong, NgayHoatDong, MaNhanVien, MoTa) " +
                                 "VALUES (@MaHoatDong, @NgayHoatDong, @MaNhanVien, @MoTa)";
                    using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaHoatDong", txtMaHoatDong.Text);
                        cmd.Parameters.AddWithValue("@NgayHoatDong", dtpNgayHoatDong.Value);
                        cmd.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue);
                        cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Thêm hoạt động thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    // Form to edit an existing activity
    public class FormChinhSuaHoatDong : Form
    {
        private TextBox txtMaHoatDong = new TextBox();
        private DateTimePicker dtpNgayHoatDong = new DateTimePicker();
        private ComboBox cbxMaNhanVien = new ComboBox();
        private TextBox txtMoTa = new TextBox();
        private Button btnLuu = new Button();
        private Button btnHuy = new Button();

        public FormChinhSuaHoatDong(string maHoatDong)
        {
            this.Text = "Chỉnh Sửa Hoạt Động";
            this.Size = new System.Drawing.Size(300, 250);

            Label lblMaHoatDong = new Label { Text = "Mã Hoạt Động:", Location = new System.Drawing.Point(10, 10) };
            txtMaHoatDong.Location = new System.Drawing.Point(120, 10);
            txtMaHoatDong.ReadOnly = true;
            Label lblNgayHoatDong = new Label { Text = "Ngày Hoạt Động:", Location = new System.Drawing.Point(10, 40) };
            dtpNgayHoatDong.Location = new System.Drawing.Point(120, 40);
            Label lblMaNhanVien = new Label { Text = "Mã Nhân Viên:", Location = new System.Drawing.Point(10, 70) };
            cbxMaNhanVien.Location = new System.Drawing.Point(120, 70);
            cbxMaNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            Label lblMoTa = new Label { Text = "Mô Tả:", Location = new System.Drawing.Point(10, 100) };
            txtMoTa.Location = new System.Drawing.Point(120, 100);

            btnLuu.Text = "Lưu";
            btnLuu.Location = new System.Drawing.Point(50, 150);
            btnLuu.Click += BtnLuu_Click;
            btnHuy.Text = "Hủy";
            btnHuy.Location = new System.Drawing.Point(150, 150);
            btnHuy.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblMaHoatDong, txtMaHoatDong, lblNgayHoatDong, dtpNgayHoatDong, lblMaNhanVien, cbxMaNhanVien, lblMoTa, txtMoTa, btnLuu, btnHuy });

            LoadComboBoxData();
            LoadActivityData(maHoatDong);
        }

        private void LoadComboBoxData()
        {
            try
            {
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "SELECT MaNhanVien, TenNhanVien FROM NHANVIEN";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, Ketnoi))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cbxMaNhanVien.DataSource = dt;
                        cbxMaNhanVien.DisplayMember = "TenNhanVien";
                        cbxMaNhanVien.ValueMember = "MaNhanVien";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadActivityData(string maHoatDong)
        {
            try
            {
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "SELECT * FROM HOATDONG WHERE MaHoatDong = @MaHoatDong";
                    using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaHoatDong", maHoatDong);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtMaHoatDong.Text = reader["MaHoatDong"].ToString();
                                dtpNgayHoatDong.Value = Convert.ToDateTime(reader["NgayHoatDong"]);
                                cbxMaNhanVien.SelectedValue = reader["MaNhanVien"].ToString();
                                txtMoTa.Text = reader["MoTa"].ToString();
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
            if (cbxMaNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection Ketnoi = new SqlConnection("Data Source=MOILE;Initial Catalog=Quanlykhohang2402;Integrated Security=True;TrustServerCertificate=True"))
                {
                    Ketnoi.Open();
                    string sql = "UPDATE HOATDONG SET NgayHoatDong = @NgayHoatDong, MaNhanVien = @MaNhanVien, MoTa = @MoTa WHERE MaHoatDong = @MaHoatDong";
                    using (SqlCommand cmd = new SqlCommand(sql, Ketnoi))
                    {
                        cmd.Parameters.AddWithValue("@MaHoatDong", txtMaHoatDong.Text);
                        cmd.Parameters.AddWithValue("@NgayHoatDong", dtpNgayHoatDong.Value);
                        cmd.Parameters.AddWithValue("@MaNhanVien", cbxMaNhanVien.SelectedValue);
                        cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật hoạt động thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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