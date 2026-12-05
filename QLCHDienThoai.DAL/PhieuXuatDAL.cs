
using System;
using System.Data;
using System.Data.SqlClient;

namespace QLCHDienThoai.DAL
{
    public class PhieuXuatDAL
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QLCHDienThoai;Integrated Security=True";

        public DataTable LayDanhSach()
        {
            DataTable dt = new DataTable();

            string sql = @"
                SELECT
                    px.MaPX,
                    px.MaHD,
                    kh.HoTen AS TenKhachHang,
                    px.MaNV,
                    nv.HoTen AS TenNhanVienXuat,
                    px.NgayXuat,
                    px.TongTien,
                    px.GhiChu,
                    px.TrangThaiXuat
                FROM PhieuXuat px
                INNER JOIN HoaDon hd ON px.MaHD = hd.MaHD
                LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                LEFT JOIN NhanVien nv ON px.MaNV = nv.MaNV
                ORDER BY px.NgayXuat DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, conn))
            {
                adapter.Fill(dt);
            }

            return dt;
        }

        public DataTable LayChiTiet(string maPX)
        {
            DataTable dt = new DataTable();

            string sql = @"
                SELECT
                    ct.MaSP,
                    sp.TenSP,
                    ct.SoLuong,
                    ct.DonGia,
                    ct.ThanhTien
                FROM ChiTietPhieuXuat ct
                INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
                WHERE ct.MaPX = @MaPX";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20).Value = maPX;

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public bool XacNhan(string maPX, string maNV)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_PhieuXuat_XacNhan", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20).Value = maPX;
                cmd.Parameters.Add("@MaNV", SqlDbType.NVarChar, 20).Value = maNV;

                conn.Open();

                object result = cmd.ExecuteScalar();

                return result != null && Convert.ToInt32(result) == 1;
            }
        }

        public bool Huy(string maPX)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_PhieuXuat_Huy", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20).Value = maPX;

                conn.Open();

                object result = cmd.ExecuteScalar();

                return result != null && Convert.ToInt32(result) == 1;
            }
        }
    }
}
