using System.Collections.Generic;
using System.Data;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.BUS.Interfaces
{
    public interface IPhieuNhapService
    {
        DataTable GetAll();
        
        bool Insert(
            PhieuNhapDTO pn,
            
            List<ChiTietPhieuNhapDTO> chiTiet);

        DataTable GetChiTiet(string maPN);
    }
}