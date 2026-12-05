
using System;
using System.Data;
using System.Windows.Forms;
using QLCHDienThoai.BUS;

namespace QLCHDienThoai.GUI
{
    public partial class FrmKho : Form
    {
        private readonly PhieuNhapBUS bus = new PhieuNhapBUS();

        private DataTable danhSachSanPham;

        public FrmKho()
        {
            InitializeComponent();
            DashboardTheme.Apply(this);
            LoadDanhSachKho();
        }

        // Tải danh sách sản phẩm trong kho
        private void LoadDanhSachKho()
        {
            try
            {
                danhSachSanPham = bus.GetSanPham();

                dgvKho.DataSource = danhSachSanPham;

                DinhDangBang();
                CapNhatThongKe();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải dữ liệu kho: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Định dạng bảng sản phẩm
        private void DinhDangBang()
        {
            if (dgvKho.Columns.Count == 0)
                return;

            dgvKho.Columns["MaSP"].HeaderText = "Mã sản phẩm";
            dgvKho.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            dgvKho.Columns["GiaNhap"].HeaderText = "Giá nhập";
            dgvKho.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";

            dgvKho.Columns["MaSP"].FillWeight = 15;
            dgvKho.Columns["TenSP"].FillWeight = 40;
            dgvKho.Columns["GiaNhap"].FillWeight = 25;
            dgvKho.Columns["SoLuongTon"].FillWeight = 20;

            dgvKho.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
            dgvKho.Columns["SoLuongTon"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        // Cập nhật thống kê kho
        private void CapNhatThongKe()
        {
            if (danhSachSanPham == null)
                return;

            int tongLoaiSanPham = danhSachSanPham.Rows.Count;
            long tongSoLuong = 0;

            foreach (DataRow row in danhSachSanPham.Rows)
            {
                if (row["SoLuongTon"] != DBNull.Value)
                {
                    tongSoLuong += Convert.ToInt64(row["SoLuongTon"]);
                }
            }

            lblTongSanPham.Text =
                tongLoaiSanPham.ToString();

            lblTongSoLuong.Text =
                tongSoLuong.ToString("N0");
        }

        // Tìm kiếm sản phẩm theo mã hoặc tên
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (danhSachSanPham == null)
                return;

            string tuKhoa = txtTimKiem.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                danhSachSanPham.DefaultView.RowFilter = "";
            }
            else
            {
                tuKhoa = tuKhoa.Replace("'", "''");

                danhSachSanPham.DefaultView.RowFilter =
                    string.Format(
                        "MaSP LIKE '%{0}%' OR TenSP LIKE '%{0}%'",
                        tuKhoa);
            }

            dgvKho.DataSource = danhSachSanPham.DefaultView;
        }

        // Mở chức năng nhập hàng
        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            using (FrmNhapHang frm = new FrmNhapHang())
            {
                frm.ShowDialog(this);
            }

            // Tải lại số lượng tồn sau khi nhập hàng
            LoadDanhSachKho();
        }

        // Làm mới dữ liệu
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadDanhSachKho();
        }
    }
}
