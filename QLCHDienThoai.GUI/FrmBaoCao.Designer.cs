using ClosedXML.Excel;
using System.Diagnostics;
using System.IO;
using System;
using System.Data;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using QLCHDienThoai.BUS;

namespace QLCHDienThoai.GUI
{
    public partial class FrmBaoCao : Form
    {
        private readonly ThongKeBUS bus = new ThongKeBUS();

        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private Label lblDoanhThu;
        private Label lblHoaDon;
        private Label lblSanPham;
        private Label lblTonKho;

        private DashboardChartPanel chartDoanhThu;
        private DashboardChartPanel chartTopSanPham;
        private DashboardChartPanel chartNhapBan;

        public FrmBaoCao()
        {
            InitializeComponent();
            TaoGiaoDien();
            TaiDuLieu();
        }

        private void TaoGiaoDien()
        {
            Controls.Clear();

            BackColor = Color.FromArgb(244, 246, 249);
            Text = "Thống kê kinh doanh";
            Size = new Size(1200, 800);
            MinimumSize = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScroll = true;

            Panel pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                AutoScroll = true
            };

            Controls.Add(pnlMain);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = BackColor
            };

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 500));

            pnlMain.Controls.Add(layout);

            Label lblTitle = new Label
            {
                Text = "THỐNG KÊ KINH DOANH",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 60),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            layout.Controls.Add(lblTitle, 0, 0);

            FlowLayoutPanel pnlFilter = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0)
            };

            dtpTuNgay = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Width = 130,
                Value = DateTime.Today.AddMonths(-5)
            };

            dtpDenNgay = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Width = 130,
                Value = DateTime.Today
            };

            Button btnThongKe = TaoButton("Thống kê", 110);
            Button btnLamMoi = TaoButton("Làm mới", 100);
            Button btnExcel = TaoButton("Xuất Excel", 110);
            Button btnCrystal = TaoButton("Xem/In báo cáo", 140);

            btnThongKe.Click += (s, e) => TaiDuLieu();

            btnLamMoi.Click += (s, e) =>
            {
                dtpTuNgay.Value = DateTime.Today.AddMonths(-5);
                dtpDenNgay.Value = DateTime.Today;
                TaiDuLieu();
            };

            btnExcel.Click += (s, e) => XuatExcel();
            btnCrystal.Click += (s, e) => MoCrystalReport();

            btnThongKe.Click += (s, e) => TaiDuLieu();
            btnLamMoi.Click += (s, e) =>
            {
                dtpTuNgay.Value = DateTime.Today.AddMonths(-5);
                dtpDenNgay.Value = DateTime.Today;
                TaiDuLieu();
            };

            pnlFilter.Controls.Add(new Label
            {
                Text = "Từ ngày:",
                AutoSize = true,
                Margin = new Padding(0, 7, 8, 0)
            });

            pnlFilter.Controls.Add(dtpTuNgay);

            pnlFilter.Controls.Add(new Label
            {
                Text = "Đến ngày:",
                AutoSize = true,
                Margin = new Padding(15, 7, 8, 0)
            });

            pnlFilter.Controls.Add(dtpDenNgay);
            pnlFilter.Controls.Add(btnThongKe);
            pnlFilter.Controls.Add(btnLamMoi);
            pnlFilter.Controls.Add(btnExcel);
            pnlFilter.Controls.Add(btnCrystal);

            layout.Controls.Add(pnlFilter, 0, 1);

            TableLayoutPanel cards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = BackColor
            };

            for (int i = 0; i < 4; i++)
                cards.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));

            lblDoanhThu = TaoCard(cards, "TỔNG DOANH THU", 0);
            lblHoaDon = TaoCard(cards, "HÓA ĐƠN ĐÃ THANH TOÁN", 1);
            lblSanPham = TaoCard(cards, "SẢN PHẨM ĐÃ BÁN", 2);
            lblTonKho = TaoCard(cards, "TỔNG TỒN KHO", 3);

            layout.Controls.Add(cards, 0, 2);

            TableLayoutPanel charts = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = BackColor,
                Padding = new Padding(0, 10, 0, 0)
            };

            charts.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 60));

            charts.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 40));

            charts.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            charts.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            chartDoanhThu = TaoBieuDo("DOANH THU THEO THÁNG");
            chartTopSanPham = TaoBieuDo("TOP 5 SẢN PHẨM BÁN CHẠY");
            chartNhapBan = TaoBieuDo("SỐ LƯỢNG NHẬP VÀ BÁN");

            charts.Controls.Add(chartDoanhThu, 0, 0);
            charts.Controls.Add(chartTopSanPham, 1, 0);
            charts.Controls.Add(chartNhapBan, 0, 1);
            charts.SetColumnSpan(chartNhapBan, 2);

            layout.Controls.Add(charts, 0, 3);
        }

        private Label TaoCard(
            TableLayoutPanel parent, string title, int column)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(5),
                Padding = new Padding(12)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray
            };

            Label lblValue = new Label
            {
                Text = "0",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 100, 180),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            parent.Controls.Add(card, column, 0);

            return lblValue;
        }

        private DashboardChartPanel TaoBieuDo(string title)
        {
            return new DashboardChartPanel
            {
                Title = title,
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(5)
            };
        }

        private Button TaoButton(string text, int width)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = 32,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Margin = new Padding(8, 0, 0, 0),
                Cursor = Cursors.Hand
            };
        }

        private void TaiDuLieu()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                DataTable tongQuan =
                    bus.GetTongQuan(tuNgay, denNgay);

                if (tongQuan.Rows.Count > 0)
                {
                    DataRow row = tongQuan.Rows[0];

                    lblDoanhThu.Text =
                        Convert.ToDecimal(row["TongDoanhThu"])
                        .ToString("N0") + " đ";

                    lblHoaDon.Text =
                        Convert.ToInt32(row["SoHoaDon"]).ToString("N0");

                    lblSanPham.Text =
                        Convert.ToInt32(row["SoSanPhamBan"]).ToString("N0");

                    lblTonKho.Text =
                        Convert.ToInt32(row["TongTonKho"]).ToString("N0");
                }

                DataTable doanhThu =
                    bus.GetDoanhThuTheoThang(tuNgay, denNgay);

                List<ChartItem> dsDoanhThu = new List<ChartItem>();

                foreach (DataRow row in doanhThu.Rows)
                {
                    string thang = "T" + row["Thang"] + "/" + row["Nam"];

                    dsDoanhThu.Add(new ChartItem
                    {
                        Label = thang,
                        Value = Convert.ToDouble(row["DoanhThu"]) / 1000000
                    });
                }

                chartDoanhThu.SetData(
                    dsDoanhThu, "Doanh thu (triệu đồng)");

                DataTable topSP =
                    bus.GetTopSanPham(tuNgay, denNgay);

                List<ChartItem> dsTopSP = new List<ChartItem>();

                foreach (DataRow row in topSP.Rows)
                {
                    dsTopSP.Add(new ChartItem
                    {
                        Label = row["TenSP"].ToString(),
                        Value = Convert.ToDouble(row["SoLuongBan"])
                    });
                }

                chartTopSanPham.SetData(
                    dsTopSP, "Số lượng bán");

                DataTable nhapBan =
                    bus.GetNhapBanTheoThang(tuNgay, denNgay);

                List<ChartItem> dsNhap = new List<ChartItem>();
                List<ChartItem> dsBan = new List<ChartItem>();

                foreach (DataRow row in nhapBan.Rows)
                {
                    string thang = "T" + row["Thang"] + "/" + row["Nam"];

                    dsNhap.Add(new ChartItem
                    {
                        Label = thang,
                        Value = Convert.ToDouble(row["SoLuongNhap"])
                    });

                    dsBan.Add(new ChartItem
                    {
                        Label = thang,
                        Value = Convert.ToDouble(row["SoLuongBan"])
                    });
                }

                chartNhapBan.SetData(
                    dsNhap, "Số lượng nhập");

                chartNhapBan.SetSecondData(
                    dsBan, "Số lượng bán");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu thống kê.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }

    public class ChartItem
    {
        public string Label { get; set; }
        public double Value { get; set; }
    }

    public class DashboardChartPanel : Panel
    {
        public string Title { get; set; }

        private List<ChartItem> data = new List<ChartItem>();
        private List<ChartItem> secondData = new List<ChartItem>();

        private string seriesName = "";
        private string secondSeriesName = "";

        public DashboardChartPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public void SetData(List<ChartItem> items, string name)
        {
            data = items ?? new List<ChartItem>();
            seriesName = name;
            Invalidate();
        }

        public void SetSecondData(List<ChartItem> items, string name)
        {
            secondData = items ?? new List<ChartItem>();
            secondSeriesName = name;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using Font titleFont = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            using Font textFont = new Font(
                "Segoe UI", 8);

            using Brush titleBrush = new SolidBrush(
                Color.FromArgb(45, 55, 70));

            g.DrawString(
                Title ?? "",
                titleFont,
                titleBrush,
                15, 12
            );

            int left = 55;
            int top = 55;
            int right = Width - 20;
            int bottom = Height - 55;

            if (data.Count == 0)
            {
                g.DrawString(
                    "Không có dữ liệu",
                    textFont,
                    Brushes.Gray,
                    left, top + 30
                );
                return;
            }

            double maxValue = 0;

            foreach (ChartItem item in data)
                maxValue = Math.Max(maxValue, item.Value);

            foreach (ChartItem item in secondData)
                maxValue = Math.Max(maxValue, item.Value);

            if (maxValue <= 0)
                maxValue = 1;

            using Pen gridPen = new Pen(
                Color.FromArgb(230, 233, 238));

            int chartHeight = bottom - top;
            int chartWidth = right - left;

            for (int i = 0; i <= 4; i++)
            {
                int y = bottom - chartHeight * i / 4;
                g.DrawLine(gridPen, left, y, right, y);
            }

            int count = data.Count;
            int groupWidth = Math.Max(1, chartWidth / count);
            int barWidth = secondData.Count > 0
                ? Math.Max(5, groupWidth / 3)
                : Math.Max(8, groupWidth / 2);

            for (int i = 0; i < count; i++)
            {
                int centerX = left + groupWidth * i + groupWidth / 2;

                int barHeight = (int)(
                    data[i].Value / maxValue * chartHeight
                );

                int x = centerX - barWidth;

                using Brush barBrush = new SolidBrush(
                    Color.FromArgb(55, 125, 220));

                g.FillRectangle(
                    barBrush,
                    x,
                    bottom - barHeight,
                    barWidth,
                    barHeight
                );

                if (i < secondData.Count)
                {
                    int secondHeight = (int)(
                        secondData[i].Value / maxValue * chartHeight
                    );

                    using Brush secondBrush = new SolidBrush(
                        Color.FromArgb(30, 185, 130));

                    g.FillRectangle(
                        secondBrush,
                        centerX,
                        bottom - secondHeight,
                        barWidth,
                        secondHeight
                    );
                }

                string label = data[i].Label ?? "";

                if (label.Length > 13)
                    label = label.Substring(0, 11) + "...";

                SizeF size = g.MeasureString(label, textFont);

                g.DrawString(
                    label,
                    textFont,
                    Brushes.DimGray,
                    centerX - size.Width / 2,
                    bottom + 7
                );
            }

            if (secondData.Count > 0)
            {
                g.FillRectangle(
                    Brushes.SteelBlue, left, Height - 23, 10, 10);

                g.DrawString(
                    seriesName, textFont, Brushes.DimGray,
                    left + 15, Height - 25);

                int legendX = left + 145;

                g.FillRectangle(
                    Brushes.MediumSeaGreen,
                    legendX, Height - 23, 10, 10);

                g.DrawString(
                    secondSeriesName, textFont, Brushes.DimGray,
                    legendX + 15, Height - 25);
            }
        }
    }
}
