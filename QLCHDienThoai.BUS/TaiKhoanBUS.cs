using QLCHDienThoai.DTO;
using QLCHDienThoai.DAL;
using QLCHDienThoai.BUS.Interfaces;

namespace QLCHDienThoai.BUS
{
    public class TaiKhoanBUS : ITaiKhoanService
    {
        private readonly TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();

        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(matKhau))
            {
                return null;
            }

            return taiKhoanDAL.DangNhap(tenDangNhap, matKhau);
        }
    }
}