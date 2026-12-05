using ClosedXML.Excel;
using System.Data;
using System.Diagnostics;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace QLCHDienThoai.GUI
{
    partial class FrmBaoCao
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Name = "FrmBaoCao";
            Text = "Thống kê kinh doanh";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ClientSize = new System.Drawing.Size(1200, 800);
            MinimumSize = new System.Drawing.Size(1000, 700);

            ResumeLayout(false);
        }

        private void XuatExcel()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show("Khoảng ngày không hợp lệ.");
                return;
            }

            try
            {
                DataTable tongQuan = bus.GetTongQuan(tuNgay, denNgay);
                DataTable doanhThu = bus.GetDoanhThuTheoThang(tuNgay, denNgay);
                DataTable topSP = bus.GetTopSanPham(tuNgay, denNgay);
                DataTable nhapBan = bus.GetNhapBanTheoThang(tuNgay, denNgay);

                using SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                    FileName = "BaoCaoThongKe_" +
                               DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx"
                };

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                using XLWorkbook workbook = new XLWorkbook();

                ThemSheetExcel(workbook, "TongQuan", tongQuan);
                ThemSheetExcel(workbook, "DoanhThu", doanhThu);
                ThemSheetExcel(workbook, "TopSanPham", topSP);
                ThemSheetExcel(workbook, "NhapBan", nhapBan);

                workbook.SaveAs(dialog.FileName);

                MessageBox.Show(
                    "Xuất báo cáo Excel thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Process.Start(new ProcessStartInfo
                {
                    FileName = dialog.FileName,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xuất Excel:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ThemSheetExcel(
            XLWorkbook workbook, string tenSheet, DataTable dt)
        {
            var ws = workbook.Worksheets.Add(tenSheet);

            ws.Cell(1, 1).Value = tenSheet;
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 16;

            if (dt.Columns.Count == 0)
                return;

            for (int col = 0; col < dt.Columns.Count; col++)
            {
                ws.Cell(3, col + 1).Value = dt.Columns[col].ColumnName;
                ws.Cell(3, col + 1).Style.Font.Bold = true;
                ws.Cell(3, col + 1).Style.Fill.BackgroundColor =
                    XLColor.LightBlue;
            }

            for (int row = 0; row < dt.Rows.Count; row++)
            {
                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    ws.Cell(row + 4, col + 1).Value =
                        dt.Rows[row][col] == DBNull.Value
                            ? ""
                            : dt.Rows[row][col].ToString();
                }
            }

            ws.Columns().AdjustToContents();
            ws.RangeUsed()?.SetAutoFilter();
        }

        private void MoCrystalReport()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show("Khoảng ngày không hợp lệ.");
                return;
            }

            try
            {
                string reportPath = Path.Combine(
                    System.Windows.Forms.Application.StartupPath,
                    "Reports",
                    "QLCHDienThoai.Reports.exe"
                );

                if (!File.Exists(reportPath))
                {
                    MessageBox.Show("Không tìm thấy chương trình Crystal Reports.");
                    return;
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = reportPath,
                    Arguments = $"\"{tuNgay:yyyy-MM-dd}\" \"{denNgay:yyyy-MM-dd}\"",
                    WorkingDirectory = Path.GetDirectoryName(reportPath),
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở báo cáo:\n" + ex.Message);
            }
        }
    }
}
