
using System;
using System.Drawing;
using System.Windows.Forms;
using QLCHDienThoai.BUS;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.GUI
{
    public partial class FrmKhachHang : Form
    {
        private readonly KhachHangBUS bus = new KhachHangBUS();

        public FrmKhachHang()
        {
            InitializeComponent();
            DashboardTheme.Apply(this);
            TaoGiaoDienCanDoi();
            LoadData();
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
                AutoSize = false,
                BackColor = BackColor,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(24, 16, 24, 16),
                Size = new Size(ClientSize.Width, 597)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 155F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 250F));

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
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int i = 0; i < 3; i++)
            {
                thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            }
            AddControl(thongTin, lblMaKH, 0, 0);
            AddControl(thongTin, txtMaKH, 1, 0);
            AddControl(thongTin, lblHoTen, 2, 0);
            AddControl(thongTin, txtHoTen, 3, 0);
            AddControl(thongTin, lblSDT, 0, 1);
            AddControl(thongTin, txtSDT, 1, 1);
            AddControl(thongTin, lblEmail, 2, 1);
            AddControl(thongTin, txtEmail, 3, 1);
            AddControl(thongTin, lblDiaChi, 0, 2);
            AddControl(thongTin, txtDiaChi, 1, 2);
            AddControl(thongTin, lblNgayTao, 2, 2);
            AddControl(thongTin, dtpNgayTao, 3, 2);
            layout.Controls.Add(thongTin, 0, 1);

            TableLayoutPanel thaoTac = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(12, 4, 12, 4),
                Margin = new Padding(0, 4, 0, 8)
            };
            for (int i = 0; i < 4; i++)
            {
                thaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            thaoTac.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            AddControl(thaoTac, btnThem, 0, 0);
            AddControl(thaoTac, btnSua, 1, 0);
            AddControl(thaoTac, btnXoa, 2, 0);
            AddControl(thaoTac, btnLamMoi, 3, 0);
            btnThem.BackColor = Color.FromArgb(40, 100, 180);
            btnThem.ForeColor = Color.White;
            layout.Controls.Add(thaoTac, 0, 2);

            TableLayoutPanel timKiem = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(12, 4, 12, 4),
                Margin = new Padding(0, 4, 0, 8)
            };
            timKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            timKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            timKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            timKiem.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            AddControl(timKiem, lblTimKiem, 0, 0);
            AddControl(timKiem, txtTimKiem, 1, 0);
            AddControl(timKiem, btnTimKiem, 2, 0);
            layout.Controls.Add(timKiem, 0, 3);

            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.Margin = new Padding(0, 0, 0, 8);
            layout.Controls.Add(dgvKhachHang, 0, 4);

            Controls.Clear();
            viewport.SizeChanged += (sender, e) =>
            {
                layout.Width = viewport.ClientSize.Width;
            };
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
            control.Margin = new Padding(2);

            if (control is Label label)
            {
                label.AutoSize = false;
                label.TextAlign = ContentAlignment.MiddleLeft;
            }

            parent.Controls.Add(control, column, row);
        }

        private void LoadData()
        {
            dgvKhachHang.DataSource = bus.GetAll();
        }

        private KhachHangDTO GetKhachHangFromForm()
        {
            return new KhachHangDTO
            {
                MaKH = txtMaKH.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                NgayTao = dtpNgayTao.Value
            };
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng nhập mã khách hàng!");
                txtMaKH.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!");
                txtHoTen.Focus();
                return false;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                KhachHangDTO kh = GetKhachHangFromForm();

                if (bus.Insert(kh))
                {
                    MessageBox.Show("Thêm khách hàng thành công!");
                    LoadData();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Thêm khách hàng thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                KhachHangDTO kh = GetKhachHangFromForm();

                if (bus.Update(kh))
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!");
                    LoadData();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách hàng cần sửa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khách hàng này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (bus.Delete(txtMaKH.Text.Trim()))
                    {
                        MessageBox.Show("Xóa khách hàng thành công!");
                        LoadData();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy khách hàng cần xóa!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvKhachHang.DataSource = bus.Search(txtTimKiem.Text.Trim());
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadData();
        }

        private void ClearForm()
        {
            txtMaKH.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();

            dtpNgayTao.Value = DateTime.Now;

            txtMaKH.Focus();
        }

        private void dgvKhachHang_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];

            txtMaKH.Text = row.Cells["MaKH"].Value?.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            txtSDT.Text = row.Cells["SDT"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();

            if (row.Cells["NgayTao"].Value != DBNull.Value)
            {
                dtpNgayTao.Value =
                    Convert.ToDateTime(row.Cells["NgayTao"].Value);
            }
        }
    }
}
