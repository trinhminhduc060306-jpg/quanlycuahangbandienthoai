using QLCHDienThoai.DTO;

namespace QLCHDienThoai.BUS.Interfaces
{
    public interface ITaiKhoanService
    {
        TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau);
    }
}