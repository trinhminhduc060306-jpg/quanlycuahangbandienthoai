using System;
using System.Data;
using QLCHDienThoai.DAL;
using QLCHDienThoai.DTO;
using QLCHDienThoai.BUS.Interfaces;

namespace QLCHDienThoai.BUS
{
    public class NhanVienBUS : INhanVienService
    {
        private NhanVienDAL dal = new NhanVienDAL();

        // Lấy danh sách nhân viên
        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        // Thêm nhân viên
        public bool ThemNhanVien(NhanVienDTO nv)
        {
            if (nv == null)
                return false;

            if (string.IsNullOrWhiteSpace(nv.MaNV) ||
                string.IsNullOrWhiteSpace(nv.HoTen))
                return false;

            return dal.Insert(nv);
        }

        // Sửa nhân viên
        public bool SuaNhanVien(NhanVienDTO nv)
        {
            if (nv == null)
                return false;

            if (string.IsNullOrWhiteSpace(nv.MaNV) ||
                string.IsNullOrWhiteSpace(nv.HoTen))
                return false;

            return dal.Update(nv);
        }

        // Xóa nhân viên
        public bool XoaNhanVien(string maNV)
        {
            if (string.IsNullOrWhiteSpace(maNV))
                return false;

            return dal.Delete(maNV);
        }

        // Tìm kiếm nhân viên
        public DataTable TimKiemNhanVien(string keyword)
        {
            return dal.Search(keyword ?? "");
        }
    }
}