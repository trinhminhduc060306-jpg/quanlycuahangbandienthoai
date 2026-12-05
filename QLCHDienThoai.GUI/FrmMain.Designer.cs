
using QLCHDienThoai.BUS;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLCHDienThoai.GUI
{
    public partial class FrmMain : Form
    {
        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlContent;

        private Label lblTenCuaHang;
        private Label lblTaiKhoan;

        private Button btnTrangChu;
        private Button btnDanhSachSanPham;
        private Button btnQuanLySanPham;
        private Button btnKhachHang;
        private Button btnNhanVien;
        private Button btnQuanLyKhoHang;
        private Button btnNhapHang;
        private Button btnHoaDon;
        private Button btnQuanTriNguoiDung;
        private Button btnThongKe;
        private Button btnDangXuat;
        private Button btnThanhToan;
        private Button btnXuatKho;

        private Form formDangMo = null;
        private TableLayoutPanel tlpMain;
        private string tenVaiTro;
        

        
        public FrmMain(string vaiTro)
        {
            InitializeComponent();

            tenVaiTro = vaiTro;

            this.WindowState = FormWindowState.Maximized;

            TaoGiaoDien();
            PhanQuyenGiaoDien();
            MoTrangChu();
        }

        // =========================
        // TAO GIAO DIEN
        // =========================
        private void TaoGiaoDien()
        {
            this.Text = "Quan ly cua hang dien thoai";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 600);
            this.BackColor = Color.White;

            // =================================
            // TABLE LAYOUT CHIA BO CUC CHINH
            // =================================
            tlpMain = new TableLayoutPanel();

            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Margin = new Padding(0);
            tlpMain.Padding = new Padding(0);

            tlpMain.ColumnCount = 2;
            tlpMain.RowCount = 2;

            // Cot 1: Sidebar co dinh 230px
            tlpMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 230F));

            // Cot 2: Content chiem phan con lai
            tlpMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            // Hang 1: Header co dinh 65px
            tlpMain.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65F));

            // Hang 2: Content chiem phan con lai
            tlpMain.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            // =================================
            // SIDEBAR
            // =================================
            pnlSidebar = new Panel();

            pnlSidebar.Dock = DockStyle.Fill;
            pnlSidebar.Margin = new Padding(0);
            pnlSidebar.BackColor = Color.FromArgb(35, 45, 60);

            // =================================
            // HEADER
            // =================================
            pnlHeader = new Panel();

            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Margin = new Padding(0);
            pnlHeader.BackColor = Color.FromArgb(245, 247, 250);

            // =================================
            // CONTENT
            // =================================
            pnlContent = new Panel();

            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Margin = new Padding(0);
            pnlContent.Padding = new Padding(0);
            pnlContent.BackColor = Color.White;

            // =================================
            // ADD CONTROLS VAO TABLE
            // =================================

            // Sidebar chiem cot 0, ca 2 hang
            tlpMain.Controls.Add(pnlSidebar, 0, 0);
            tlpMain.SetRowSpan(pnlSidebar, 2);

            // Header nam o cot 1, hang 0
            tlpMain.Controls.Add(pnlHeader, 1, 0);

            // Content nam o cot 1, hang 1
            tlpMain.Controls.Add(pnlContent, 1, 1);

            // Them TableLayoutPanel vao Form
            this.Controls.Add(tlpMain);

            // Tao giao dien cac khu vuc
            TaoHeader();
            TaoSidebar();
        }
       
        // =========================
        // HEADER
        // =========================
        private void TaoHeader()
        {
            lblTenCuaHang = new Label();
            lblTenCuaHang.Text = "QUAN LY CUA HANG DIEN THOAI";
            lblTenCuaHang.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblTenCuaHang.ForeColor = Color.FromArgb(35, 45, 60);
            lblTenCuaHang.AutoSize = true;
            lblTenCuaHang.Location = new Point(20, 18);

            pnlHeader.Controls.Add(lblTenCuaHang);

            lblTaiKhoan = new Label();
            lblTaiKhoan.Text = "Xin chao, " + tenVaiTro;
            lblTaiKhoan.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblTaiKhoan.ForeColor = Color.FromArgb(70, 80, 90);
            lblTaiKhoan.AutoSize = true;
            lblTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTaiKhoan.Location = new Point(750
                , 23);

            pnlHeader.Controls.Add(lblTaiKhoan);
        }

        // =========================
        // SIDEBAR
        // =========================
        private void TaoSidebar()
        {
            Label lblLogo = new Label();
            lblLogo.Text = "PHONE STORE";
            lblLogo.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Height = 70;

            pnlSidebar.Controls.Add(lblLogo);

            btnTrangChu = TaoButton("Trang chu");
            btnDanhSachSanPham = TaoButton("Danh sach san pham");
            btnThanhToan = TaoButton("Thanh toan");
            btnQuanLySanPham = TaoButton("Quan ly san pham");
            btnKhachHang = TaoButton("Khach hang");
            btnNhanVien = TaoButton("Nhan vien");
            btnQuanLyKhoHang = TaoButton("Quan ly kho hang");
            btnNhapHang = TaoButton("Nhap hang");
            btnHoaDon = TaoButton("Hoa don");
            btnQuanTriNguoiDung = TaoButton("Quan tri nguoi dung");
            btnThongKe = TaoButton("Thong ke");
            btnDangXuat = TaoButton("Dang xuat");
            btnXuatKho = TaoButton("Xuat kho");

            btnTrangChu.Click += (s, e) => MoTrangChu();

            btnDanhSachSanPham.Click += (s, e) =>
                MoFormCon(new FrmDanhSachSanPham());

            btnQuanLySanPham.Click += (s, e) =>
                MoFormCon(new FrmSanPham());

            btnKhachHang.Click += (s, e) =>
                MoFormCon(new FrmKhachHang());

            btnThanhToan.Click += (s, e) =>
                MoFormCon(new FrmThanhToan());

            btnNhanVien.Click += (s, e) =>
                MoFormCon(new FrmNhanVien());

            btnQuanLyKhoHang.Click += (s, e) =>
                MoFormCon(new FrmKho());

            btnNhapHang.Click += (s, e) =>
                MoFormCon(new FrmNhapHang());


            btnHoaDon.Click += (s, e) =>
                MoFormCon(new FrmHoaDon());

            btnQuanTriNguoiDung.Click += (s, e) =>
                MoFormCon(new FrmQuanTriNguoiDung());

            btnThongKe.Click += (s, e) =>
                MoFormCon(new FrmBaoCao());
            btnXuatKho.Click += (s, e) =>
                MoFormCon(new FrmXuatKho());

            btnDangXuat.Click += BtnDangXuat_Click;

            // Them cac nut vao sidebar
           
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Controls.Add(btnThongKe);
            pnlSidebar.Controls.Add(btnQuanTriNguoiDung);
            pnlSidebar.Controls.Add(btnHoaDon);
            pnlSidebar.Controls.Add(btnXuatKho);
            pnlSidebar.Controls.Add(btnNhapHang);
            pnlSidebar.Controls.Add(btnQuanLyKhoHang);
            pnlSidebar.Controls.Add(btnNhanVien);
            pnlSidebar.Controls.Add(btnKhachHang);
            pnlSidebar.Controls.Add(btnThanhToan);
            pnlSidebar.Controls.Add(btnQuanLySanPham);
            pnlSidebar.Controls.Add(btnDanhSachSanPham);
            pnlSidebar.Controls.Add(btnTrangChu);
        }

        // =========================
        // TAO BUTTON MENU
        // =========================
        private Button TaoButton(string text)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Dock = DockStyle.Top;
            btn.Height = 45;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.BackColor = Color.FromArgb(35, 45, 60);
            btn.ForeColor = Color.White;

            btn.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(55, 70, 90);
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(35, 45, 60);
            };

            return btn;
        }

        // =========================
        // MO FORM CON TRONG PANEL
        // =========================
        private void MoFormCon(Form formCon)
        {
            if (formDangMo != null)
            {
                pnlContent.Controls.Remove(formDangMo);

                formDangMo.Close();
                formDangMo.Dispose();

                formDangMo = null;
            }

            pnlContent.SuspendLayout();

            formDangMo = formCon;

            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            formCon.Margin = new Padding(0);
            formCon.Padding = new Padding(0);

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(formCon);

            formCon.Show();

            pnlContent.ResumeLayout(true);
        }

        // =========================
        // TRANG CHU
        // =========================
        private void MoTrangChu()
        {
            if (formDangMo != null)
            {
                formDangMo.Close();
                formDangMo.Dispose();
                formDangMo = null;
            }

            pnlContent.Controls.Clear();

            Label lblWelcome = new Label();
            lblWelcome.Text =
                "CHAO MUNG DEN VOI HE THONG QUAN LY CUA HANG DIEN THOAI";

            lblWelcome.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(35, 45, 60);
            lblWelcome.Dock = DockStyle.Top;
            lblWelcome.Height = 100;
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;

            pnlContent.Controls.Add(lblWelcome);
        }

        // =========================
        // THONG BAO CHUC NANG
        // =========================
        private void HienThongBao(string tenChucNang)
        {
            MessageBox.Show(
                "Chuc nang " + tenChucNang +
                " se duoc phat trien sau!",
                "Thong bao",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =========================
        // DANG XUAT
        // =========================
        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Ban co chac chan muon dang xuat?",
                "Xac nhan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                FrmDangNhap frmDangNhap = new FrmDangNhap();

                frmDangNhap.Show();

                this.Close();
            }
        }
        private void OpenForm(Form childForm)
        {
            pnlContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private bool CoQuyen(string maChucNang)
        {
            return PhanQuyenBUS.KiemTraQuyen(
                tenVaiTro,
                maChucNang
            );
        }

        private void PhanQuyenGiaoDien()
        {
            btnTrangChu.Visible = true;
            btnDangXuat.Visible = true;

            btnDanhSachSanPham.Visible =
                CoQuyen("SANPHAM_XEM");

            btnQuanLySanPham.Visible =
                CoQuyen("SANPHAM_THEM") ||
                CoQuyen("SANPHAM_SUA") ||
                CoQuyen("SANPHAM_XOA");

            btnKhachHang.Visible =
                CoQuyen("KHACHHANG_XEM");

            btnThanhToan.Visible =
                CoQuyen("HOADON_TAO");

            btnNhanVien.Visible =
                CoQuyen("NHANVIEN_XEM");

            btnQuanLyKhoHang.Visible =
                CoQuyen("KHO_XEM");

            btnNhapHang.Visible =
                CoQuyen("NHAPHANG_XEM");

            btnXuatKho.Visible =
                CoQuyen("XUATKHO_XEM");

            btnHoaDon.Visible =
                CoQuyen("HOADON_XEM");

            btnThongKe.Visible =
                CoQuyen("BAOCAO_XEM");

            btnQuanTriNguoiDung.Visible =
                CoQuyen("TAIKHOAN_QUANLY") ||
                CoQuyen("PHANQUYEN_QUANLY");
        }

    }
}
