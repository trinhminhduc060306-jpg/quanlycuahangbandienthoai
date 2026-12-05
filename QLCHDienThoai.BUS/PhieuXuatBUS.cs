
using System;
using System.Data;
using QLCHDienThoai.DAL;

namespace QLCHDienThoai.BUS
{
    public class PhieuXuatBUS
    {
        private readonly PhieuXuatDAL dal = new PhieuXuatDAL();

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSach();
        }

        public DataTable LayChiTiet(string maPX)
        {
            if (string.IsNullOrWhiteSpace(maPX))
                throw new Exception("Vui long chon phieu xuat");

            return dal.LayChiTiet(maPX);
        }

        public bool XacNhan(string maPX, string maNV)
        {
            if (string.IsNullOrWhiteSpace(maPX))
                throw new Exception("Ma phieu xuat khong hop le");

            if (string.IsNullOrWhiteSpace(maNV))
                throw new Exception("Khong xac dinh duoc nhan vien kho");

            return dal.XacNhan(maPX, maNV);
        }

        public bool Huy(string maPX)
        {
            if (string.IsNullOrWhiteSpace(maPX))
                throw new Exception("Ma phieu xuat khong hop le");

            return dal.Huy(maPX);
        }
    }
}
