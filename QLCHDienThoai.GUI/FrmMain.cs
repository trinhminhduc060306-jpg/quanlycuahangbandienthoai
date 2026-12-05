namespace QLCHDienThoai.GUI
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // FrmMain
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 16F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize =
                new System.Drawing.Size(1200, 700);

            this.Name = "FrmMain";
            this.Text = "Quan ly cua hang dien thoai";

            this.ResumeLayout(false);

        }
        private void btnSanPham_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmSanPham());
        }
        private void btnDanhSachSanPham_Click(object sender, EventArgs e)
        {
            FrmDanhSachSanPham frm = new FrmDanhSachSanPham();
            frm.Show();
        }
        private void btnXuatKho_Click(object sender, EventArgs e)
        {
            FrmXuatKho frm = new FrmXuatKho();
            frm.ShowDialog();
        }
    }
}