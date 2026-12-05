
using System.Data;
using QLCHDienThoai.DAL;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.BUS
{
    public class SanPhamBUS
    {
        private readonly SanPhamDAL dal = new SanPhamDAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public DataTable GetAllLoaiSanPham()
        {
            return dal.GetAllLoaiSanPham();
        }

        public SanPhamDTO GetById(string maSP)
        {
            return dal.GetById(maSP);
        }

        public bool Insert(SanPhamDTO sp)
        {
            if (sp == null) return false;
            return dal.Insert(sp);
        }

        public bool Update(SanPhamDTO sp)
        {
            if (sp == null) return false;
            return dal.Update(sp);
        }

        public bool Delete(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP)) return false;
            return dal.Delete(maSP);
        }

        public DataTable Search(string keyword)
        {
            return dal.Search(keyword ?? "");
        }

        public DataTable GetAlldanhsach()
        {
            return dal.GetAlldanhsach();
        }

        public DataTable TimKiem(string tuKhoa)
        {
            return dal.TimKiem(tuKhoa ?? "");
        }
    }
}
