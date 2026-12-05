using System;

namespace QLCHDienThoai.DTO
{
    public class NhanVienDTO : NguoiDTO
    {
        public string MaNV { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string ChucVu { get; set; }
        public bool TrangThai { get; set; }

        public NhanVienDTO()
        {
        }

        public NhanVienDTO(
            string maNV,
            string hoTen,
            string sdt,
            string email,
            string diaChi,
            DateTime? ngaySinh,
            string chucVu,
            bool trangThai)
            : base(hoTen, sdt, email, diaChi)
        {
            MaNV = maNV;
            NgaySinh = ngaySinh;
            ChucVu = chucVu;
            TrangThai = trangThai;
        }
    }
}