namespace QLCHDienThoai.GUI
{
    partial class FrmThanhToan
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMaHD;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblThanhTien;
        private System.Windows.Forms.Label lblPhuongThuc;

        private System.Windows.Forms.TextBox txtMaHD;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.TextBox txtGiamGia;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.TextBox txtThanhTien;

        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.ComboBox cboPhuongThuc;

        private System.Windows.Forms.NumericUpDown numSoLuong;

        private System.Windows.Forms.DataGridView dgvChiTiet;

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThanhToan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblMaHD = new Label();
            lblKhachHang = new Label();
            lblNhanVien = new Label();
            lblSanPham = new Label();
            lblSoLuong = new Label();
            lblDonGia = new Label();
            lblGiamGia = new Label();
            lblTongTien = new Label();
            lblThanhTien = new Label();
            lblPhuongThuc = new Label();
            txtMaHD = new TextBox();
            txtDonGia = new TextBox();
            txtGiamGia = new TextBox();
            txtTongTien = new TextBox();
            txtThanhTien = new TextBox();
            cboKhachHang = new ComboBox();
            cboNhanVien = new ComboBox();
            cboSanPham = new ComboBox();
            cboPhuongThuc = new ComboBox();
            numSoLuong = new NumericUpDown();
            dgvChiTiet = new DataGridView();
            btnThem = new Button();
            btnXoa = new Button();
            btnThanhToan = new Button();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(30, 60, 100);
            lblTieuDe.Location = new Point(40, 22);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(372, 41);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THANH TOÁN HÓA ĐƠN";
            // 
            // lblMaHD
            // 
            lblMaHD.AutoSize = true;
            lblMaHD.Location = new Point(40, 106);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new Size(92, 20);
            lblMaHD.TabIndex = 1;
            lblMaHD.Text = "Mã hóa đơn:";
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Location = new Point(40, 162);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(89, 20);
            lblKhachHang.TabIndex = 3;
            lblKhachHang.Text = "Khách hàng:";
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Location = new Point(500, 106);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(78, 20);
            lblNhanVien.TabIndex = 5;
            lblNhanVien.Text = "Nhân viên:";
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(40, 238);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(78, 20);
            lblSanPham.TabIndex = 7;
            lblSanPham.Text = "Sản phẩm:";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(500, 238);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(72, 20);
            lblSoLuong.TabIndex = 9;
            lblSoLuong.Text = "Số lượng:";
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(40, 294);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(65, 20);
            lblDonGia.TabIndex = 11;
            lblDonGia.Text = "Đơn giá:";
            // 
            // lblGiamGia
            // 
            lblGiamGia.AutoSize = true;
            lblGiamGia.Location = new Point(742, 715);
            lblGiamGia.Name = "lblGiamGia";
            lblGiamGia.Size = new Size(72, 20);
            lblGiamGia.TabIndex = 18;
            lblGiamGia.Text = "Giảm giá:";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Location = new Point(739, 754);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(75, 20);
            lblTongTien.TabIndex = 16;
            lblTongTien.Text = "Tổng tiền:";
            // 
            // lblThanhTien
            // 
            lblThanhTien.AutoSize = true;
            lblThanhTien.Location = new Point(733, 676);
            lblThanhTien.Name = "lblThanhTien";
            lblThanhTien.Size = new Size(81, 20);
            lblThanhTien.TabIndex = 20;
            lblThanhTien.Text = "Thành tiền:";
            // 
            // lblPhuongThuc
            // 
            lblPhuongThuc.AutoSize = true;
            lblPhuongThuc.Location = new Point(303, 676);
            lblPhuongThuc.Name = "lblPhuongThuc";
            lblPhuongThuc.Size = new Size(171, 20);
            lblPhuongThuc.TabIndex = 22;
            lblPhuongThuc.Text = "Phương thức thanh toán:";
            // 
            // txtMaHD
            // 
            txtMaHD.Location = new Point(150, 100);
            txtMaHD.Margin = new Padding(3, 4, 3, 4);
            txtMaHD.Name = "txtMaHD";
            txtMaHD.ReadOnly = true;
            txtMaHD.Size = new Size(250, 27);
            txtMaHD.TabIndex = 2;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(150, 288);
            txtDonGia.Margin = new Padding(3, 4, 3, 4);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.ReadOnly = true;
            txtDonGia.Size = new Size(200, 27);
            txtDonGia.TabIndex = 12;
            // 
            // txtGiamGia
            // 
            txtGiamGia.Location = new Point(832, 712);
            txtGiamGia.Margin = new Padding(3, 4, 3, 4);
            txtGiamGia.Name = "txtGiamGia";
            txtGiamGia.Size = new Size(180, 27);
            txtGiamGia.TabIndex = 19;
            txtGiamGia.Text = "0";
            // 
            // txtTongTien
            // 
            txtTongTien.Location = new Point(832, 673);
            txtTongTien.Margin = new Padding(3, 4, 3, 4);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(180, 27);
            txtTongTien.TabIndex = 17;
            // 
            // txtThanhTien
            // 
            txtThanhTien.Location = new Point(832, 747);
            txtThanhTien.Margin = new Padding(3, 4, 3, 4);
            txtThanhTien.Name = "txtThanhTien";
            txtThanhTien.ReadOnly = true;
            txtThanhTien.Size = new Size(180, 27);
            txtThanhTien.TabIndex = 21;
            // 
            // cboKhachHang
            // 
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.Location = new Point(150, 156);
            cboKhachHang.Margin = new Padding(3, 4, 3, 4);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(250, 28);
            cboKhachHang.TabIndex = 4;
            // 
            // cboNhanVien
            // 
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.Location = new Point(610, 100);
            cboNhanVien.Margin = new Padding(3, 4, 3, 4);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(300, 28);
            cboNhanVien.TabIndex = 6;
            // 
            // cboSanPham
            // 
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Location = new Point(150, 231);
            cboSanPham.Margin = new Padding(3, 4, 3, 4);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(300, 28);
            cboSanPham.TabIndex = 8;
            // 
            // cboPhuongThuc
            // 
            cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhuongThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            cboPhuongThuc.Location = new Point(490, 672);
            cboPhuongThuc.Margin = new Padding(3, 4, 3, 4);
            cboPhuongThuc.Name = "cboPhuongThuc";
            cboPhuongThuc.Size = new Size(220, 28);
            cboPhuongThuc.TabIndex = 23;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(610, 231);
            numSoLuong.Margin = new Padding(3, 4, 3, 4);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(100, 27);
            numSoLuong.TabIndex = 10;
            numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.ColumnHeadersHeight = 29;
            dgvChiTiet.Location = new Point(40, 350);
            dgvChiTiet.Margin = new Padding(3, 4, 3, 4);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(1246, 288);
            dgvChiTiet.TabIndex = 14;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(40, 120, 200);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(750, 225);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(160, 50);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm sản phẩm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(40, 656);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(120, 44);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa sản phẩm";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThanhToan
            // 
            btnThanhToan.BackColor = Color.FromArgb(30, 150, 90);
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(1127, 700);
            btnThanhToan.Margin = new Padding(3, 4, 3, 4);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(159, 50);
            btnThanhToan.TabIndex = 24;
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // FrmThanhToan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1328, 1125);
            Controls.Add(lblThanhTien);
            Controls.Add(lblGiamGia);
            Controls.Add(lblTongTien);
            Controls.Add(lblTieuDe);
            Controls.Add(lblMaHD);
            Controls.Add(txtMaHD);
            Controls.Add(lblPhuongThuc);
            Controls.Add(cboPhuongThuc);
            Controls.Add(lblKhachHang);
            Controls.Add(cboKhachHang);
            Controls.Add(lblNhanVien);
            Controls.Add(cboNhanVien);
            Controls.Add(lblSanPham);
            Controls.Add(cboSanPham);
            Controls.Add(lblSoLuong);
            Controls.Add(numSoLuong);
            Controls.Add(lblDonGia);
            Controls.Add(txtDonGia);
            Controls.Add(btnThem);
            Controls.Add(dgvChiTiet);
            Controls.Add(btnXoa);
            Controls.Add(txtTongTien);
            Controls.Add(txtGiamGia);
            Controls.Add(txtThanhTien);
            Controls.Add(btnThanhToan);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmThanhToan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thanh toán hóa đơn";
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}