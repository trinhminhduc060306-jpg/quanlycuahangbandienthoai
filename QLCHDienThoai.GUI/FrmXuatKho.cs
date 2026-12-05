
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLCHDienThoai.BUS;

namespace QLCHDienThoai.GUI
{
    public partial class FrmXuatKho : Form
    {
        private readonly PhieuXuatBUS phieuXuatBUS = new PhieuXuatBUS();
        private readonly HoaDonBUS hoaDonBUS = new HoaDonBUS();

        public FrmXuatKho()
        {
            InitializeComponent();
        }

        private void FrmXuatKho_Load(object sender, EventArgs e)
        {
            CauHinhGrid();
            LoadNhanVien();
            LoadDanhSach();
        }

        private void CauHinhGrid()
        {
            dgvPhieuXuat.AutoGenerateColumns = true;
            dgvPhieuXuat.ReadOnly = true;
            dgvPhieuXuat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuXuat.MultiSelect = false;
            dgvPhieuXuat.AllowUserToAddRows = false;
            dgvPhieuXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvChiTiet.AutoGenerateColumns = true;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadNhanVien()
        {
            try
            {
                DataTable dt = hoaDonBUS.GetNhanVien();

                if (dt == null || !dt.Columns.Contains("MaNV"))
                {
                    MessageBox.Show("Khong tim thay cot MaNV trong danh sach nhan vien.");
                    return;
                }

                cboNhanVien.DataSource = dt;
                cboNhanVien.ValueMember = "MaNV";

                if (dt.Columns.Contains("HoTen"))
                    cboNhanVien.DisplayMember = "HoTen";
                else
                    cboNhanVien.DisplayMember = "MaNV";

                if (dt.Rows.Count > 0)
                    cboNhanVien.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tai danh sach nhan vien: " + ex.Message);
            }
        }

        private void LoadDanhSach()
        {
            try
            {
                DataTable dt = phieuXuatBUS.LayDanhSach();
                dgvPhieuXuat.DataSource = dt;

                DoiTenCot(dgvPhieuXuat, "MaPX", "Ma phieu xuat");
                DoiTenCot(dgvPhieuXuat, "MaHD", "Ma hoa don");
                DoiTenCot(dgvPhieuXuat, "TenKhachHang", "Khach hang");
                DoiTenCot(dgvPhieuXuat, "MaNV", "Ma nhan vien");
                DoiTenCot(dgvPhieuXuat, "TenNhanVienXuat", "Nhan vien xuat");
                DoiTenCot(dgvPhieuXuat, "NgayXuat", "Ngay tao phieu");
                DoiTenCot(dgvPhieuXuat, "TongTien", "Tong tien");
                DoiTenCot(dgvPhieuXuat, "GhiChu", "Ghi chu");
                DoiTenCot(dgvPhieuXuat, "TrangThaiXuat", "Trang thai");

                if (dgvPhieuXuat.Columns.Contains("TongTien"))
                    dgvPhieuXuat.Columns["TongTien"].DefaultCellStyle.Format = "N0";

                if (dgvPhieuXuat.Columns.Contains("NgayXuat"))
                    dgvPhieuXuat.Columns["NgayXuat"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                if (dgvPhieuXuat.Rows.Count > 0)
                {
                    dgvPhieuXuat.ClearSelection();
                    dgvPhieuXuat.Rows[0].Selected = true;
                    dgvPhieuXuat.CurrentCell = dgvPhieuXuat.Rows[0].Cells[0];
                    HienThiChiTiet();
                }
                else
                {
                    dgvChiTiet.DataSource = null;
                    CapNhatTrangThaiNut();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tai danh sach phieu xuat: " + ex.Message);
            }
        }

        private void DoiTenCot(DataGridView grid, string tenCot, string tenHienThi)
        {
            if (grid.Columns.Contains(tenCot))
                grid.Columns[tenCot].HeaderText = tenHienThi;
        }

        private string LayGiaTri(DataGridViewRow row, string tenCot)
        {
            if (row == null || !row.DataGridView.Columns.Contains(tenCot))
                return "";

            object value = row.Cells[tenCot].Value;
            return value == null || value == DBNull.Value ? "" : value.ToString();
        }

        private string LayMaPXDangChon()
        {
            if (dgvPhieuXuat.CurrentRow == null)
                return "";

            return LayGiaTri(dgvPhieuXuat.CurrentRow, "MaPX");
        }

        private string LayTrangThaiDangChon()
        {
            if (dgvPhieuXuat.CurrentRow == null)
                return "";

            return LayGiaTri(dgvPhieuXuat.CurrentRow, "TrangThaiXuat");
        }

        private void HienThiChiTiet()
        {
            string maPX = LayMaPXDangChon();

            if (string.IsNullOrWhiteSpace(maPX))
            {
                dgvChiTiet.DataSource = null;
                CapNhatTrangThaiNut();
                return;
            }

            try
            {
                DataTable dt = phieuXuatBUS.LayChiTiet(maPX);
                dgvChiTiet.DataSource = dt;

                DoiTenCot(dgvChiTiet, "MaSP", "Ma san pham");
                DoiTenCot(dgvChiTiet, "TenSP", "Ten san pham");
                DoiTenCot(dgvChiTiet, "SoLuong", "So luong");
                DoiTenCot(dgvChiTiet, "DonGia", "Don gia");
                DoiTenCot(dgvChiTiet, "ThanhTien", "Thanh tien");

                if (dgvChiTiet.Columns.Contains("DonGia"))
                    dgvChiTiet.Columns["DonGia"].DefaultCellStyle.Format = "N0";

                if (dgvChiTiet.Columns.Contains("ThanhTien"))
                    dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tai chi tiet phieu xuat: " + ex.Message);
            }

            CapNhatTrangThaiNut();
        }

        private void CapNhatTrangThaiNut()
        {
            bool dangChoXuat = LayTrangThaiDangChon()
                .Equals("Cho xuat", StringComparison.OrdinalIgnoreCase);

            btnXacNhan.Enabled = dangChoXuat;
            btnHuy.Enabled = dangChoXuat;
        }

        private void dgvPhieuXuat_SelectionChanged(object sender, EventArgs e)
        {
            HienThiChiTiet();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadDanhSach();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (!(dgvPhieuXuat.DataSource is DataTable dt))
                return;

            string tuKhoa = txtTimKiem.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(tuKhoa))
            {
                dt.DefaultView.RowFilter = "";
            }
            else
            {
                string filter = "";

                string[] cotTimKiem =
                {
                    "MaPX",
                    "MaHD",
                    "TenKhachHang",
                    "TrangThaiXuat"
                };

                foreach (string cot in cotTimKiem)
                {
                    if (!dt.Columns.Contains(cot))
                        continue;

                    if (filter != "")
                        filter += " OR ";

                    filter += "[" + cot + "] LIKE '%" + tuKhoa + "%'";
                }

                dt.DefaultView.RowFilter = filter;
            }

            if (dgvPhieuXuat.Rows.Count > 0)
            {
                dgvPhieuXuat.ClearSelection();
                dgvPhieuXuat.Rows[0].Selected = true;
                dgvPhieuXuat.CurrentCell = dgvPhieuXuat.Rows[0].Cells[0];
                HienThiChiTiet();
            }
            else
            {
                dgvChiTiet.DataSource = null;
                CapNhatTrangThaiNut();
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string maPX = LayMaPXDangChon();

            if (string.IsNullOrWhiteSpace(maPX))
            {
                MessageBox.Show("Vui long chon phieu xuat.");
                return;
            }

            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui long chon nhan vien xuat kho.");
                return;
            }

            string maNV = cboNhanVien.SelectedValue.ToString();

            DialogResult result = MessageBox.Show(
                "Xac nhan xuat kho cho phieu " + maPX + "?",
                "Xac nhan xuat kho",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                bool thanhCong = phieuXuatBUS.XacNhan(maPX, maNV);

                if (thanhCong)
                {
                    MessageBox.Show("Xac nhan xuat kho thanh cong.");
                    LoadDanhSach();
                }
                else
                {
                    MessageBox.Show("Khong the xac nhan phieu xuat. Vui long kiem tra trang thai va so luong ton.");
                    LoadDanhSach();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi xac nhan xuat kho: " + ex.Message);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            string maPX = LayMaPXDangChon();

            if (string.IsNullOrWhiteSpace(maPX))
            {
                MessageBox.Show("Vui long chon phieu xuat.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Ban co chac chan muon huy phieu " + maPX + "?",
                "Huy phieu xuat",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                bool thanhCong = phieuXuatBUS.Huy(maPX);

                if (thanhCong)
                {
                    MessageBox.Show("Huy phieu xuat thanh cong.");
                    LoadDanhSach();
                }
                else
                {
                    MessageBox.Show("Khong the huy phieu xuat nay.");
                    LoadDanhSach();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi huy phieu xuat: " + ex.Message);
            }
        }
    }
}
