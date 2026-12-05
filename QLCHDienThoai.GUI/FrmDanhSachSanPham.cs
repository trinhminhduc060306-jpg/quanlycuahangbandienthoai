using QLCHDienThoai.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLCHDienThoai.GUI
{
    public partial class FrmDanhSachSanPham : Form
    {
        public FrmDanhSachSanPham()
        {
            InitializeComponent();
            DashboardTheme.Apply(this);
        }
        private SanPhamBUS bus = new SanPhamBUS();
        private void FrmDanhSachSanPham_Load(object sender, EventArgs e)
        {
         
            dgvDanhSachSanPham.DataSource = bus.GetAlldanhsach();

            dgvDanhSachSanPham.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDanhSachSanPham.ReadOnly = true;
            dgvDanhSachSanPham.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvDanhSachSanPham.DataSource =
                bus.TimKiem(txtTimKiem.Text.Trim());
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            dgvDanhSachSanPham.DataSource = bus.GetAlldanhsach();
        }

    }
}
