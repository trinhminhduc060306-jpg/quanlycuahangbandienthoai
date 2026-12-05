
namespace QLCHDienThoai.GUI
{
    partial class FrmDangNhap
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTaiKhoan;
        private System.Windows.Forms.Label lblMatKhau;

        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.TextBox txtMatKhau;

        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Button btnThoat;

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
            lblTieuDe = new System.Windows.Forms.Label();
            lblTaiKhoan = new System.Windows.Forms.Label();
            lblMatKhau = new System.Windows.Forms.Label();

            txtTaiKhoan = new System.Windows.Forms.TextBox();
            txtMatKhau = new System.Windows.Forms.TextBox();

            btnDangNhap = new System.Windows.Forms.Button();
            btnThoat = new System.Windows.Forms.Button();

            SuspendLayout();

            // lblTieuDe
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new System.Drawing.Font(
                "Segoe UI", 18F, System.Drawing.FontStyle.Bold);

            lblTieuDe.Location = new System.Drawing.Point(75, 30);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new System.Drawing.Size(300, 32);
            lblTieuDe.Text = "ĐĂNG NHẬP HỆ THỐNG";
            

            // lblTaiKhoan
            lblTaiKhoan.AutoSize = true;
            lblTaiKhoan.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            lblTaiKhoan.Location = new System.Drawing.Point(45, 105);
            lblTaiKhoan.Name = "lblTaiKhoan";
            lblTaiKhoan.Size = new System.Drawing.Size(70, 19);
            lblTaiKhoan.Text = "Tài khoản";

            // txtTaiKhoan
            txtTaiKhoan.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            txtTaiKhoan.Location = new System.Drawing.Point(135, 102);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new System.Drawing.Size(250, 25);
            txtTaiKhoan.TabIndex = 0;

            // lblMatKhau
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            lblMatKhau.Location = new System.Drawing.Point(45, 155);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new System.Drawing.Size(65, 19);
            lblMatKhau.Text = "Mật khẩu";

            // txtMatKhau
            txtMatKhau.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            txtMatKhau.Location = new System.Drawing.Point(135, 152);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new System.Drawing.Size(250, 25);
            txtMatKhau.TabIndex = 1;
            txtMatKhau.UseSystemPasswordChar = true;

            // btnDangNhap
            btnDangNhap.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            btnDangNhap.Location = new System.Drawing.Point(135, 210);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new System.Drawing.Size(120, 38);
            btnDangNhap.TabIndex = 2;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnDangNhap_Click;

            // btnThoat
            btnThoat.Font = new System.Drawing.Font(
                "Segoe UI", 10F);

            btnThoat.Location = new System.Drawing.Point(265, 210);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(120, 38);
            btnThoat.TabIndex = 3;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;

            // FrmDangNhap
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

            ClientSize = new System.Drawing.Size(430, 300);

            Controls.Add(lblTieuDe);
            Controls.Add(lblTaiKhoan);
            Controls.Add(lblMatKhau);

            Controls.Add(txtTaiKhoan);
            Controls.Add(txtMatKhau);

            Controls.Add(btnDangNhap);
            Controls.Add(btnThoat);

            FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;

            MaximizeBox = false;
            MinimizeBox = true;

            Name = "FrmDangNhap";
            StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            Text = "Đăng nhập hệ thống";

            AcceptButton = btnDangNhap;
            CancelButton = btnThoat;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
