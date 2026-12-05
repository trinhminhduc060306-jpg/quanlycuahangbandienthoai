
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Windows.Forms;

namespace QLCHDienThoai.Reports
{
    public partial class FrmXemBaoCao : Form
    {
        public FrmXemBaoCao()
        {
            InitializeComponent();
        }

        public FrmXemBaoCao(DateTime tuNgay, DateTime denNgay)
        {
            InitializeComponent();

            try
            {
                CrystalReport11.PrintOptions.PaperSize = PaperSize.PaperA4;
                CrystalReport11.PrintOptions.PaperOrientation = PaperOrientation.Portrait;

                CrystalReport11.SetParameterValue("pTuNgay", tuNgay.Date);
                CrystalReport11.SetParameterValue("pDenNgay", denNgay.Date);
                crystalReportViewer1.ReportSource = CrystalReport11;
                crystalReportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải báo cáo:\n" + ex.Message,
                    "Lỗi Crystal Reports",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            crystalReportViewer1.ReportSource = null;
            CrystalReport11.Close();
            CrystalReport11.Dispose();

            base.OnFormClosed(e);
        }
    }
}
