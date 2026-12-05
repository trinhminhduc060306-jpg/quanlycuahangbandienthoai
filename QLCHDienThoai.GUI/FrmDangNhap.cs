using System;
using System.Windows.Forms;
using QLCHDienThoai.DTO;
using QLCHDienThoai.BUS;
using QLCHDienThoai.BUS.Interfaces;

namespace QLCHDienThoai.GUI
{
    public partial class FrmDangNhap : Form
    {
        private readonly ITaiKhoanService taiKhoanService =
            new TaiKhoanBUS();

        public FrmDangNhap()
        {
            InitializeComponent();

            txtMatKhau.PasswordChar = '*';
            this.AcceptButton = btnDangNhap;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                TaiKhoanDTO taiKhoan =
                    taiKhoanService.DangNhap(tenDangNhap, matKhau);

                if (taiKhoan != null)
                {
                    MessageBox.Show(
                        "Đăng nhập thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    FrmMain frmMain = new FrmMain(taiKhoan.VaiTro);
                    frmMain.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show(
                        "Tài khoản hoặc mật khẩu không chính xác!",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi đăng nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}