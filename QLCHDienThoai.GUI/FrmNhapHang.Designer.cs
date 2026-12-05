
namespace QLCHDienThoai.GUI
{
    partial class FrmNhapHang
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMaPN;
        private System.Windows.Forms.Label lblNCC;
        private System.Windows.Forms.Label lblNV;
        private System.Windows.Forms.Label lblNgayNhap;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblGhiChu;

        private System.Windows.Forms.TextBox txtMaPN;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.TextBox txtGhiChu;

        private System.Windows.Forms.ComboBox cboNhaCungCap;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.ComboBox cboSanPham;

        private System.Windows.Forms.DateTimePicker dtpNgayNhap;
        private System.Windows.Forms.DataGridView dgvChiTiet;

        private System.Windows.Forms.Button btnThemSP;
        private System.Windows.Forms.Button btnXoaSP;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnLamMoi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMaPN = new System.Windows.Forms.Label();
            this.lblNCC = new System.Windows.Forms.Label();
            this.lblNV = new System.Windows.Forms.Label();
            this.lblNgayNhap = new System.Windows.Forms.Label();
            this.lblSanPham = new System.Windows.Forms.Label();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();

            this.txtMaPN = new System.Windows.Forms.TextBox();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();

            this.cboNhaCungCap = new System.Windows.Forms.ComboBox();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.cboSanPham = new System.Windows.Forms.ComboBox();

            this.dtpNgayNhap = new System.Windows.Forms.DateTimePicker();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();

