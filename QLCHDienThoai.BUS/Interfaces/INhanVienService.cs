using System.Data;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.BUS.Interfaces
{
    public interface INhanVienService
    {
        DataTable GetAll();

        bool ThemNhanVien(NhanVienDTO nv);

        bool SuaNhanVien(NhanVienDTO nv);

        bool XoaNhanVien(string maNV);

        DataTable TimKiemNhanVien(string keyword);
    }
}