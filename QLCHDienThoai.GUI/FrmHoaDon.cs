
using System;
using System.Data;
using System.Windows.Forms;
using QLCHDienThoai.BUS;

namespace QLCHDienThoai.GUI
{
    public partial class FrmHoaDon : Form
    {
        private readonly HoaDonBUS bus = new HoaDonBUS();
        private DataTable danhSachHoaDon;

        public FrmHoaDon()
        {
            InitializeComponent();
            DashboardTheme.Apply(this);

            Load += FrmHoaDon_Load;
            btnTimKiem.Click += btnTimKiem_Click;
            btnLamMoi.Click += btnLamMoi_Click;
        }

        private void FrmHoaDon_Load(object sender, EventArgs e)
        {
            TaiDanhSachHoaDon();
        }

        // Tải danh sách lịch sử hóa đơn
        private void TaiDanhSachHoaDon()
        {
            try
            {
                danhSachHoaDon = bus.GetDanhSachHoaDon();
                dgvHoaDon.DataSource = danhSachHoaDon;

                DoiTenCot("MaHD", "Mã hóa đơn");
                DoiTenCot("MaKH", "Mã khách hàng");
                DoiTenCot("TenKhachHang", "Tên khách hàng");
                DoiTenCot("MaNV", "Mã nhân viên");
                DoiTenCot("TenNhanVien", "Tên nhân viên");
                DoiTenCot("NgayLap", "Ngày lập");
                DoiTenCot("TongTien", "Tổng tiền");
                DoiTenCot("GiamGia", "Giảm giá");
                DoiTenCot("ThanhTien", "Thành tiền");
                DoiTenCot("PhuongThucThanhToan", "Phương thức thanh toán");
                DoiTenCot("TrangThai", "Trạng thái");

                if (dgvHoaDon.Columns.Contains("NgayLap"))
                    dgvHoaDon.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                if (dgvHoaDon.Columns.Contains("TongTien"))
                    dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";

                if (dgvHoaDon.Columns.Contains("GiamGia"))
                    dgvHoaDon.Columns["GiamGia"].DefaultCellStyle.Format = "N0";

                if (dgvHoaDon.Columns.Contains("ThanhTien"))
                    dgvHoaDon.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hóa đơn: " + ex.Message);
            }
        }

        private void DoiTenCot(string tenCot, string tieuDe)
        {
            if (dgvHoaDon.Columns.Contains(tenCot))
                dgvHoaDon.Columns[tenCot].HeaderText = tieuDe;
        }

        // Tìm theo mã hóa đơn hoặc tên khách hàng
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (danhSachHoaDon == null)
                return;

            try
            {
                string tuKhoa = txtTimKiem.Text.Trim()
                    .Replace("'", "''");

                string dieuKien = "";

                if (tuKhoa != "")
                {
                    string dkMaHD =
                        "MaHD LIKE '%" + tuKhoa + "%'";

                    string dkTenKH = "";

                    if (danhSachHoaDon.Columns.Contains("TenKhachHang"))
                        dkTenKH = "TenKhachHang LIKE '%" + tuKhoa + "%'";
                    else if (danhSachHoaDon.Columns.Contains("MaKH"))
                        dkTenKH = "MaKH LIKE '%" + tuKhoa + "%'";

                    dieuKien = dkMaHD;

                    if (dkTenKH != "")
                        dieuKien += " OR " + dkTenKH;
                }

                // Lọc theo khoảng ngày nếu được bật
                if (chkLocNgay.Checked)
                {
                    if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
                    {
                        MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!");
                        return;
                    }

                    string tuNgay = dtpTuNgay.Value.Date.ToString("MM/dd/yyyy");
                    string denNgay = dtpDenNgay.Value.Date.AddDays(1).ToString("MM/dd/yyyy");

                    string dkNgay =
                        "NgayLap >= #" + tuNgay +
                        "# AND NgayLap < #" + denNgay + "#";

                    if (dieuKien != "")
                        dieuKien = "(" + dieuKien + ") AND " + dkNgay;
                    else
                        dieuKien = dkNgay;
                }

                DataView view = danhSachHoaDon.DefaultView;
                view.RowFilter = dieuKien;

                dgvHoaDon.DataSource = view;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm hóa đơn: " + ex.Message);
            }
        }

        // Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            chkLocNgay.Checked = false;

            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Now;

            if (danhSachHoaDon != null)
                danhSachHoaDon.DefaultView.RowFilter = "";

            dgvHoaDon.DataSource = danhSachHoaDon;
        }
    }
}
