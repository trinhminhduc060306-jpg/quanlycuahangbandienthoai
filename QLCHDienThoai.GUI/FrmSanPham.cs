using QLCHDienThoai.BUS;
using QLCHDienThoai.DTO;
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QLCHDienThoai.GUI
{
    public partial class FrmSanPham : Form
    {
        private SanPhamBUS bus = new SanPhamBUS();
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QLCHDienThoai;
              Integrated Security=True";

        public FrmSanPham()
        {
            InitializeComponent();
            LoadComboBoxHang();

            // Cấu hình form để nhúng vào panel
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.Margin = new Padding(0);
            this.Padding = new Padding(0);

            try
            {
                
                CauHinhDataGridView();
                LoadLoaiSanPham(); // Nạp danh sách loại vào ComboBox
                LoadData();        // Nạp danh sách sản phẩm
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi");
            }
        }

        // Cấu hình các cột cơ bản
        private void CauHinhDataGridView()
        {
            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.Columns.Clear();

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaSP",
                HeaderText = "Mã SP",
                DataPropertyName = "MaSP"
            });

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenSP",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = "TenSP"
            });

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Model",
                HeaderText = "Model",
                DataPropertyName = "Model"
            });

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RAM",
                HeaderText = "RAM",
                DataPropertyName = "RAM"
            });

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BoNhoTrong",
                HeaderText = "Bộ nhớ trong",
                DataPropertyName = "BoNhoTrong"
            });

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GiaBan",
                HeaderText = "Giá bán",
                DataPropertyName = "GiaBan"
            });
        }

        // Tải danh sách
        private void LoadData()
        {
            dgvSanPham.DataSource = bus.GetAll();
        }

        // Click vào sản phẩm để xem đầy đủ thông tin
        private void dgvSanPham_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string maSP = dgvSanPham.Rows[e.RowIndex]
                .Cells["MaSP"].Value.ToString();

            SanPhamDTO sp = bus.GetById(maSP);

            if (sp == null)
                return;

            txtMaSP.Text = sp.MaSP;
            txtTenSP.Text = sp.TenSP;
            txtModel.Text = sp.Model;

            cboMaLoai.SelectedValue = sp.MaLoai;
            cboMaHang.SelectedValue = sp.MaHang;

            cboRAM.Text = sp.RAM;
            cboBoNhoTrong.Text = sp.BoNhoTrong;
            txtManHinh.Text = sp.ManHinh;
            txtDoPhanGiai.Text = sp.DoPhanGiai;
            txtCPU.Text = sp.CPU;
            txtCamera.Text = sp.Camera;
            txtDungLuongPin.Text = sp.DungLuongPin;
            cboHeDieuHanh.Text = sp.HeDieuHanh;
            txtMauSac.Text = sp.MauSac;
            txtMoTa.Text = sp.MoTa;

            txtGiaNhap.Text = sp.GiaNhap.ToString();
            txtGiaBan.Text = sp.GiaBan.ToString();
            txtSoLuongTon.Text = sp.SoLuongTon.ToString();
        }
        // Tải danh sách loại sản phẩm vào ComboBox
        private void LoadLoaiSanPham()
        {
            DataTable dt = bus.GetAllLoaiSanPham();

            cboMaLoai.DataSource = dt;
            cboMaLoai.DisplayMember = "TenLoai";
            cboMaLoai.ValueMember = "MaLoai";

            cboMaLoai.SelectedIndex = -1;
        }
        // Thêm sản phẩm
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra validation
            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!", "Lỗi");
                return;
            }

            if (cboMaLoai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm!", "Lỗi");
                return;
            }

            if (cboMaHang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn hãng sản xuất!", "Lỗi");
                return;
            }

            SanPhamDTO sp = LayThongTinTuForm();

            // Mã SP được tạo tự động
            sp.MaSP = TaoMaSP();

            if (bus.Insert(sp))
            {
                MessageBox.Show("Thêm sản phẩm thành công!");
                LoadData();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show("Thêm sản phẩm thất bại!");
            }
        }

        // Sửa sản phẩm
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Lỗi");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!", "Lỗi");
                return;
            }

            if (cboMaLoai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm!", "Lỗi");
                return;
            }

            if (cboMaHang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn hãng sản xuất!", "Lỗi");
                return;
            }

            SanPhamDTO sp = LayThongTinTuForm();

            if (bus.Update(sp))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        // Xóa sản phẩm
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa sản phẩm này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (bus.Delete(txtMaSP.Text))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        // Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvSanPham.DataSource =
                bus.Search(txtTimKiem.Text.Trim());
        }

        // Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
            LamMoiForm();
        }

        // Lấy dữ liệu từ các ô nhập
        private SanPhamDTO LayThongTinTuForm()
        {
            return new SanPhamDTO
            {
                MaSP = txtMaSP.Text.Trim(),
                TenSP = txtTenSP.Text.Trim(),
                Model = txtModel.Text.Trim(),

                MaLoai = cboMaLoai.SelectedValue?.ToString(),
                MaHang = cboMaHang.SelectedValue?.ToString(),

                RAM = cboRAM.Text,
                BoNhoTrong = cboBoNhoTrong.Text,
                ManHinh = txtManHinh.Text,
                DoPhanGiai = txtDoPhanGiai.Text,
                CPU = txtCPU.Text,
                Camera = txtCamera.Text,
                DungLuongPin = txtDungLuongPin.Text,
                HeDieuHanh = cboHeDieuHanh.Text,
                MauSac = txtMauSac.Text,
                MoTa = txtMoTa.Text,

                GiaNhap = decimal.Parse(txtGiaNhap.Text),
                GiaBan = decimal.Parse(txtGiaBan.Text),
                SoLuongTon = int.Parse(txtSoLuongTon.Text)
            };
        }

        // Sinh mã sản phẩm đơn giản
        private string TaoMaSP()
        {
            int so = bus.GetAll().Rows.Count + 1;
            return "SP" + so.ToString("D2");
        }

        // Xóa dữ liệu trên form
        private void LamMoiForm()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtModel.Clear();

            cboRAM.SelectedIndex = -1;
            cboBoNhoTrong.SelectedIndex = -1;
            cboHeDieuHanh.SelectedIndex = -1;

            txtManHinh.Clear();
            txtDoPhanGiai.Clear();
            txtCPU.Clear();
            txtCamera.Clear();
            txtDungLuongPin.Clear();
            txtMauSac.Clear();
            txtMoTa.Clear();

            txtGiaNhap.Clear();
            txtGiaBan.Clear();
            txtSoLuongTon.Clear();

            cboMaLoai.SelectedIndex = -1;
            cboMaHang.SelectedIndex = -1;
        }
       
        
        private void LoadComboBoxHang()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT MaHang, TenHang FROM dbo.HangSanXuat";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboMaHang.DataSource = null;
                cboMaHang.DisplayMember = "TenHang";
                cboMaHang.ValueMember = "MaHang";
                cboMaHang.DataSource = dt;
            }
        }
    }
}