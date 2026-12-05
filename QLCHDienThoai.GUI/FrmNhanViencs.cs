using System;
using System.Windows.Forms;
using QLCHDienThoai.BUS;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.GUI
{
    public partial class FrmNhanVien : Form
    {
        private NhanVienBUS bus = new NhanVienBUS();

        public FrmNhanVien()
        {
            InitializeComponent();
            DashboardTheme.Apply(this);
        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {
            LoadDanhSachNhanVien();

            cboChucVu.Items.Clear();
            cboChucVu.Items.Add("Quản lý");
            cboChucVu.Items.Add("Nhân viên");
            cboChucVu.Items.Add("Thu ngân");

            cboChucVu.SelectedIndex = 0;

            chkTrangThai.Checked = true;
            dtpNgaySinh.Checked = false;
        }

        // Hiển thị danh sách nhân viên
        private void LoadDanhSachNhanVien()
        {
            try
            {
                dgvNhanVien.DataSource = bus.GetAll();

                dgvNhanVien.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvNhanVien.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvNhanVien.MultiSelect = false;
                dgvNhanVien.ReadOnly = true;
                dgvNhanVien.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách nhân viên: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Lấy dữ liệu từ các ô nhập
        private NhanVienDTO LayThongTinNhanVien()
        {
            return new NhanVienDTO
            {
                MaNV = txtMaNV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),

                NgaySinh = dtpNgaySinh.Checked
                    ? dtpNgaySinh.Value.Date
                    : (DateTime?)null,

                ChucVu = cboChucVu.Text,
                TrangThai = chkTrangThai.Checked
            };
        }

        // Kiểm tra dữ liệu
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!");
                txtMaNV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtHoTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!");
                txtSDT.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboChucVu.Text))
            {
                MessageBox.Show("Vui lòng chọn chức vụ!");
                cboChucVu.Focus();
                return false;
            }

            return true;
        }

        // Thêm nhân viên
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
                return;

            try
            {
                NhanVienDTO nv = LayThongTinNhanVien();

                if (bus.ThemNhanVien(nv))
                {
                    MessageBox.Show("Thêm nhân viên thành công!");

                    LoadDanhSachNhanVien();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Không thể thêm nhân viên!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm nhân viên: " + ex.Message);
            }
        }

        // Sửa nhân viên
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
                return;

            try
            {
                NhanVienDTO nv = LayThongTinNhanVien();

                if (bus.SuaNhanVien(nv))
                {
                    MessageBox.Show("Cập nhật nhân viên thành công!");

                    LoadDanhSachNhanVien();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên cần sửa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật nhân viên: " + ex.Message);
            }
        }

        // Xóa nhân viên
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (bus.XoaNhanVien(txtMaNV.Text.Trim()))
                    {
                        MessageBox.Show("Xóa nhân viên thành công!");

                        LoadDanhSachNhanVien();
                        LamMoi();
                    }
                    else
                    {
                        MessageBox.Show("Không thể xóa nhân viên!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi xóa nhân viên: " + ex.Message);
                }
            }
        }

        // Tìm kiếm nhân viên
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                dgvNhanVien.DataSource =
                    bus.TimKiemNhanVien(txtTimKiem.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // Làm mới dữ liệu
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            LoadDanhSachNhanVien();
        }

        private void LamMoi()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtTimKiem.Clear();

            dtpNgaySinh.Value = DateTime.Today;
            dtpNgaySinh.Checked = false;

            cboChucVu.SelectedIndex = 0;
            chkTrangThai.Checked = true;

            txtMaNV.Focus();
        }

        // Chọn nhân viên trên DataGridView
        private void dgvNhanVien_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvNhanVien.Rows[e.RowIndex];

            txtMaNV.Text =
                row.Cells["MaNV"].Value?.ToString();

            txtHoTen.Text =
                row.Cells["HoTen"].Value?.ToString();

            txtSDT.Text =
                row.Cells["SDT"].Value?.ToString();

            txtEmail.Text =
                row.Cells["Email"].Value?.ToString();

            txtDiaChi.Text =
                row.Cells["DiaChi"].Value?.ToString();

            cboChucVu.Text =
                row.Cells["ChucVu"].Value?.ToString();

            chkTrangThai.Checked =
                row.Cells["TrangThai"].Value != DBNull.Value &&
                Convert.ToBoolean(row.Cells["TrangThai"].Value);

            if (row.Cells["NgaySinh"].Value != DBNull.Value &&
                row.Cells["NgaySinh"].Value != null)
            {
                dtpNgaySinh.Value =
                    Convert.ToDateTime(row.Cells["NgaySinh"].Value);

                dtpNgaySinh.Checked = true;
            }
            else
            {
                dtpNgaySinh.Checked = false;
            }

            // Không cho sửa mã nhân viên khi đang cập nhật
            txtMaNV.Enabled = false;
        }
    }
}