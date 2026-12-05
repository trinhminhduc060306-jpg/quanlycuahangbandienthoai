namespace QLCHDienThoai.DTO
{
    public class HoaDonDTO
    {
        public string MaHD { get; set; }
        public string MaKH { get; set; }
        public string MaNV { get; set; }

        public DateTime NgayLap { get; set; }

        public decimal TongTien { get; set; }
        public decimal GiamGia { get; set; }
        public decimal ThanhTien { get; set; }

        public string TrangThai { get; set; }

        // Phuong thuc thanh toan
        public string PhuongThucThanhToan { get; set; }

    
    }
}