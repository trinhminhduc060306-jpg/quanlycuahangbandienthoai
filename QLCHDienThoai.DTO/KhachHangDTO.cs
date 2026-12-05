using System;

namespace QLCHDienThoai.DTO
{
    public class KhachHangDTO : NguoiDTO
    {
        public string MaKH { get; set; }
        public DateTime NgayTao { get; set; }

        public KhachHangDTO()
        {
        }

        public KhachHangDTO(
            string maKH,
            string hoTen,
            string sdt,
            string email,
            string diaChi,
            DateTime ngayTao)
            : base(hoTen, sdt, email, diaChi)
        {
            MaKH = maKH;
            NgayTao = ngayTao;
        }
    }
}