            this.btnThemSP = new System.Windows.Forms.Button();
            this.btnXoaSP = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvChiTiet)).BeginInit();

            this.SuspendLayout();

            // Form
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý nhập hàng";

            // Title
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font =
                new System.Drawing.Font("Segoe UI", 18F,
                System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Location =
                new System.Drawing.Point(380, 20);
            this.lblTieuDe.Text = "QUẢN LÝ NHẬP HÀNG";

            // Labels
            this.lblMaPN.Text = "Mã phiếu nhập:";
            this.lblMaPN.Location = new System.Drawing.Point(40, 80);
            this.lblMaPN.AutoSize = true;

            this.lblNCC.Text = "Nhà cung cấp:";
            this.lblNCC.Location = new System.Drawing.Point(40, 125);
            this.lblNCC.AutoSize = true;

            this.lblNV.Text = "Nhân viên nhập:";
            this.lblNV.Location = new System.Drawing.Point(40, 170);
            this.lblNV.AutoSize = true;

            this.lblNgayNhap.Text = "Ngày nhập:";
            this.lblNgayNhap.Location = new System.Drawing.Point(570, 80);
            this.lblNgayNhap.AutoSize = true;

            this.lblGhiChu.Text = "Ghi chú:";
            this.lblGhiChu.Location = new System.Drawing.Point(570, 125);
            this.lblGhiChu.AutoSize = true;

            // TextBoxes
            this.txtMaPN.Location = new System.Drawing.Point(170, 77);
            this.txtMaPN.Size = new System.Drawing.Size(300, 27);
            this.txtMaPN.ReadOnly = true;

            // ComboBoxes
            this.cboNhaCungCap.Location =
                new System.Drawing.Point(170, 122);
            this.cboNhaCungCap.Size =
                new System.Drawing.Size(300, 27);
            this.cboNhaCungCap.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cboNhanVien.Location =
                new System.Drawing.Point(170, 167);
            this.cboNhanVien.Size =
                new System.Drawing.Size(300, 27);
            this.cboNhanVien.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            // DateTimePicker
            this.dtpNgayNhap.Location =
                new System.Drawing.Point(680, 77);
            this.dtpNgayNhap.Size =
                new System.Drawing.Size(300, 27);
            this.dtpNgayNhap.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;

            // GhiChu
            this.txtGhiChu.Location =
                new System.Drawing.Point(680, 122);
            this.txtGhiChu.Size =
                new System.Drawing.Size(300, 60);
            this.txtGhiChu.Multiline = true;

            // Product
            this.lblSanPham.Text = "Sản phẩm:";
            this.lblSanPham.Location =
                new System.Drawing.Point(40, 230);
            this.lblSanPham.AutoSize = true;

            this.cboSanPham.Location =
                new System.Drawing.Point(170, 227);
            this.cboSanPham.Size =
                new System.Drawing.Size(300, 27);
            this.cboSanPham.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Quantity
            this.lblSoLuong.Text = "Số lượng:";
            this.lblSoLuong.Location =
                new System.Drawing.Point(500, 230);
            this.lblSoLuong.AutoSize = true;

            this.txtSoLuong.Location =
                new System.Drawing.Point(580, 227);
            this.txtSoLuong.Size =
                new System.Drawing.Size(100, 27);

            // Price
            this.lblDonGia.Text = "Đơn giá:";
            this.lblDonGia.Location =
                new System.Drawing.Point(710, 230);
            this.lblDonGia.AutoSize = true;

            this.txtDonGia.Location =
                new System.Drawing.Point(780, 227);
            this.txtDonGia.Size =
                new System.Drawing.Size(200, 27);

            // Add product button
            this.btnThemSP.Text = "Thêm sản phẩm";
            this.btnThemSP.Location =
                new System.Drawing.Point(170, 275);
            this.btnThemSP.Size =
                new System.Drawing.Size(150, 35);
            this.btnThemSP.Click +=
                new System.EventHandler(this.btnThemSP_Click);

            // Remove product button
            this.btnXoaSP.Text = "Xóa sản phẩm";
            this.btnXoaSP.Location =
                new System.Drawing.Point(340, 275);
            this.btnXoaSP.Size =
                new System.Drawing.Size(150, 35);
            this.btnXoaSP.Click +=
                new System.EventHandler(this.btnXoaSP_Click);

            // DataGridView
            this.dgvChiTiet.Location =
                new System.Drawing.Point(40, 330);
            this.dgvChiTiet.Size =
                new System.Drawing.Size(1000, 250);

            this.dgvChiTiet.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.AllowUserToAddRows = false;

            // Total
            this.lblTongTien.Text = "Tổng tiền:";
            this.lblTongTien.Location =
                new System.Drawing.Point(650, 600);
            this.lblTongTien.AutoSize = true;

            this.txtTongTien.Location =
                new System.Drawing.Point(740, 597);
            this.txtTongTien.Size =
                new System.Drawing.Size(300, 27);
            this.txtTongTien.ReadOnly = true;

            // Save button
            this.btnLuu.Text = "Lưu phiếu nhập";
            this.btnLuu.Location =
                new System.Drawing.Point(650, 640);
            this.btnLuu.Size =
                new System.Drawing.Size(150, 35);
            this.btnLuu.Click +=
                new System.EventHandler(this.btnLuu_Click);

            // Refresh button
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Location =
                new System.Drawing.Point(820, 640);
            this.btnLamMoi.Size =
                new System.Drawing.Size(150, 35);
            this.btnLamMoi.Click +=
                new System.EventHandler(this.btnLamMoi_Click);

            // Add controls
            this.Controls.Add(this.lblTieuDe);

            this.Controls.Add(this.lblMaPN);
            this.Controls.Add(this.lblNCC);
            this.Controls.Add(this.lblNV);
            this.Controls.Add(this.lblNgayNhap);
            this.Controls.Add(this.lblGhiChu);

            this.Controls.Add(this.txtMaPN);
            this.Controls.Add(this.cboNhaCungCap);
            this.Controls.Add(this.cboNhanVien);
            this.Controls.Add(this.dtpNgayNhap);
            this.Controls.Add(this.txtGhiChu);

            this.Controls.Add(this.lblSanPham);
            this.Controls.Add(this.cboSanPham);
            this.Controls.Add(this.lblSoLuong);
            this.Controls.Add(this.txtSoLuong);
            this.Controls.Add(this.lblDonGia);
            this.Controls.Add(this.txtDonGia);

            this.Controls.Add(this.btnThemSP);
            this.Controls.Add(this.btnXoaSP);
            this.Controls.Add(this.dgvChiTiet);

            this.Controls.Add(this.lblTongTien);
            this.Controls.Add(this.txtTongTien);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnLamMoi);

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvChiTiet)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
