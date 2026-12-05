using System;
using System.Data;
using QLCHDienThoai.DAL;

namespace QLCHDienThoai.BUS
{
    public class ThongKeBUS : IThongKeService
    {
        private readonly ThongKeDAL dal = new ThongKeDAL();

        public DataTable GetTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return dal.GetTongQuan(tuNgay, denNgay);
        }

        public DataTable GetDoanhThuTheoThang(
            DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return dal.GetDoanhThuTheoThang(tuNgay, denNgay);
        }

        public DataTable GetTopSanPham(
            DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return dal.GetTopSanPham(tuNgay, denNgay);
        }

        public DataTable GetNhapBanTheoThang(
            DateTime tuNgay, DateTime denNgay)
        {
            KiemTraNgay(tuNgay, denNgay);
            return dal.GetNhapBanTheoThang(tuNgay, denNgay);
        }

        private void KiemTraNgay(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
            {
                throw new ArgumentException(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }
        }
    }
}