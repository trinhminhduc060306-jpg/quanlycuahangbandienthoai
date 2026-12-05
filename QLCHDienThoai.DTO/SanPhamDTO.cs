
using System;

namespace QLCHDienThoai.DTO
{
    public class SanPhamDTO
    {
        public int Id { get; set; }

        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string MaLoai { get; set; }
        public string MaHang { get; set; }
        public string Model { get; set; }

        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public int BaoHanhThang { get; set; }

        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }

        public string RAM { get; set; }
        public string BoNhoTrong { get; set; }
        public string ManHinh { get; set; }
        public string DoPhanGiai { get; set; }
        public string CPU { get; set; }
        public string Camera { get; set; }
        public string DungLuongPin { get; set; }
        public string HeDieuHanh { get; set; }
        public string MauSac { get; set; }
        public string MoTa { get; set; }
    }
}
