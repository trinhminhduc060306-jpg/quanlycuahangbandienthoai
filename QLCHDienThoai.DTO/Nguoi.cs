namespace QLCHDienThoai.DTO
{
    public class NguoiDTO
    {
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }

        public NguoiDTO()
        {
        }

        public NguoiDTO(string hoTen, string sdt, string email, string diaChi)
        {
            HoTen = hoTen;
            SDT = sdt;
            Email = email;
            DiaChi = diaChi;
        }
    }
}