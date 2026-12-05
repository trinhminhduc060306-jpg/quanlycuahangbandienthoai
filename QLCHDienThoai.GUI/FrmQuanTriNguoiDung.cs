
using System;
using System.Windows.Forms;
using QLCHDienThoai.BUS;

namespace QLCHDienThoai.GUI
{
    public partial class FrmQuanTriNguoiDung : Form
    {
        private readonly TaiKhoanQuanTriBUS bus = new TaiKhoanQuanTriBUS();
        private int maTKDangChon = 0;

        public FrmQuanTriNguoiDung()
        {
            InitializeComponent();
            DashboardTheme.Apply(this);

            cboVaiTro.Items.Add("NhanVien");
            cboVaiTro.Items.Add("QuanLy");
            cboVaiTro.Items.Add("NhanVienKho");
            cboTrangThai.Items.Add("Hoat dong");
            cboTrangThai.Items.Add("Khoa");

            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnKhoa.Click += btnKhoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            LoadDanhSachTaiKhoan();
        }

        private void LoadDanhSachTaiKhoan()
        {
            try
            {
                dgvTaiKhoan.DataSource = null;
                dgvTaiKhoan.DataSource = bus.LayDanhSach();

                dgvTaiKhoan.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvTaiKhoan.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvTaiKhoan.MultiSelect = false;
                dgvTaiKhoan.ReadOnly = true;
                dgvTaiKhoan.AllowUserToAddRows = false;
                dgvTaiKhoan.AllowUserToDeleteRows = false;
                dgvTaiKhoan.RowHeadersVisible = false;

                if (dgvTaiKhoan.Columns["MaTK"] != null)
                    dgvTaiKhoan.Columns["MaTK"].HeaderText = "Ma tai khoan";

                if (dgvTaiKhoan.Columns["TenDangNhap"] != null)
                    dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Ten dang nhap";

                if (dgvTaiKhoan.Columns["MaNV"] != null)
                    dgvTaiKhoan.Columns["MaNV"].HeaderText = "Ma nhan vien";

                if (dgvTaiKhoan.Columns["VaiTro"] != null)
                    dgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai tro";

                if (dgvTaiKhoan.Columns["TrangThai"] != null)
                {
                    dgvTaiKhoan.Columns["TrangThai"].HeaderText = "Trang thai";
                    dgvTaiKhoan.Columns["TrangThai"].Visible = false;
                }

                if (dgvTaiKhoan.Columns["MatKhauHash"] != null)
                    dgvTaiKhoan.Columns["MatKhauHash"].Visible = false;

                dgvTaiKhoan.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Loi tai danh sach tai khoan: " + ex.Message,
                    "Loi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];

            maTKDangChon = Convert.ToInt32(row.Cells["MaTK"].Value);

            txtTenDangNhap.Text =
                row.Cells["TenDangNhap"].Value.ToString();

            txtMaNV.Text =
                row.Cells["MaNV"].Value == DBNull.Value
                ? ""
                : row.Cells["MaNV"].Value.ToString();

            cboVaiTro.Text = row.Cells["VaiTro"].Value.ToString();

            bool trangThai =
                Convert.ToBoolean(row.Cells["TrangThai"].Value);

            cboTrangThai.Text = trangThai
                ? "Hoat dong"
                : "Khoa";

            txtTenDangNhap.Enabled = false;
            txtMatKhau.Enabled = false;

            if (cboVaiTro.Text == "Admin")
            {
                btnSua.Enabled = false;
                btnKhoa.Enabled = false;
            }
            else
            {
                btnSua.Enabled = true;
                btnKhoa.Enabled = true;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) ||
                    string.IsNullOrWhiteSpace(txtMatKhau.Text))
                {
                    MessageBox.Show("Vui long nhap ten dang nhap va mat khau!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(cboVaiTro.Text))
                {
                    MessageBox.Show("Vui long chon vai tro!");
                    return;
                }

                bool ketQua = bus.Them(
                    txtTenDangNhap.Text,
                    txtMatKhau.Text,
                    txtMaNV.Text,
                    cboVaiTro.Text
                );

                if (ketQua)
                {
                    MessageBox.Show("Them tai khoan thanh cong!");

                    LoadDanhSachTaiKhoan();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Them tai khoan that bai!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Thong bao",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (maTKDangChon == 0)
                {
                    MessageBox.Show("Vui long chon tai khoan!");
                    return;
                }

                if (cboVaiTro.Text == "Admin")
                {
                    MessageBox.Show("Khong the sua tai khoan Admin!");
                    return;
                }

                bool ketQua = bus.Sua(
                    maTKDangChon,
                    txtMaNV.Text,
                    cboVaiTro.Text
                );

                if (ketQua)
                {
                    MessageBox.Show("Cap nhat tai khoan thanh cong!");

                    LoadDanhSachTaiKhoan();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Cap nhat tai khoan that bai!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Thong bao",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnKhoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (maTKDangChon == 0)
                {
                    MessageBox.Show("Vui long chon tai khoan!");
                    return;
                }

                if (cboVaiTro.Text == "Admin")
                {
                    MessageBox.Show("Khong the khoa tai khoan Admin!");
                    return;
                }

                bool trangThaiHienTai =
                    Convert.ToBoolean(
                        dgvTaiKhoan.CurrentRow.Cells["TrangThai"].Value
                    );

                bool trangThaiMoi = !trangThaiHienTai;

                DialogResult xacNhan = MessageBox.Show(
                    trangThaiMoi
                        ? "Ban muon mo khoa tai khoan?"
                        : "Ban muon khoa tai khoan?",
                    "Xac nhan",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes)
                    return;

                bool ketQua = bus.DoiTrangThai(
                    maTKDangChon,
                    trangThaiMoi
                );

                if (ketQua)
                {
                    MessageBox.Show(
                        trangThaiMoi
                            ? "Mo khoa tai khoan thanh cong!"
                            : "Khoa tai khoan thanh cong!"
                    );

                    LoadDanhSachTaiKhoan();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Thay doi trang thai that bai!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Thong bao",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            LoadDanhSachTaiKhoan();
        }

        private void LamMoi()
        {
            maTKDangChon = 0;

            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtMaNV.Clear();

            cboVaiTro.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;

            txtTenDangNhap.Enabled = true;
            txtMatKhau.Enabled = true;

            btnSua.Enabled = true;
            btnKhoa.Enabled = true;

            dgvTaiKhoan.ClearSelection();
        }
    }
}
