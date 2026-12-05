
using System;
using System.Globalization;

namespace QLCHDienThoai.Reports
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            DateTime tuNgay = DateTime.Today.AddMonths(-5);
            DateTime denNgay = DateTime.Today;

            if (args.Length >= 2)
            {
                DateTime.TryParseExact(
                    args[0],
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out tuNgay
                );

                DateTime.TryParseExact(
                    args[1],
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out denNgay
                );
            }

            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            System.Windows.Forms.Application.Run(
                new FrmXemBaoCao(tuNgay, denNgay)
            );
        }
    }
}
