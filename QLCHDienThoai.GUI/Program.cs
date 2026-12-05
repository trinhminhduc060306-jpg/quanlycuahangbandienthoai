using System;
using System.Windows.Forms;
using QLCHDienThoai.GUI;

namespace QLCHDienThoai
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new FrmDangNhap());
        }
    }
}