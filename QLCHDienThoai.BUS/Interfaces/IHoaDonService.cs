using System.Data;
using System.Collections.Generic;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.BUS.Interfaces
{
    public interface IHoaDonService
    {
        DataTable GetKhachHang();
        DataTable GetNhanVien();
        DataTable GetSanPham();

        DataTable GetDanhSachHoaDon();
        DataTable GetChiTietHoaDon(string maHD);

        decimal TinhTongTien(string maHD);

        bool ThanhToan(
            HoaDonDTO hoaDon,
            List<ChiTietHoaDonDTO> chiTiet);
        decimal TinhTienThua(decimal tienKhachDua, decimal thanhTien);

        bool KiemTraTienMat(decimal tienKhachDua, decimal thanhTien);
    }
}