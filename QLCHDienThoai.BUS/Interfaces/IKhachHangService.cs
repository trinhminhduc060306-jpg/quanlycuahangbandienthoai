using System.Data;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.BUS.Interfaces
{
    public interface IKhachHangService
    {
        DataTable GetAll();
        bool Insert(KhachHangDTO kh);
        bool Update(KhachHangDTO kh);
        bool Delete(string maKH);
        DataTable Search(string keyword);
    }
}