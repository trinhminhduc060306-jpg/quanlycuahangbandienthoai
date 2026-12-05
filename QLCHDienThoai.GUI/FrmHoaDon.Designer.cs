
namespace QLCHDienThoai.GUI
{
    partial class FrmHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.Label lblDenNgay;

        private System.Windows.Forms.TextBox txtTimKiem;

        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;

        private System.Windows.Forms.CheckBox chkLocNgay;

        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnLamMoi;

        private System.Windows.Forms.DataGridView dgvHoaDon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            lblTimKiem = new Label();
            lblTuNgay = new Label();
            lblDenNgay = new Label();
            txtTimKiem = new TextBox();
            dtpTuNgay = new DateTimePicker();
            dtpDenNgay = new DateTimePicker();
            chkLocNgay = new CheckBox();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            dgvHoaDon = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.Black;
            lblTieuDe.Location = new Point(40, 25);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(500, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "LỊCH SỬ HÓA ĐƠN";
            // 
            // lblTimKiem
            // 
            lblTimKiem.Location = new Point(40, 107);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(100, 25);
            lblTimKiem.TabIndex = 1;
            lblTimKiem.Text = "Tìm Kiém:";
            // 
            // lblTuNgay
            // 
            lblTuNgay.Location = new Point(180, 165);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(75, 27);
            lblTuNgay.TabIndex = 4;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // lblDenNgay
            // 
            lblDenNgay.Location = new Point(420, 164);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(85, 27);
            lblDenNgay.TabIndex = 6;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(163, 102);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(380, 30);
            txtTimKiem.TabIndex = 2;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(255, 162);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(150, 30);
            dtpTuNgay.TabIndex = 5;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(510, 162);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(150, 30);
            dtpDenNgay.TabIndex = 7;
            // 
            // chkLocNgay
            // 
            chkLocNgay.Location = new Point(40, 164);
            chkLocNgay.Name = "chkLocNgay";
            chkLocNgay.Size = new Size(140, 27);
            chkLocNgay.TabIndex = 3;
            chkLocNgay.Text = "Lọc theo ngày";
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.White;
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.ForeColor = Color.Black;
            btnTimKiem.Location = new Point(690, 155);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(110, 40);
            btnTimKiem.TabIndex = 8;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.White;
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.ForeColor = Color.Black;
            btnLamMoi.Location = new Point(815, 155);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 40);
            btnLamMoi.TabIndex = 9;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AllowUserToDeleteRows = false;
            dgvHoaDon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.BackgroundColor = Color.FromArgb(160, 160, 160);
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHoaDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHoaDon.ColumnHeadersHeight = 30;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvHoaDon.DefaultCellStyle = dataGridViewCellStyle2;
            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.Location = new Point(40, 225);
            dgvHoaDon.MultiSelect = false;
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.RowHeadersWidth = 51;
            dgvHoaDon.RowTemplate.Height = 27;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.Size = new Size(1120, 490);
            dgvHoaDon.TabIndex = 10;
            // 
            // FrmHoaDon
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(1200, 750);
            Controls.Add(lblTieuDe);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(chkLocNgay);
            Controls.Add(lblTuNgay);
            Controls.Add(dtpTuNgay);
            Controls.Add(lblDenNgay);
            Controls.Add(dtpDenNgay);
            Controls.Add(btnTimKiem);
            Controls.Add(btnLamMoi);
            Controls.Add(dgvHoaDon);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1000, 650);
            Name = "FrmHoaDon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ HÓA ĐƠN";
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
