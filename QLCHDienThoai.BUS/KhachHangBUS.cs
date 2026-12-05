using System.Data;
using QLCHDienThoai.DAL;
using QLCHDienThoai.DTO;
using QLCHDienThoai.BUS.Interfaces;

namespace QLCHDienThoai.BUS
{
    public class KhachHangBUS : IKhachHangService
    {
        private readonly KhachHangDAL dal = new KhachHangDAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public bool Insert(KhachHangDTO kh)
        {
            return dal.Insert(kh);
        }

        public bool Update(KhachHangDTO kh)
        {
            return dal.Update(kh);
        }

        public bool Delete(string maKH)
        {
            return dal.Delete(maKH);
        }

        public DataTable Search(string keyword)
        {
            return dal.Search(keyword);
        }
    }
}