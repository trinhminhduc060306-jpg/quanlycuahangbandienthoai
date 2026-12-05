
using System;
using System.Collections.Generic;

namespace QLCHDienThoai.BUS
{
    public static class PhanQuyenBUS
    {
        private static readonly Dictionary<string, HashSet<string>> Quyen =
            new Dictionary<string, HashSet<string>>(
                StringComparer.OrdinalIgnoreCase)
        {
            {
                "Admin",
                new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "SANPHAM_XEM", "SANPHAM_THEM", "SANPHAM_SUA", "SANPHAM_XOA",
                    "KHACHHANG_XEM", "HOADON_TAO", "HOADON_XEM",
                    "NHANVIEN_XEM", "KHO_XEM", "NHAPHANG_XEM",
                    "XUATKHO_XEM", "BAOCAO_XEM",
                    "TAIKHOAN_QUANLY", "PHANQUYEN_QUANLY"
                }
            },
            {
                "QuanLy",
                new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "SANPHAM_XEM", "SANPHAM_THEM", "SANPHAM_SUA", "SANPHAM_XOA",
                    "KHACHHANG_XEM", "HOADON_TAO", "HOADON_XEM",
                    "NHANVIEN_XEM", "KHO_XEM", "NHAPHANG_XEM",
                    "XUATKHO_XEM", "BAOCAO_XEM"
                }
            },
            {
                "NhanVien",
                new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "SANPHAM_XEM", "KHACHHANG_XEM",
                    "HOADON_TAO", "HOADON_XEM"
                }
            },
            {
                "NhanVienKho",
                new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "SANPHAM_XEM", "KHO_XEM",
                    "NHAPHANG_XEM", "XUATKHO_XEM"
                }
            }
        };

        public static bool KiemTraQuyen(string vaiTro, string maChucNang)
        {
            if (string.IsNullOrWhiteSpace(vaiTro) ||
                string.IsNullOrWhiteSpace(maChucNang))
                return false;

            return Quyen.ContainsKey(vaiTro) &&
                   Quyen[vaiTro].Contains(maChucNang);
        }
    }
}
