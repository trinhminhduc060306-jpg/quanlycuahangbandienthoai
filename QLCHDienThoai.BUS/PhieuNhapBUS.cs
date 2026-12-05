using System;
using System.Collections.Generic;
using System.Data;
using QLCHDienThoai.BUS.Interfaces;
using QLCHDienThoai.DAL;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.BUS
{
    public class PhieuNhapBUS : IPhieuNhapService
    {
        private readonly PhieuNhapDAL dal =
            new PhieuNhapDAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public DataTable GetChiTiet(string maPN)
        {
            return dal.GetChiTiet(maPN);
        }

        public bool Insert(
            PhieuNhapDTO pn,
            List<ChiTietPhieuNhapDTO> chiTiet)
        {
            if (pn == null)
                throw new ArgumentNullException(nameof(pn));

            if (string.IsNullOrWhiteSpace(pn.MaPN))
                throw new Exception("Mã phiếu nhập không được để trống!");

            if (string.IsNullOrWhiteSpace(pn.MaNCC))
                throw new Exception("Vui lòng chọn nhà cung cấp!");

            if (string.IsNullOrWhiteSpace(pn.MaNV))
                throw new Exception("Vui lòng chọn nhân viên!");

            if (chiTiet == null || chiTiet.Count == 0)
                throw new Exception("Phiếu nhập phải có sản phẩm!");

            foreach (ChiTietPhieuNhapDTO ct in chiTiet)
            {
                if (ct.SoLuong <= 0)
                    throw new Exception(
                        "Số lượng sản phẩm phải lớn hơn 0!");

                if (ct.DonGia < 0)
                    throw new Exception(
                        "Đơn giá không được âm!");
            }

            pn.TongTien = 0;

            foreach (ChiTietPhieuNhapDTO ct in chiTiet)
            {
                pn.TongTien += ct.ThanhTien;
            }

            return dal.Insert(pn, chiTiet);
        }
        public DataTable GetNhaCungCap()
        {
            return dal.GetNhaCungCap();
        }

        public DataTable GetNhanVien()
        {
            return dal.GetNhanVien();
        }

        public DataTable GetSanPham()
        {
            return dal.GetSanPham();
        }
    }
}