namespace QLCHDienThoai.GUI
{
    partial class FrmTinhTienThua
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblSoTienCanTraTitle;
        private System.Windows.Forms.Label lblSoTienCanTra;
        private System.Windows.Forms.Label lblTienKhachDua;
        private System.Windows.Forms.Label lblTienThuaTitle;

        private System.Windows.Forms.TextBox txtTienKhachDua;
        private System.Windows.Forms.TextBox txtTienThua;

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
            this.StartPosition =
    FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.FixedDialog;

            this.MaximizeBox = false;
            lblTieuDe = new Label();
            lblSoTienCanTraTitle = new Label();
            lblSoTienCanTra = new Label();
            lblTienKhachDua = new Label();
            lblTienThuaTitle = new Label();
            txtTienKhachDua = new TextBox();
            txtTienThua = new TextBox();
            btnXacNhan = new Button();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.Location = new Point(30, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(330, 37);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THANH TOAN TIEN MAT";
            // 
            // lblSoTienCanTraTitle
            // 
            lblSoTienCanTraTitle.AutoSize = true;
            lblSoTienCanTraTitle.Location = new Point(30, 80);
            lblSoTienCanTraTitle.Name = "lblSoTienCanTraTitle";
            lblSoTienCanTraTitle.Size = new Size(160, 20);
            lblSoTienCanTraTitle.TabIndex = 1;
            lblSoTienCanTraTitle.Text = "So tien can thanh toan:";
            // 
            // lblSoTienCanTra
            // 
            lblSoTienCanTra.AutoSize = true;
            lblSoTienCanTra.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSoTienCanTra.Location = new Point(30, 110);
            lblSoTienCanTra.Name = "lblSoTienCanTra";
            lblSoTienCanTra.Size = new Size(0, 32);
            lblSoTienCanTra.TabIndex = 2;
            // 
            // lblTienKhachDua
            // 
            lblTienKhachDua.AutoSize = true;
            lblTienKhachDua.Location = new Point(30, 160);
            lblTienKhachDua.Name = "lblTienKhachDua";
            lblTienKhachDua.Size = new Size(111, 20);
            lblTienKhachDua.TabIndex = 3;
            lblTienKhachDua.Text = "Tien khach dua:";
            // 
            // lblTienThuaTitle
            // 
            lblTienThuaTitle.AutoSize = true;
            lblTienThuaTitle.Location = new Point(30, 210);
            lblTienThuaTitle.Name = "lblTienThuaTitle";
            lblTienThuaTitle.Size = new Size(73, 20);
            lblTienThuaTitle.TabIndex = 5;
            lblTienThuaTitle.Text = "Tien thua:";
            // 
            // txtTienKhachDua
            // 
            txtTienKhachDua.Location = new Point(180, 157);
            txtTienKhachDua.Name = "txtTienKhachDua";
            txtTienKhachDua.Size = new Size(220, 27);
            txtTienKhachDua.TabIndex = 4;
            // 
            // txtTienThua
            // 
            txtTienThua.Location = new Point(180, 207);
            txtTienThua.Name = "txtTienThua";
            txtTienThua.ReadOnly = true;
            txtTienThua.Size = new Size(220, 27);
            txtTienThua.TabIndex = 6;
            // 
            // btnXacNhan
            // 
            btnXacNhan.Location = new Point(180, 260);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(220, 40);
            btnXacNhan.TabIndex = 7;
            btnXacNhan.Text = "XAC NHAN THANH TOAN";
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(220, 70, 70);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(30, 265);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(100, 35);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // FrmTinhTienThua
            // 
            ClientSize = new Size(450, 330);
            Controls.Add(lblTieuDe);
            Controls.Add(lblSoTienCanTraTitle);
            Controls.Add(lblSoTienCanTra);
            Controls.Add(lblTienKhachDua);
            Controls.Add(txtTienKhachDua);
            Controls.Add(lblTienThuaTitle);
            Controls.Add(txtTienThua);
            Controls.Add(btnXacNhan);
            Controls.Add(btnThoat);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmTinhTienThua";
            Text = "Tinh tien thua";
            ResumeLayout(false);
            PerformLayout();
        }

    }
}