using System;
using System.Data;

namespace QLCHDienThoai.BUS
{
    public interface IThongKeService
    {
        DataTable GetTongQuan(DateTime tuNgay, DateTime denNgay);

        DataTable GetDoanhThuTheoThang(
            DateTime tuNgay, DateTime denNgay);

        DataTable GetTopSanPham(
            DateTime tuNgay, DateTime denNgay);

        DataTable GetNhapBanTheoThang(
            DateTime tuNgay, DateTime denNgay);
    }
}