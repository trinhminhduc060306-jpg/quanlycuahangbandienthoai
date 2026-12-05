using System;
using System.Windows.Forms;

namespace QLCHDienThoai.GUI
{
    public partial class FrmTinhTienThua : Form
    {
        private decimal thanhTien;

        public decimal TienKhachDua { get; private set; }
        public decimal TienThua { get; private set; }

        public FrmTinhTienThua(decimal thanhTien)
        {
            InitializeComponent();

            this.thanhTien = thanhTien;

            lblSoTienCanTra.Text = thanhTien.ToString("N0") + " VNĐ";

            txtTienThua.ReadOnly = true;
            txtTienThua.Text = "0";

            txtTienKhachDua.TextChanged +=
                txtTienKhachDua_TextChanged;
        }

        private void txtTienKhachDua_TextChanged(
            object sender,
            EventArgs e)
        {
            if (!decimal.TryParse(
                txtTienKhachDua.Text,
                out decimal tienKhachDua))
            {
                txtTienThua.Text = "0";
                return;
            }

            decimal tienThua = tienKhachDua - thanhTien;

            txtTienThua.Text =
                tienThua >= 0
                    ? tienThua.ToString("N0")
                    : "0";
        }

        private void btnXacNhan_Click(
            object sender,
            EventArgs e)
        {
            if (!decimal.TryParse(
                txtTienKhachDua.Text,
                out decimal tienKhachDua))
            {
                MessageBox.Show("Vui lòng nhập tiền khách đưa!");
                return;
            }

            if (tienKhachDua < thanhTien)
            {
                MessageBox.Show("Số tiền khách đưa chưa đủ!");
                return;
            }

            TienKhachDua = tienKhachDua;
            TienThua = tienKhachDua - thanhTien;

            DialogResult = DialogResult.OK;
            Close();
        }
        public decimal ThanhTien
        {
            get { return thanhTien; }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}