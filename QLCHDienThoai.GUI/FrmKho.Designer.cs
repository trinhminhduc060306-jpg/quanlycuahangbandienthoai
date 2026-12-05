
namespace QLCHDienThoai.GUI
{
    partial class FrmKho
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTimKiem;

        private System.Windows.Forms.Label lblNhanSanPham;
        private System.Windows.Forms.Label lblNhanSoLuong;
        private System.Windows.Forms.Label lblTongSanPham;
        private System.Windows.Forms.Label lblTongSoLuong;

        private System.Windows.Forms.Panel panelSanPham;
        private System.Windows.Forms.Panel panelSoLuong;

        private System.Windows.Forms.TextBox txtTimKiem;

        private System.Windows.Forms.DataGridView dgvKho;

        private System.Windows.Forms.Button btnNhapHang;
        private System.Windows.Forms.Button btnLamMoi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            lblTimKiem = new Label();
            lblNhanSanPham = new Label();
            lblNhanSoLuong = new Label();
            lblTongSanPham = new Label();
            lblTongSoLuong = new Label();
            panelSanPham = new Panel();
            panelSoLuong = new Panel();
            txtTimKiem = new TextBox();
            dgvKho = new DataGridView();
            btnNhapHang = new Button();
            btnLamMoi = new Button();
            panelSanPham.SuspendLayout();
            panelSoLuong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKho).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.Black;
            lblTieuDe.Location = new Point(35, 15);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(360, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ KHO HÀNG";
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 10F);
            lblTimKiem.Location = new Point(38, 207);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(163, 23);
            lblTimKiem.TabIndex = 3;
            lblTimKiem.Text = "Tìm kiếm sản phẩm:";
            // 
            // lblNhanSanPham
            // 
            lblNhanSanPham.AutoSize = true;
            lblNhanSanPham.Font = new Font("Segoe UI", 11F);
            lblNhanSanPham.ForeColor = Color.Black;
            lblNhanSanPham.Location = new Point(22, 15);
            lblNhanSanPham.Name = "lblNhanSanPham";
            lblNhanSanPham.Size = new Size(202, 25);
            lblNhanSanPham.TabIndex = 0;
            lblNhanSanPham.Text = "Tổng số loại sản phẩm";
            // 
            // lblNhanSoLuong
            // 
            lblNhanSoLuong.AutoSize = true;
            lblNhanSoLuong.Font = new Font("Segoe UI", 11F);
            lblNhanSoLuong.ForeColor = Color.Black;
            lblNhanSoLuong.Location = new Point(22, 15);
            lblNhanSoLuong.Name = "lblNhanSoLuong";
            lblNhanSoLuong.Size = new Size(289, 25);
            lblNhanSoLuong.TabIndex = 0;
            lblNhanSoLuong.Text = "Tổng số lượng sản phẩm tồn kho";
            // 
            // lblTongSanPham
            // 
            lblTongSanPham.AutoSize = true;
            lblTongSanPham.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTongSanPham.ForeColor = Color.Black;
            lblTongSanPham.Location = new Point(22, 43);
            lblTongSanPham.Name = "lblTongSanPham";
            lblTongSanPham.Size = new Size(46, 54);
            lblTongSanPham.TabIndex = 1;
            lblTongSanPham.Text = "0";
            // 
            // lblTongSoLuong
            // 
            lblTongSoLuong.AutoSize = true;
            lblTongSoLuong.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTongSoLuong.ForeColor = Color.Black;
            lblTongSoLuong.Location = new Point(22, 43);
            lblTongSoLuong.Name = "lblTongSoLuong";
            lblTongSoLuong.Size = new Size(46, 54);
            lblTongSoLuong.TabIndex = 1;
            lblTongSoLuong.Text = "0";
            // 
            // panelSanPham
            // 
            panelSanPham.BackColor = Color.White;
            panelSanPham.BorderStyle = BorderStyle.FixedSingle;
            panelSanPham.Controls.Add(lblNhanSanPham);
            panelSanPham.Controls.Add(lblTongSanPham);
            panelSanPham.Location = new Point(35, 75);
            panelSanPham.Name = "panelSanPham";
            panelSanPham.Size = new Size(777, 105);
            panelSanPham.TabIndex = 1;
            // 
            // panelSoLuong
            // 
            panelSoLuong.BackColor = Color.White;
            panelSoLuong.BorderStyle = BorderStyle.FixedSingle;
            panelSoLuong.Controls.Add(lblNhanSoLuong);
            panelSoLuong.Controls.Add(lblTongSoLuong);
            panelSoLuong.Location = new Point(863, 75);
            panelSoLuong.Name = "panelSoLuong";
            panelSoLuong.Size = new Size(789, 105);
            panelSoLuong.TabIndex = 2;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(222, 204);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(440, 30);
            txtTimKiem.TabIndex = 4;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // dgvKho
            // 
            dgvKho.AllowUserToAddRows = false;
            dgvKho.AllowUserToDeleteRows = false;
            dgvKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKho.BackgroundColor = Color.FromArgb(160, 160, 160);
            dgvKho.ColumnHeadersHeight = 35;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvKho.DefaultCellStyle = dataGridViewCellStyle1;
            dgvKho.GridColor = Color.Gray;
            dgvKho.Location = new Point(35, 260);
            dgvKho.MultiSelect = false;
            dgvKho.Name = "dgvKho";
            dgvKho.ReadOnly = true;
            dgvKho.RowHeadersWidth = 51;
            dgvKho.RowTemplate.Height = 30;
            dgvKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKho.Size = new Size(1617, 493);
            dgvKho.TabIndex = 7;
            // 
            // btnNhapHang
            // 
            btnNhapHang.BackColor = Color.White;
            btnNhapHang.Font = new Font("Segoe UI", 10F);
            btnNhapHang.ForeColor = Color.Black;
            btnNhapHang.Location = new Point(736, 198);
            btnNhapHang.Name = "btnNhapHang";
            btnNhapHang.Size = new Size(150, 40);
            btnNhapHang.TabIndex = 5;
            btnNhapHang.Text = "Nhập hàng";
            btnNhapHang.UseVisualStyleBackColor = true;
            btnNhapHang.Click += btnNhapHang_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.White;
            btnLamMoi.Font = new Font("Segoe UI", 10F);
            btnLamMoi.ForeColor = Color.Black;
            btnLamMoi.Location = new Point(915, 198);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(150, 40);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // FrmKho
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(1694, 783);
            Controls.Add(lblTieuDe);
            Controls.Add(panelSanPham);
            Controls.Add(panelSoLuong);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnNhapHang);
            Controls.Add(btnLamMoi);
            Controls.Add(dgvKho);
            Font = new Font("Segoe UI", 9F);
            Name = "FrmKho";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý kho hàng";
            panelSanPham.ResumeLayout(false);
            panelSanPham.PerformLayout();
            panelSoLuong.ResumeLayout(false);
            panelSoLuong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKho).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
