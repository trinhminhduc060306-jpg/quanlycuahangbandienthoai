using QLCHDienThoai.DTO;

using System.Collections.Generic;

namespace QLCHDienThoai.BUS.Interfaces
{
    public interface ISanPhamService
    {
        List<SanPhamDTO> GetAll();
    }
}