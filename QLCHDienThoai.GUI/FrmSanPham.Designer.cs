namespace QLCHDienThoai.GUI
{
    partial class FrmSanPham
    {
        private System.ComponentModel.IContainer components = null;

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
            grpThongTin = new GroupBox();
            txtMaSP = new TextBox();
            txtTenSP = new TextBox();
            txtModel = new TextBox();
            cboMaLoai = new ComboBox();
            cboMaHang = new ComboBox();
            grpCauHinh = new GroupBox();
            cboRAM = new ComboBox();
            cboBoNhoTrong = new ComboBox();
            txtManHinh = new TextBox();
            txtDoPhanGiai = new TextBox();
            txtCPU = new TextBox();
            txtCamera = new TextBox();
            txtDungLuongPin = new TextBox();
            cboHeDieuHanh = new ComboBox();
            txtMauSac = new TextBox();
            txtMoTa = new TextBox();
            grpGiaKho = new GroupBox();
            txtGiaNhap = new TextBox();
            txtGiaBan = new TextBox();
            txtSoLuongTon = new TextBox();
            dgvSanPham = new DataGridView();
            txtTimKiem = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnTimKiem = new Button();
            grpThongTin.SuspendLayout();
            grpCauHinh.SuspendLayout();
            grpGiaKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            SuspendLayout();
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(txtMaSP);
            grpThongTin.Controls.Add(txtTenSP);
            grpThongTin.Controls.Add(txtModel);
            grpThongTin.Controls.Add(cboMaLoai);
            grpThongTin.Controls.Add(cboMaHang);
            grpThongTin.Location = new Point(20, 20);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(700, 230);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sản phẩm";
            grpThongTin.BackColor = Color.White;
            grpThongTin.ForeColor = Color.FromArgb(35, 45, 60);
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(130, 30);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.ReadOnly = true;
            txtMaSP.Size = new Size(160, 27);
            txtMaSP.TabIndex = 0;
            // 
            // txtTenSP
            // 
            txtTenSP.Location = new Point(130, 70);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(430, 27);
            txtTenSP.TabIndex = 1;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(130, 110);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(160, 27);
            txtModel.TabIndex = 2;
            // 
            // cboMaLoai
            // 
            cboMaLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaLoai.Location = new Point(400, 30);
            cboMaLoai.Name = "cboMaLoai";
            cboMaLoai.Size = new Size(160, 28);
            cboMaLoai.TabIndex = 3;
            // 
            // cboMaHang
            // 
            cboMaHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaHang.Location = new Point(130, 150);
            cboMaHang.Name = "cboMaHang";
            cboMaHang.Size = new Size(160, 28);
            cboMaHang.TabIndex = 4;
            // 
            // grpCauHinh
            // 
            grpCauHinh.Controls.Add(cboRAM);
            grpCauHinh.Controls.Add(cboBoNhoTrong);
            grpCauHinh.Controls.Add(txtManHinh);
            grpCauHinh.Controls.Add(txtDoPhanGiai);
            grpCauHinh.Controls.Add(txtCPU);
            grpCauHinh.Controls.Add(txtCamera);
            grpCauHinh.Controls.Add(txtDungLuongPin);
            grpCauHinh.Controls.Add(cboHeDieuHanh);
            grpCauHinh.Controls.Add(txtMauSac);
            grpCauHinh.Controls.Add(txtMoTa);
            grpCauHinh.Location = new Point(740, 20);
            grpCauHinh.Name = "grpCauHinh";
            grpCauHinh.Size = new Size(590, 330);
            grpCauHinh.TabIndex = 1;
            grpCauHinh.TabStop = false;
            grpCauHinh.Text = "Thông số kỹ thuật";
            grpCauHinh.BackColor = Color.White;
            grpCauHinh.ForeColor = Color.FromArgb(35, 45, 60);
            // 
            // cboRAM
            // 
            cboRAM.Items.AddRange(new object[] { "4GB", "6GB", "8GB", "12GB", "16GB", "24GB" });
            cboRAM.Location = new Point(130, 30);
            cboRAM.Name = "cboRAM";
            cboRAM.Size = new Size(150, 28);
            cboRAM.TabIndex = 0;
            // 
            // cboBoNhoTrong
            // 
            cboBoNhoTrong.Items.AddRange(new object[] { "64GB", "128GB", "256GB", "512GB", "1TB", "2TB" });
            cboBoNhoTrong.Location = new Point(410, 30);
            cboBoNhoTrong.Name = "cboBoNhoTrong";
            cboBoNhoTrong.Size = new Size(150, 28);
            cboBoNhoTrong.TabIndex = 1;
            // 
            // txtManHinh
            // 
            txtManHinh.Location = new Point(130, 70);
            txtManHinh.Name = "txtManHinh";
            txtManHinh.Size = new Size(150, 27);
            txtManHinh.TabIndex = 2;
            // 
            // txtDoPhanGiai
            // 
            txtDoPhanGiai.Location = new Point(410, 70);
            txtDoPhanGiai.Name = "txtDoPhanGiai";
            txtDoPhanGiai.Size = new Size(150, 27);
            txtDoPhanGiai.TabIndex = 3;
            // 
            // txtCPU
            // 
            txtCPU.Location = new Point(130, 110);
            txtCPU.Name = "txtCPU";
            txtCPU.Size = new Size(150, 27);
            txtCPU.TabIndex = 4;
            // 
            // txtCamera
            // 
            txtCamera.Location = new Point(410, 110);
            txtCamera.Name = "txtCamera";
            txtCamera.Size = new Size(150, 27);
            txtCamera.TabIndex = 5;
            // 
            // txtDungLuongPin
            // 
            txtDungLuongPin.Location = new Point(130, 150);
            txtDungLuongPin.Name = "txtDungLuongPin";
            txtDungLuongPin.Size = new Size(150, 27);
            txtDungLuongPin.TabIndex = 6;
            // 
            // cboHeDieuHanh
            // 
            cboHeDieuHanh.Items.AddRange(new object[] { "Android", "iOS" });
            cboHeDieuHanh.Location = new Point(410, 150);
            cboHeDieuHanh.Name = "cboHeDieuHanh";
            cboHeDieuHanh.Size = new Size(150, 28);
            cboHeDieuHanh.TabIndex = 7;
            // 
            // txtMauSac
            // 
            txtMauSac.Location = new Point(130, 190);
            txtMauSac.Name = "txtMauSac";
            txtMauSac.Size = new Size(150, 27);
            txtMauSac.TabIndex = 8;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(130, 230);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(430, 60);
            txtMoTa.TabIndex = 9;
            // 
            // grpGiaKho
            // 
            grpGiaKho.Controls.Add(txtGiaNhap);
            grpGiaKho.Controls.Add(txtGiaBan);
            grpGiaKho.Controls.Add(txtSoLuongTon);
            grpGiaKho.Location = new Point(20, 270);
            grpGiaKho.Name = "grpGiaKho";
            grpGiaKho.Size = new Size(700, 100);
            grpGiaKho.TabIndex = 2;
            grpGiaKho.TabStop = false;
            grpGiaKho.Text = "Giá và kho";
            grpGiaKho.BackColor = Color.White;
            grpGiaKho.ForeColor = Color.FromArgb(35, 45, 60);
            // 
            // txtGiaNhap
            // 
            txtGiaNhap.Location = new Point(130, 30);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Size = new Size(150, 27);
            txtGiaNhap.TabIndex = 0;
            // 
            // txtGiaBan
            // 
            txtGiaBan.Location = new Point(400, 30);
            txtGiaBan.Name = "txtGiaBan";
            txtGiaBan.Size = new Size(160, 27);
            txtGiaBan.TabIndex = 1;
            // 
            // txtSoLuongTon
            // 
            txtSoLuongTon.Location = new Point(130, 65);
            txtSoLuongTon.Name = "txtSoLuongTon";
            txtSoLuongTon.Size = new Size(150, 27);
            txtSoLuongTon.TabIndex = 2;
            // 
            // dgvSanPham
            // 
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.AllowUserToDeleteRows = false;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.ColumnHeadersHeight = 36;
            dgvSanPham.Location = new Point(20, 440);
            dgvSanPham.MultiSelect = false;
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.ReadOnly = true;
            dgvSanPham.RowHeadersVisible = false;
            dgvSanPham.RowHeadersWidth = 51;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.Size = new Size(1650, 550);
            dgvSanPham.TabIndex = 9;
            dgvSanPham.BackgroundColor = Color.White;
            dgvSanPham.BorderStyle = BorderStyle.None;
            dgvSanPham.EnableHeadersVisualStyles = false;
            dgvSanPham.GridColor = Color.FromArgb(230, 234, 240);
            dgvSanPham.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 100, 180);
            dgvSanPham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSanPham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvSanPham.DefaultCellStyle.ForeColor = Color.FromArgb(35, 45, 60);
            dgvSanPham.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 233, 248);
            dgvSanPham.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 45, 60);
            dgvSanPham.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvSanPham.CellClick += dgvSanPham_CellClick;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(20, 390);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(350, 27);
            txtTimKiem.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(520, 388);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 30);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.BackColor = Color.FromArgb(40, 100, 180);
            btnThem.ForeColor = Color.White;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.Font = new Font("Segoe UI", 9F);
            btnThem.Cursor = Cursors.Hand;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(630, 388);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(100, 30);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            StyleSecondaryButton(btnSua);
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(740, 388);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 30);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            StyleSecondaryButton(btnXoa);
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(850, 388);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 30);
            btnLamMoi.TabIndex = 8;
            btnLamMoi.Text = "Làm mới";
            StyleSecondaryButton(btnLamMoi);
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(380, 388);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(100, 30);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "Tìm kiếm";
            StyleSecondaryButton(btnTimKiem);
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            AddLabel(grpThongTin, "Mã sản phẩm:", 20, 30);
            AddLabel(grpThongTin, "Loại sản phẩm:", 300, 30);
            AddLabel(grpThongTin, "Tên sản phẩm:", 20, 70);
            AddLabel(grpThongTin, "Model:", 20, 110);
            AddLabel(grpThongTin, "Hãng sản xuất:", 20, 150);

            AddLabel(grpCauHinh, "RAM:", 20, 30);
            AddLabel(grpCauHinh, "Bộ nhớ trong:", 300, 30);
            AddLabel(grpCauHinh, "Màn hình:", 20, 70);
            AddLabel(grpCauHinh, "Độ phân giải:", 300, 70);
            AddLabel(grpCauHinh, "CPU:", 20, 110);
            AddLabel(grpCauHinh, "Camera:", 300, 110);
            AddLabel(grpCauHinh, "Dung lượng pin:", 20, 150);
            AddLabel(grpCauHinh, "Hệ điều hành:", 300, 150);
            AddLabel(grpCauHinh, "Màu sắc:", 20, 190);
            AddLabel(grpCauHinh, "Mô tả:", 20, 230);

            AddLabel(grpGiaKho, "Giá nhập:", 20, 30);
            AddLabel(grpGiaKho, "Giá bán:", 300, 30);
            AddLabel(grpGiaKho, "Số lượng tồn:", 20, 65);
            txtTimKiem.PlaceholderText = "Nhập mã hoặc tên sản phẩm...";
            // 
            // FrmSanPham
            // 
            BackColor = Color.FromArgb(244, 246, 249);
            ForeColor = Color.FromArgb(35, 45, 60);
            Font = new Font("Segoe UI", 9F);
            AutoScroll = true;
            AutoScrollMinSize = new Size(950, 615);
            ClientSize = new Size(1186, 615);
            Controls.Add(grpThongTin);
            Controls.Add(grpCauHinh);
            Controls.Add(grpGiaKho);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTimKiem);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(dgvSanPham);
            Name = "FrmSanPham";
            StartPosition = FormStartPosition.Manual;
            Text = "Quản lý sản phẩm điện thoại";
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpCauHinh.ResumeLayout(false);
            grpCauHinh.PerformLayout();
            grpGiaKho.ResumeLayout(false);
            grpGiaKho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        // =========================
        // HELPER LABEL
        // =========================
        private void AddLabel(
            System.Windows.Forms.Control parent,
            string text,
            int x,
            int y)
        {
            System.Windows.Forms.Label label =
                new System.Windows.Forms.Label();

            label.Text = text;
            label.AutoSize = true;
            label.Location = new System.Drawing.Point(x, y);

            parent.Controls.Add(label);
        }

        private void StyleSecondaryButton(Button button)
        {
            button.BackColor = Color.White;
            button.ForeColor = Color.FromArgb(35, 45, 60);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(220, 225, 232);
            button.Font = new Font("Segoe UI", 9F);
            button.Cursor = Cursors.Hand;
        }

        // =========================
        // CONTROLS
        // =========================
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.GroupBox grpCauHinh;
        private System.Windows.Forms.GroupBox grpGiaKho;

        private System.Windows.Forms.DataGridView dgvSanPham;

        private System.Windows.Forms.TextBox txtMaSP;
        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.TextBox txtModel;

        private System.Windows.Forms.ComboBox cboMaLoai;
        private System.Windows.Forms.ComboBox cboMaHang;

        private System.Windows.Forms.ComboBox cboRAM;
        private System.Windows.Forms.ComboBox cboBoNhoTrong;
        private System.Windows.Forms.ComboBox cboHeDieuHanh;

        private System.Windows.Forms.TextBox txtManHinh;
        private System.Windows.Forms.TextBox txtDoPhanGiai;
        private System.Windows.Forms.TextBox txtCPU;
        private System.Windows.Forms.TextBox txtCamera;
        private System.Windows.Forms.TextBox txtDungLuongPin;
        private System.Windows.Forms.TextBox txtMauSac;
        private System.Windows.Forms.TextBox txtMoTa;

        private System.Windows.Forms.TextBox txtGiaNhap;
        private System.Windows.Forms.TextBox txtGiaBan;
        private System.Windows.Forms.TextBox txtSoLuongTon;

        private System.Windows.Forms.TextBox txtTimKiem;

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnTimKiem;
    }
}