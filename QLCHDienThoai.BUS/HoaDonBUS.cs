using System;
using System.Data;
using System.Collections.Generic;
using QLCHDienThoai.DTO;
using QLCHDienThoai.DAL;
using QLCHDienThoai.BUS.Interfaces;

namespace QLCHDienThoai.BUS
{
    public class HoaDonBUS : IHoaDonService
    {
        private readonly HoaDonDAL dal = new HoaDonDAL();

        public DataTable GetKhachHang()
        {
            return dal.GetKhachHang();
        }

        public DataTable GetNhanVien()
        {
            return dal.GetNhanVien();
        }

        public DataTable GetSanPham()
        {
            return dal.GetSanPham();
        }

        public DataTable GetDanhSachHoaDon()
        {
            return dal.GetDanhSachHoaDon();
        }

        public DataTable GetChiTietHoaDon(string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD))
                throw new Exception("Mã hóa đơn không được để trống!");

            return dal.GetChiTietHoaDon(maHD);
        }

        public decimal TinhTongTien(string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD))
                throw new Exception("Mã hóa đơn không được để trống!");

            return dal.TinhTongTien(maHD);
        }

        public bool ThanhToan(
            HoaDonDTO hoaDon,
            List<ChiTietHoaDonDTO> chiTiet)
        {
            if (hoaDon == null)
                throw new Exception("Thông tin hóa đơn không hợp lệ!");

            if (string.IsNullOrWhiteSpace(hoaDon.MaHD))
                throw new Exception("Mã hóa đơn không được để trống!");

            if (string.IsNullOrWhiteSpace(hoaDon.MaKH))
                throw new Exception("Vui lòng chọn khách hàng!");

            if (string.IsNullOrWhiteSpace(hoaDon.MaNV))
                throw new Exception("Vui lòng chọn nhân viên!");

            if (chiTiet == null || chiTiet.Count == 0)
                throw new Exception("Hóa đơn chưa có sản phẩm!");

            foreach (ChiTietHoaDonDTO ct in chiTiet)
            {
                if (ct.SoLuong <= 0)
                    throw new Exception("Số lượng phải lớn hơn 0!");

                if (ct.DonGia < 0)
                    throw new Exception("Đơn giá không hợp lệ!");

                ct.ThanhTien = ct.SoLuong * ct.DonGia;
                ct.MaHD = hoaDon.MaHD;
            }

            hoaDon.TongTien = 0;

            foreach (ChiTietHoaDonDTO ct in chiTiet)
                hoaDon.TongTien += ct.ThanhTien;

            if (hoaDon.GiamGia < 0)
                throw new Exception("Giảm giá không hợp lệ!");

            if (hoaDon.GiamGia > hoaDon.TongTien)
                throw new Exception("Giảm giá không được lớn hơn tổng tiền!");

            hoaDon.ThanhTien =
                hoaDon.TongTien - hoaDon.GiamGia;

            return dal.ThanhToan(hoaDon, chiTiet);
        }
        public decimal TinhTienThua(decimal tienKhachDua, decimal thanhTien)
        {
            if (tienKhachDua < thanhTien)
            {
                return 0;
            }

            return tienKhachDua - thanhTien;
        }
        public bool KiemTraTienMat(decimal tienKhachDua, decimal thanhTien)
        {
            return tienKhachDua >= thanhTien;
        }
    }
}