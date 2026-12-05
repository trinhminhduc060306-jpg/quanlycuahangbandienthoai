using QLCHDienThoai.BUS;
using QLCHDienThoai.BUS.Interfaces;
using QLCHDienThoai.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLCHDienThoai.GUI
{
    public partial class FrmThanhToan : Form
    {
        private readonly HoaDonBUS bus = new HoaDonBUS();

        private IHoaDonService hoaDonBUS = new HoaDonBUS();
        private bool daXacNhanChuyenKhoan = false;
        private decimal soTienDaXacNhanChuyenKhoan = 0;
        private List<ChiTietHoaDonDTO> danhSachChiTiet =
            new List<ChiTietHoaDonDTO>();

        public FrmThanhToan()
        {
            InitializeComponent();
            DashboardTheme.Apply(this);
            TaoGiaoDienCanDoi();
            Load += FrmThanhToan_Load;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
            cboPhuongThuc.Items.Clear();
            cboPhuongThuc.Items.Add("Tiền mặt");
            cboPhuongThuc.Items.Add("Chuyển khoản");

            cboPhuongThuc.SelectedIndex = 0;

            cboPhuongThuc.SelectedIndexChanged +=
                cboPhuongThuc_SelectedIndexChanged;
            KiemTraThanhToanTienMat();
        }

        private void TaoGiaoDienCanDoi()
        {
            BackColor = Color.FromArgb(244, 246, 249);

            Panel viewport = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = BackColor
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = BackColor,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(24, 16, 24, 16)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));

            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Margin = new Padding(0, 0, 0, 6);
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(lblTieuDe, 0, 0);

            TableLayoutPanel thongTin = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 4,
                RowCount = 2,
                Padding = new Padding(12),
                Margin = new Padding(0, 4, 0, 8)
            };
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            AddControl(thongTin, lblMaHD, 0, 0);
            AddControl(thongTin, txtMaHD, 1, 0);
            AddControl(thongTin, lblNhanVien, 2, 0);
            AddControl(thongTin, cboNhanVien, 3, 0);
            AddControl(thongTin, lblKhachHang, 0, 1);
            AddControl(thongTin, cboKhachHang, 1, 1);
            thongTin.SetColumnSpan(cboKhachHang, 3);
            layout.Controls.Add(thongTin, 0, 1);

            TableLayoutPanel sanPham = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 7,
                RowCount = 1,
                Padding = new Padding(12),
                Margin = new Padding(0, 4, 0, 8)
            };
            float[] tiLeCotSanPham = { 14F, 31F, 9F, 9F, 9F, 12F, 16F };
            foreach (float tiLe in tiLeCotSanPham)
            {
                sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, tiLe));
            }
            sanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            AddControl(sanPham, lblSanPham, 0, 0);
            AddControl(sanPham, cboSanPham, 1, 0);
            AddControl(sanPham, lblSoLuong, 2, 0);
            AddControl(sanPham, numSoLuong, 3, 0);
            AddControl(sanPham, lblDonGia, 4, 0);
            AddControl(sanPham, txtDonGia, 5, 0);
            AddControl(sanPham, btnThem, 6, 0);
            btnThem.BackColor = Color.FromArgb(40, 100, 180);
            btnThem.ForeColor = Color.White;
            layout.Controls.Add(sanPham, 0, 2);

            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Margin = new Padding(0, 0, 0, 8);
            layout.Controls.Add(dgvChiTiet, 0, 3);

            TableLayoutPanel footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(12),
                Margin = new Padding(0, 4, 0, 0)
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel phuongThuc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0)
            };
            phuongThuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            phuongThuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            phuongThuc.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            phuongThuc.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            AddControl(phuongThuc, lblPhuongThuc, 0, 0);
            phuongThuc.SetColumnSpan(lblPhuongThuc, 2);
            AddControl(phuongThuc, cboPhuongThuc, 0, 1);
            AddControl(phuongThuc, btnXoa, 1, 1);
            btnXoa.Text = "Xóa";
            footer.Controls.Add(phuongThuc, 0, 0);

            TableLayoutPanel tongKet = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Margin = new Padding(8, 0, 8, 0)
            };
            tongKet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tongKet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            for (int i = 0; i < 3; i++)
            {
                tongKet.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            }
            AddControl(tongKet, lblTongTien, 0, 0);
            AddControl(tongKet, txtTongTien, 1, 0);
            AddControl(tongKet, lblGiamGia, 0, 1);
            AddControl(tongKet, txtGiamGia, 1, 1);
            AddControl(tongKet, lblThanhTien, 0, 2);
            AddControl(tongKet, txtThanhTien, 1, 2);
            foreach (Control control in tongKet.Controls)
            {
                control.Margin = new Padding(2);
            }
            footer.Controls.Add(tongKet, 1, 0);

            btnThanhToan.Dock = DockStyle.Fill;
            btnThanhToan.Margin = new Padding(8, 4, 0, 4);
            btnThanhToan.BackColor = Color.FromArgb(30, 150, 90);
            btnThanhToan.ForeColor = Color.White;
            footer.Controls.Add(btnThanhToan, 2, 0);
            layout.Controls.Add(footer, 0, 4);

            Controls.Clear();
            viewport.Controls.Add(layout);
            Controls.Add(viewport);
        }

        private static void AddControl(
            TableLayoutPanel parent,
            Control control,
            int column,
            int row)
        {
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(6);

            if (control is Label label)
            {
                label.TextAlign = ContentAlignment.MiddleLeft;
            }

            parent.Controls.Add(control, column, row);
        }

        private Form formCon = null;

        private decimal tienKhachDua = 0;
        private decimal tienThua = 0;

        private string phuongThucThanhToan = "Tiền mặt";

        private void FrmThanhToan_Load(object sender, EventArgs e)
        {
            try
            {
                cboKhachHang.DataSource = bus.GetKhachHang();
                cboKhachHang.DisplayMember = "HoTen";
                cboKhachHang.ValueMember = "MaKH";

                cboNhanVien.DataSource = bus.GetNhanVien();
                cboNhanVien.DisplayMember = "HoTen";
                cboNhanVien.ValueMember = "MaNV";

                cboSanPham.DataSource = bus.GetSanPham();
                cboSanPham.DisplayMember = "TenSP";
                cboSanPham.ValueMember = "MaSP";

                numSoLuong.Minimum = 1;
                numSoLuong.Maximum = 1000;
                numSoLuong.Value = 1;

                txtGiamGia.Text = "0";

                TaoMaHoaDon();
                TaoCotDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void TaoMaHoaDon()
        {
            txtMaHD.Text =
                "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private void TaoCotDataGridView()
        {
            dgvChiTiet.Columns.Clear();

            dgvChiTiet.Columns.Add("MaSP", "Mã sản phẩm");
            dgvChiTiet.Columns.Add("TenSP", "Tên sản phẩm");
            dgvChiTiet.Columns.Add("SoLuong", "Số lượng");
            dgvChiTiet.Columns.Add("DonGia", "Đơn giá");
            dgvChiTiet.Columns.Add("ThanhTien", "Thành tiền");

            dgvChiTiet.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void cboSanPham_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is DataRowView row)
            {
                txtDonGia.Text =
                    Convert.ToDecimal(row["GiaBan"]).ToString("N0");
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!(cboSanPham.SelectedItem is DataRowView row))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            string maSP = row["MaSP"].ToString();
            string tenSP = row["TenSP"].ToString();

            int soLuong = Convert.ToInt32(numSoLuong.Value);
            decimal donGia = Convert.ToDecimal(row["GiaBan"]);

            int tonKho = Convert.ToInt32(row["SoLuongTon"]);

            if (soLuong > tonKho)
            {
                MessageBox.Show("Số lượng vượt quá tồn kho!");
                return;
            }

            // Nếu sản phẩm đã có trong danh sách thì cộng số lượng
            ChiTietHoaDonDTO existing =
                danhSachChiTiet.Find(x => x.MaSP == maSP);

            if (existing != null)
            {
                if (existing.SoLuong + soLuong > tonKho)
                {
                    MessageBox.Show("Số lượng vượt quá tồn kho!");
                    return;
                }

                existing.SoLuong += soLuong;
                existing.ThanhTien =
                    existing.SoLuong * existing.DonGia;
            }
            else
            {
                ChiTietHoaDonDTO ct =
                    new ChiTietHoaDonDTO(
                        txtMaHD.Text,
                        maSP,
                        soLuong,
                        donGia);

                danhSachChiTiet.Add(ct);
            }

            HienThiChiTiet();
            TinhTien();
        }

        private void HienThiChiTiet()
        {
            dgvChiTiet.Rows.Clear();

            foreach (ChiTietHoaDonDTO ct in danhSachChiTiet)
            {
                DataRowView row =
                    cboSanPham.SelectedItem as DataRowView;

                string tenSP = ct.MaSP;

                if (row != null &&
                    row["MaSP"].ToString() == ct.MaSP)
                {
                    tenSP = row["TenSP"].ToString();
                }

                dgvChiTiet.Rows.Add(
                    ct.MaSP,
                    tenSP,
                    ct.SoLuong,
                    ct.DonGia.ToString("N0"),
                    ct.ThanhTien.ToString("N0"));
            }
        }

        private void TinhTien()
        {
            decimal tongTien = 0;

            foreach (ChiTietHoaDonDTO ct in danhSachChiTiet)
            {
                tongTien += ct.ThanhTien;
            }

            decimal giamGia = 0;

            decimal.TryParse(
                txtGiamGia.Text,
                out giamGia);

            if (giamGia < 0)
                giamGia = 0;

            if (giamGia > tongTien)
                giamGia = tongTien;

            txtTongTien.Text = tongTien.ToString("N0");
            txtThanhTien.Text =
                (tongTien - giamGia).ToString("N0");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
                return;

            string maSP =
                dgvChiTiet.CurrentRow.Cells["MaSP"].Value.ToString();

            danhSachChiTiet.RemoveAll(x => x.MaSP == maSP);

            HienThiChiTiet();
            TinhTien();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (danhSachChiTiet.Count == 0)
                {
                    MessageBox.Show("Hóa đơn chưa có sản phẩm!");
                    return;
                }
                if (cboPhuongThuc.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn phương thức thanh toán!");
                    return;
                }

                string phuongThuc = cboPhuongThuc.SelectedItem.ToString();
                decimal thanhTienHienTai = 0;
                decimal.TryParse(txtThanhTien.Text, out thanhTienHienTai);

                if (phuongThuc == "Chuyển khoản" &&
                    (!daXacNhanChuyenKhoan ||
                     soTienDaXacNhanChuyenKhoan != thanhTienHienTai))
                {
                    daXacNhanChuyenKhoan = false;
                    soTienDaXacNhanChuyenKhoan = 0;
                    MessageBox.Show("Vui lòng xác nhận chuyển khoản đúng số tiền hiện tại trước khi lưu hóa đơn!");
                    return;
                }

                decimal tongTien =
                    Convert.ToDecimal(txtTongTien.Text.Replace(",", ""));

                decimal giamGia = 0;

                decimal.TryParse(
                    txtGiamGia.Text,
                    out giamGia);

                HoaDonDTO hoaDon = new HoaDonDTO
                {
                    MaHD = txtMaHD.Text,
                    MaKH = cboKhachHang.SelectedValue.ToString(),
                    MaNV = cboNhanVien.SelectedValue.ToString(),
                    NgayLap = DateTime.Now,
                    TongTien = tongTien,
                    GiamGia = giamGia,
                    ThanhTien = tongTien - giamGia,
                    TrangThai = "Đã thanh toán",
                    PhuongThucThanhToan = cboPhuongThuc.SelectedItem.ToString()
                };

                bool result =
                    bus.ThanhToan(hoaDon, danhSachChiTiet);

                if (result)
                {
                    MessageBox.Show(
                        "Thanh toán thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    daXacNhanChuyenKhoan = false;
                    soTienDaXacNhanChuyenKhoan = 0;

                    danhSachChiTiet.Clear();

                    HienThiChiTiet();
                    TinhTien();

                    TaoMaHoaDon();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Thanh toán thất bại: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void MoFormCon(Form form)
        {
            if (formCon != null)
            {
                formCon.Close();
                formCon.Dispose();
            }

            formCon = form;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;


            form.Show();
        }
        private void cboPhuongThuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhuongThuc.SelectedItem == null)
                return;

            phuongThucThanhToan = cboPhuongThuc.SelectedItem.ToString();

            decimal thanhTien = 0;
            decimal.TryParse(txtThanhTien.Text, out thanhTien);

            if (phuongThucThanhToan == "Chuyển khoản")
            {
                using (FrmQRChuyenKhoan frm = new FrmQRChuyenKhoan(thanhTien))
                {
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.ShowDialog(this);
                    daXacNhanChuyenKhoan = frm.DaXacNhanThanhToan;
                    soTienDaXacNhanChuyenKhoan = daXacNhanChuyenKhoan
                        ? thanhTien
                        : 0;
                }
            }
            else if (phuongThucThanhToan == "Tiền mặt")
            {
                daXacNhanChuyenKhoan = false;
                soTienDaXacNhanChuyenKhoan = 0;
                using (FrmTinhTienThua frm = new FrmTinhTienThua(thanhTien))
                {
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.ShowDialog(this);
                }
            }
        }
        private bool KiemTraThanhToanTienMat()
        {
            if (formCon is FrmTinhTienThua formTienMat)
            {
                if (formTienMat.TienKhachDua < formTienMat.ThanhTien)
                {
                    MessageBox.Show("Tiền khách đưa chưa đủ!");
                    return false;
                }

                tienKhachDua = formTienMat.TienKhachDua;
                tienThua = formTienMat.TienThua;

                return true;
            }

            return false;
        }
    }
}