
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLCHDienThoai.BUS;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.GUI
{
    public partial class FrmNhapHang : Form
    {
        private readonly PhieuNhapBUS bus = new PhieuNhapBUS();

        private readonly List<ChiTietPhieuNhapDTO> danhSachChiTiet =
            new List<ChiTietPhieuNhapDTO>();

        public FrmNhapHang()
        {
            InitializeComponent();
            DashboardTheme.Apply(this);
            TaoGiaoDienCanDoi();
            LoadComboBox();
            TaoMaPhieuNhap();
            dtpNgayNhap.Value = DateTime.Now;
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
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));

            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Margin = new Padding(0, 0, 0, 6);
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(lblTieuDe, 0, 0);

            TableLayoutPanel thongTin = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 4,
                RowCount = 3,
                Padding = new Padding(12),
                Margin = new Padding(0, 4, 0, 8)
            };
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            AddControl(thongTin, lblMaPN, 0, 0);
            AddControl(thongTin, txtMaPN, 1, 0);
            AddControl(thongTin, lblNgayNhap, 2, 0);
            AddControl(thongTin, dtpNgayNhap, 3, 0);
            AddControl(thongTin, lblNCC, 0, 1);
            AddControl(thongTin, cboNhaCungCap, 1, 1);
            AddControl(thongTin, lblNV, 2, 1);
            AddControl(thongTin, cboNhanVien, 3, 1);
            AddControl(thongTin, lblGhiChu, 0, 2);
            AddControl(thongTin, txtGhiChu, 1, 2);
            thongTin.SetColumnSpan(txtGhiChu, 3);
            txtGhiChu.Height = 52;
            layout.Controls.Add(thongTin, 0, 1);

            TableLayoutPanel sanPham = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 6,
                RowCount = 2,
                Padding = new Padding(12),
                Margin = new Padding(0, 4, 0, 8)
            };
            float[] tiLeCotSanPham = { 13F, 34F, 11F, 12F, 10F, 20F };
            foreach (float tiLe in tiLeCotSanPham)
            {
                sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, tiLe));
            }
            sanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            sanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            AddControl(sanPham, lblSanPham, 0, 0);
            AddControl(sanPham, cboSanPham, 1, 0);
            AddControl(sanPham, lblSoLuong, 2, 0);
            AddControl(sanPham, txtSoLuong, 3, 0);
            AddControl(sanPham, lblDonGia, 4, 0);
            AddControl(sanPham, txtDonGia, 5, 0);

            FlowLayoutPanel thaoTacSanPham = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 2, 4, 2),
                Margin = new Padding(0)
            };
            btnXoaSP.Size = new Size(130, 34);
            btnThemSP.Size = new Size(140, 34);
            btnThemSP.BackColor = Color.FromArgb(40, 100, 180);
            btnThemSP.ForeColor = Color.White;
            thaoTacSanPham.Controls.Add(btnXoaSP);
            thaoTacSanPham.Controls.Add(btnThemSP);
            sanPham.Controls.Add(thaoTacSanPham, 0, 1);
            sanPham.SetColumnSpan(thaoTacSanPham, 6);
            layout.Controls.Add(sanPham, 0, 2);

            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Margin = new Padding(0, 0, 0, 8);
            layout.Controls.Add(dgvChiTiet, 0, 3);

            TableLayoutPanel footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(12),
                Margin = new Padding(0, 4, 0, 0)
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            AddControl(footer, lblTongTien, 0, 0);
            AddControl(footer, txtTongTien, 1, 0);
            AddControl(footer, btnLuu, 2, 0);
            AddControl(footer, btnLamMoi, 3, 0);
            btnLuu.BackColor = Color.FromArgb(30, 150, 90);
            btnLuu.ForeColor = Color.White;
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
            control.Margin = new Padding(4);

            if (control is Label label)
            {
                label.TextAlign = ContentAlignment.MiddleLeft;
            }

            parent.Controls.Add(control, column, row);
        }

        private void LoadComboBox()
        {
            try
            {
                cboNhaCungCap.DataSource = bus.GetNhaCungCap();
                cboNhaCungCap.DisplayMember = "TenNCC";
                cboNhaCungCap.ValueMember = "MaNCC";

                cboNhanVien.DataSource = bus.GetNhanVien();
                cboNhanVien.DisplayMember = "HoTen";
                cboNhanVien.ValueMember = "MaNV";

                cboSanPham.DataSource = bus.GetSanPham();
                cboSanPham.DisplayMember = "TenSP";
                cboSanPham.ValueMember = "MaSP";

                cboSanPham.SelectedIndexChanged +=
                    cboSanPham_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void TaoMaPhieuNhap()
        {
            txtMaPN.Text = "PN" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private void cboSanPham_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is DataRowView row)
            {
                decimal giaNhap = Convert.ToDecimal(row["GiaNhap"]);
                txtDonGia.Text = giaNhap.ToString("0.##");
            }
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) ||
                soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0!");
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia) ||
                donGia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!");
                return;
            }

            string maSP = cboSanPham.SelectedValue.ToString();

            ChiTietPhieuNhapDTO chiTiet =
                danhSachChiTiet.Find(x => x.MaSP == maSP);

            if (chiTiet != null)
            {
                chiTiet.SoLuong += soLuong;
                chiTiet.DonGia = donGia;
            }
            else
            {
                danhSachChiTiet.Add(new ChiTietPhieuNhapDTO
                {
                    MaPN = txtMaPN.Text.Trim(),
                    MaSP = maSP,
                    SoLuong = soLuong,
                    DonGia = donGia
                });
            }

            HienThiChiTiet();
            TinhTongTien();

            txtSoLuong.Clear();
            txtSoLuong.Focus();
        }

        private void HienThiChiTiet()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("MaSP");
            dt.Columns.Add("TenSP");
            dt.Columns.Add("SoLuong", typeof(int));
            dt.Columns.Add("DonGia", typeof(decimal));
            dt.Columns.Add("ThanhTien", typeof(decimal));

            foreach (ChiTietPhieuNhapDTO ct in danhSachChiTiet)
            {
                string tenSP = ct.MaSP;

                DataTable dsSanPham = bus.GetSanPham();

                foreach (DataRow row in dsSanPham.Rows)
                {
                    if (row["MaSP"].ToString() == ct.MaSP)
                    {
                        tenSP = row["TenSP"].ToString();
                        break;
                    }
                }

                dt.Rows.Add(
                    ct.MaSP,
                    tenSP,
                    ct.SoLuong,
                    ct.DonGia,
                    ct.ThanhTien
                );
            }

            dgvChiTiet.DataSource = dt;
        }

        private void TinhTongTien()
        {
            decimal tongTien = 0;

            foreach (ChiTietPhieuNhapDTO ct in danhSachChiTiet)
            {
                tongTien += ct.ThanhTien;
            }

            txtTongTien.Text = tongTien.ToString("N0");
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            string maSP =
                dgvChiTiet.CurrentRow.Cells["MaSP"].Value.ToString();

            danhSachChiTiet.RemoveAll(x => x.MaSP == maSP);

            HienThiChiTiet();
            TinhTongTien();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            danhSachChiTiet.Clear();

            HienThiChiTiet();
            TinhTongTien();

            TaoMaPhieuNhap();

            dtpNgayNhap.Value = DateTime.Now;
            txtGhiChu.Clear();
            txtSoLuong.Clear();
            txtDonGia.Clear();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboNhaCungCap.SelectedValue == null ||
                cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp và nhân viên!");
                return;
            }

            if (danhSachChiTiet.Count == 0)
            {
                MessageBox.Show("Phiếu nhập chưa có sản phẩm!");
                return;
            }

            try
            {
                PhieuNhapDTO pn = new PhieuNhapDTO
                {
                    MaPN = txtMaPN.Text.Trim(),
                    MaNCC = cboNhaCungCap.SelectedValue.ToString(),
                    MaNV = cboNhanVien.SelectedValue.ToString(),
                    NgayNhap = dtpNgayNhap.Value,
                    GhiChu = txtGhiChu.Text.Trim()
                };

                bool result = bus.Insert(pn, danhSachChiTiet);

                if (result)
                {
                    MessageBox.Show("Lưu phiếu nhập thành công!");

                    btnLamMoi_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Lưu phiếu nhập thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu phiếu nhập: " + ex.Message);
            }
        }
    }
}
