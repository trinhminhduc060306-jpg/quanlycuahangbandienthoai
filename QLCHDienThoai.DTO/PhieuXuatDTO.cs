using System;
using System.Collections.Generic;

namespace QLCHDienThoai.DTO
{
    public class PhieuXuatDTO
    {
        public string MaPX { get; set; }
        public string MaNV { get; set; }
        public DateTime NgayXuat { get; set; }
        public decimal TongTien { get; set; }
        public string GhiChu { get; set; }
        public bool TrangThai { get; set; }

        public List<ChiTietPhieuXuatDTO> DanhSachSanPham { get; set; }

        public PhieuXuatDTO()
        {
            DanhSachSanPham = new List<ChiTietPhieuXuatDTO>();
        }
    }
}
