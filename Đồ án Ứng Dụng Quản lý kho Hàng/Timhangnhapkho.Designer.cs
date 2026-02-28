namespace Đồ_án_Ứng_Dụng_Quản_lý_kho_Hàng
{
    partial class Timhangnhapkho
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.tpTimtheongaynhap = new System.Windows.Forms.TabPage();
            this.txtNgayNhap = new System.Windows.Forms.TextBox();
            this.btnThoatngay = new System.Windows.Forms.Button();
            this.btnTimkiemngaynhap = new System.Windows.Forms.Button();
            this.dgvDanhsachngaynhap = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.tpTimtheosophieu = new System.Windows.Forms.TabPage();
            this.txtSophieunhap = new System.Windows.Forms.TextBox();
            this.dgvDanhsachsophieu = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.btnTimkiemSophieunhap = new System.Windows.Forms.Button();
            this.btnthoat1 = new System.Windows.Forms.Button();
            this.tpTimtheomahang = new System.Windows.Forms.TabPage();
            this.cbxMahang = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnTimkiem = new System.Windows.Forms.Button();
            this.dgvDanhsachmahang = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpTimtheongaynhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhsachngaynhap)).BeginInit();
            this.tpTimtheosophieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhsachsophieu)).BeginInit();
            this.tpTimtheomahang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhsachmahang)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(353, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 33);
            this.label1.TabIndex = 1;
            this.label1.Text = "TÌM HÀNG NHẬP";
            // 
            // tpTimtheongaynhap
            // 
            this.tpTimtheongaynhap.BackColor = System.Drawing.Color.Gainsboro;
            this.tpTimtheongaynhap.Controls.Add(this.txtNgayNhap);
            this.tpTimtheongaynhap.Controls.Add(this.btnThoatngay);
            this.tpTimtheongaynhap.Controls.Add(this.btnTimkiemngaynhap);
            this.tpTimtheongaynhap.Controls.Add(this.dgvDanhsachngaynhap);
            this.tpTimtheongaynhap.Controls.Add(this.label4);
            this.tpTimtheongaynhap.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tpTimtheongaynhap.Location = new System.Drawing.Point(4, 25);
            this.tpTimtheongaynhap.Name = "tpTimtheongaynhap";
            this.tpTimtheongaynhap.Padding = new System.Windows.Forms.Padding(3);
            this.tpTimtheongaynhap.Size = new System.Drawing.Size(569, 262);
            this.tpTimtheongaynhap.TabIndex = 2;
            this.tpTimtheongaynhap.Text = "Tìm theo ngày nhập";
            // 
            // txtNgayNhap
            // 
            this.txtNgayNhap.Location = new System.Drawing.Point(148, 38);
            this.txtNgayNhap.Name = "txtNgayNhap";
            this.txtNgayNhap.Size = new System.Drawing.Size(199, 26);
            this.txtNgayNhap.TabIndex = 5;
            // 
            // btnThoatngay
            // 
            this.btnThoatngay.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoatngay.ForeColor = System.Drawing.Color.Blue;
            this.btnThoatngay.Location = new System.Drawing.Point(462, 98);
            this.btnThoatngay.Name = "btnThoatngay";
            this.btnThoatngay.Size = new System.Drawing.Size(81, 37);
            this.btnThoatngay.TabIndex = 4;
            this.btnThoatngay.Text = "Thoát";
            this.btnThoatngay.UseVisualStyleBackColor = true;
            // 
            // btnTimkiemngaynhap
            // 
            this.btnTimkiemngaynhap.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimkiemngaynhap.ForeColor = System.Drawing.Color.Blue;
            this.btnTimkiemngaynhap.Location = new System.Drawing.Point(383, 26);
            this.btnTimkiemngaynhap.Name = "btnTimkiemngaynhap";
            this.btnTimkiemngaynhap.Size = new System.Drawing.Size(107, 38);
            this.btnTimkiemngaynhap.TabIndex = 3;
            this.btnTimkiemngaynhap.Text = "Tìm kiếm";
            this.btnTimkiemngaynhap.UseVisualStyleBackColor = true;
            this.btnTimkiemngaynhap.Click += new System.EventHandler(this.btnTimkiemngaynhap_Click);
            // 
            // dgvDanhsachngaynhap
            // 
            this.dgvDanhsachngaynhap.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhsachngaynhap.Location = new System.Drawing.Point(6, 141);
            this.dgvDanhsachngaynhap.Name = "dgvDanhsachngaynhap";
            this.dgvDanhsachngaynhap.RowHeadersWidth = 51;
            this.dgvDanhsachngaynhap.RowTemplate.Height = 24;
            this.dgvDanhsachngaynhap.Size = new System.Drawing.Size(557, 115);
            this.dgvDanhsachngaynhap.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 18);
            this.label4.TabIndex = 0;
            this.label4.Text = " Nhập ngày nhập:";
            // 
            // tpTimtheosophieu
            // 
            this.tpTimtheosophieu.BackColor = System.Drawing.Color.Gainsboro;
            this.tpTimtheosophieu.Controls.Add(this.txtSophieunhap);
            this.tpTimtheosophieu.Controls.Add(this.dgvDanhsachsophieu);
            this.tpTimtheosophieu.Controls.Add(this.label3);
            this.tpTimtheosophieu.Controls.Add(this.btnTimkiemSophieunhap);
            this.tpTimtheosophieu.Controls.Add(this.btnthoat1);
            this.tpTimtheosophieu.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tpTimtheosophieu.Location = new System.Drawing.Point(4, 25);
            this.tpTimtheosophieu.Name = "tpTimtheosophieu";
            this.tpTimtheosophieu.Padding = new System.Windows.Forms.Padding(3);
            this.tpTimtheosophieu.Size = new System.Drawing.Size(569, 262);
            this.tpTimtheosophieu.TabIndex = 1;
            this.tpTimtheosophieu.Text = "Tìm theo số phiếu";
            // 
            // txtSophieunhap
            // 
            this.txtSophieunhap.Location = new System.Drawing.Point(165, 34);
            this.txtSophieunhap.Name = "txtSophieunhap";
            this.txtSophieunhap.Size = new System.Drawing.Size(156, 26);
            this.txtSophieunhap.TabIndex = 9;
            // 
            // dgvDanhsachsophieu
            // 
            this.dgvDanhsachsophieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhsachsophieu.Location = new System.Drawing.Point(6, 105);
            this.dgvDanhsachsophieu.Name = "dgvDanhsachsophieu";
            this.dgvDanhsachsophieu.RowHeadersWidth = 51;
            this.dgvDanhsachsophieu.RowTemplate.Height = 24;
            this.dgvDanhsachsophieu.Size = new System.Drawing.Size(557, 150);
            this.dgvDanhsachsophieu.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(32, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 18);
            this.label3.TabIndex = 8;
            this.label3.Text = "Nhập số phiếu:";
            // 
            // btnTimkiemSophieunhap
            // 
            this.btnTimkiemSophieunhap.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimkiemSophieunhap.ForeColor = System.Drawing.Color.Blue;
            this.btnTimkiemSophieunhap.Location = new System.Drawing.Point(339, 25);
            this.btnTimkiemSophieunhap.Name = "btnTimkiemSophieunhap";
            this.btnTimkiemSophieunhap.Size = new System.Drawing.Size(104, 33);
            this.btnTimkiemSophieunhap.TabIndex = 6;
            this.btnTimkiemSophieunhap.Text = "Tìm kiếm ";
            this.btnTimkiemSophieunhap.UseVisualStyleBackColor = true;
            this.btnTimkiemSophieunhap.Click += new System.EventHandler(this.btnTimkiemSophieunhap_Click);
            // 
            // btnthoat1
            // 
            this.btnthoat1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthoat1.ForeColor = System.Drawing.Color.Blue;
            this.btnthoat1.Location = new System.Drawing.Point(460, 61);
            this.btnthoat1.Name = "btnthoat1";
            this.btnthoat1.Size = new System.Drawing.Size(91, 38);
            this.btnthoat1.TabIndex = 7;
            this.btnthoat1.Text = "Thoát";
            this.btnthoat1.UseVisualStyleBackColor = true;
            // 
            // tpTimtheomahang
            // 
            this.tpTimtheomahang.BackColor = System.Drawing.Color.Gainsboro;
            this.tpTimtheomahang.Controls.Add(this.cbxMahang);
            this.tpTimtheomahang.Controls.Add(this.label2);
            this.tpTimtheomahang.Controls.Add(this.btnThoat);
            this.tpTimtheomahang.Controls.Add(this.btnTimkiem);
            this.tpTimtheomahang.Controls.Add(this.dgvDanhsachmahang);
            this.tpTimtheomahang.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tpTimtheomahang.Location = new System.Drawing.Point(4, 25);
            this.tpTimtheomahang.Name = "tpTimtheomahang";
            this.tpTimtheomahang.Padding = new System.Windows.Forms.Padding(3);
            this.tpTimtheomahang.Size = new System.Drawing.Size(569, 262);
            this.tpTimtheomahang.TabIndex = 0;
            this.tpTimtheomahang.Text = "Tìm theo mã hàng";
            // 
            // cbxMahang
            // 
            this.cbxMahang.FormattingEnabled = true;
            this.cbxMahang.Location = new System.Drawing.Point(160, 36);
            this.cbxMahang.Name = "cbxMahang";
            this.cbxMahang.Size = new System.Drawing.Size(141, 26);
            this.cbxMahang.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(32, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Nhập mã hàng:";
            // 
            // btnThoat
            // 
            this.btnThoat.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.ForeColor = System.Drawing.Color.Blue;
            this.btnThoat.Location = new System.Drawing.Point(458, 67);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(93, 36);
            this.btnThoat.TabIndex = 2;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnTimkiem
            // 
            this.btnTimkiem.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimkiem.ForeColor = System.Drawing.Color.Blue;
            this.btnTimkiem.Location = new System.Drawing.Point(336, 32);
            this.btnTimkiem.Name = "btnTimkiem";
            this.btnTimkiem.Size = new System.Drawing.Size(89, 30);
            this.btnTimkiem.TabIndex = 1;
            this.btnTimkiem.Text = "Tìm kiếm ";
            this.btnTimkiem.UseVisualStyleBackColor = true;
            this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
            // 
            // dgvDanhsachmahang
            // 
            this.dgvDanhsachmahang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhsachmahang.Location = new System.Drawing.Point(6, 109);
            this.dgvDanhsachmahang.Name = "dgvDanhsachmahang";
            this.dgvDanhsachmahang.RowHeadersWidth = 51;
            this.dgvDanhsachmahang.RowTemplate.Height = 24;
            this.dgvDanhsachmahang.Size = new System.Drawing.Size(557, 150);
            this.dgvDanhsachmahang.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpTimtheomahang);
            this.tabControl1.Controls.Add(this.tpTimtheosophieu);
            this.tabControl1.Controls.Add(this.tpTimtheongaynhap);
            this.tabControl1.Location = new System.Drawing.Point(219, 155);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(577, 291);
            this.tabControl1.TabIndex = 0;
            // 
            // Timhangnhapkho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(962, 597);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControl1);
            this.Name = "Timhangnhapkho";
            this.Text = "Timhangnhapkho";
            this.Load += new System.EventHandler(this.Timhangnhapkho_Load);
            this.tpTimtheongaynhap.ResumeLayout(false);
            this.tpTimtheongaynhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhsachngaynhap)).EndInit();
            this.tpTimtheosophieu.ResumeLayout(false);
            this.tpTimtheosophieu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhsachsophieu)).EndInit();
            this.tpTimtheomahang.ResumeLayout(false);
            this.tpTimtheomahang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhsachmahang)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tpTimtheongaynhap;
        private System.Windows.Forms.TabPage tpTimtheosophieu;
        private System.Windows.Forms.TabPage tpTimtheomahang;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnTimkiem;
        private System.Windows.Forms.DataGridView dgvDanhsachmahang;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.ComboBox cbxMahang;
        private System.Windows.Forms.DataGridView dgvDanhsachsophieu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnTimkiemSophieunhap;
        private System.Windows.Forms.Button btnthoat1;
        private System.Windows.Forms.Button btnThoatngay;
        private System.Windows.Forms.Button btnTimkiemngaynhap;
        private System.Windows.Forms.DataGridView dgvDanhsachngaynhap;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSophieunhap;
        private System.Windows.Forms.TextBox txtNgayNhap;
    }
}