
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using QLCHDienThoai.DAL;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.BUS
{
    public class TaiKhoanQuanTriBUS
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();

        public List<TaiKhoanDTO> LayDanhSach()
        {
            return dal.LayDanhSach();
        }

        private string MaHoaMatKhau(string matKhau)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(matKhau);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();

                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }

        private bool VaiTroHopLe(string vaiTro)
        {
            return vaiTro == "Admin" ||
                   vaiTro == "NhanVien" ||
                   vaiTro == "QuanLy" ||
                   vaiTro == "NhanVienKho";
        }

        public bool Them(string tenDangNhap, string matKhau,
                         string maNV, string vaiTro)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new Exception("Ten dang nhap khong duoc de trong!");

            if (string.IsNullOrWhiteSpace(matKhau))
                throw new Exception("Mat khau khong duoc de trong!");

            if (matKhau.Length < 6)
                throw new Exception("Mat khau phai co it nhat 6 ky tu!");

            if (!VaiTroHopLe(vaiTro))
                throw new Exception("Vai tro khong hop le!");

            if (dal.KiemTraTenDangNhap(tenDangNhap.Trim()))
                throw new Exception("Ten dang nhap da ton tai!");

            TaiKhoanDTO tk = new TaiKhoanDTO
            {
                TenDangNhap = tenDangNhap.Trim(),
                MatKhauHash = MaHoaMatKhau(matKhau),
                MaNV = string.IsNullOrWhiteSpace(maNV) ? null : maNV.Trim(),
                VaiTro = vaiTro,
                TrangThai = true
            };

            return dal.Them(tk);
        }

        public bool Sua(int maTK, string maNV, string vaiTro)
        {
            if (maTK <= 0)
                throw new Exception("Ma tai khoan khong hop le!");

            if (!VaiTroHopLe(vaiTro))
                throw new Exception("Vai tro khong hop le!");

            TaiKhoanDTO tk = new TaiKhoanDTO
            {
                MaTK = maTK,
                MaNV = string.IsNullOrWhiteSpace(maNV) ? null : maNV.Trim(),
                VaiTro = vaiTro
            };

            return dal.Sua(tk);
        }

        public bool DoiTrangThai(int maTK, bool trangThai)
        {
            if (maTK <= 0)
                throw new Exception("Ma tai khoan khong hop le!");

            return dal.DoiTrangThai(maTK, trangThai);
        }
    }
}
