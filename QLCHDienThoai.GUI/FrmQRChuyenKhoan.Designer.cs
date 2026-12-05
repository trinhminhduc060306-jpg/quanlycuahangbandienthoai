namespace QLCHDienThoai.GUI
{
    partial class FrmQRChuyenKhoan
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblSoTien;
        private System.Windows.Forms.PictureBox pictureBoxQR;
        private System.Windows.Forms.Button btnXacNhan;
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
            lblTieuDe = new Label();
            lblSoTien = new Label();
            pictureBoxQR = new PictureBox();
            btnXacNhan = new Button();
            btnThoat = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxQR).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(30, 60, 100);
            lblTieuDe.Location = new Point(12, 37);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(468, 41);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THANH TOÁN CHUYỂN KHOẢN";
            // 
            // lblSoTien
            // 
            lblSoTien.AutoSize = true;
            lblSoTien.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSoTien.ForeColor = Color.FromArgb(30, 150, 90);
            lblSoTien.Location = new Point(83, 93);
            lblSoTien.Name = "lblSoTien";
            lblSoTien.Size = new Size(99, 37);
            lblSoTien.TabIndex = 2;
            lblSoTien.Text = "0 VNĐ";
            // 
            // pictureBoxQR
            // 
            pictureBoxQR.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxQR.Location = new Point(99, 146);
            pictureBoxQR.Margin = new Padding(3, 4, 3, 4);
            pictureBoxQR.Name = "pictureBoxQR";
            pictureBoxQR.Size = new Size(300, 333);
            pictureBoxQR.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxQR.TabIndex = 3;
            pictureBoxQR.TabStop = false;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.FromArgb(30, 150, 90);
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(238, 487);
            btnXacNhan.Margin = new Padding(3, 4, 3, 4);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(161, 56);
            btnXacNhan.TabIndex = 4;
            btnXacNhan.Text = "Xác nhận thanh toán";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(220, 70, 70);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(99, 487);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(120, 56);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // FrmQRChuyenKhoan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(500, 812);
            Controls.Add(lblTieuDe);
            Controls.Add(lblSoTien);
            Controls.Add(pictureBoxQR);
            Controls.Add(btnXacNhan);
            Controls.Add(btnThoat);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmQRChuyenKhoan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thanh toán chuyển khoản";
            ((System.ComponentModel.ISupportInitialize)pictureBoxQR).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}