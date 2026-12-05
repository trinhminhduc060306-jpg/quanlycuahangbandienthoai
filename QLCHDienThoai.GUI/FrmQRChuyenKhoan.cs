using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLCHDienThoai.GUI
{
    public partial class FrmQRChuyenKhoan : Form
    {
        public decimal SoTienThanhToan { get; private set; }

        public bool DaXacNhanThanhToan { get; private set; } = false;

        public FrmQRChuyenKhoan(decimal soTien)
        {
            InitializeComponent();

            SoTienThanhToan = soTien;

            lblSoTien.Text =
                soTien.ToString("N0") + " VNĐ";

            pictureBoxQR.SizeMode =
                PictureBoxSizeMode.Zoom;

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.None;

            HienThiAnhQR();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Size = new Size(500, 650);
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblSoTien.Text = soTien.ToString("N0") + " VNĐ";
        }

        private void HienThiAnhQR()
        {
            string imagePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images",
                "QR_NganHang.JPG"
            );

            if (File.Exists(imagePath))
            {
                using (Image img = Image.FromFile(imagePath))
                {
                    pictureBoxQR.Image = new Bitmap(img);
                }
            }
            else
            {
                MessageBox.Show(
                    "Không tìm thấy ảnh QR:\n" + imagePath,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn đã chuyển khoản thành công số tiền " +
                SoTienThanhToan.ToString("N0") +
                " VNĐ chưa?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                DaXacNhanThanhToan = true;

                MessageBox.Show(
                    "Đã xác nhận thanh toán!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DaXacNhanThanhToan = false;
            this.Close();
        }
    }
}