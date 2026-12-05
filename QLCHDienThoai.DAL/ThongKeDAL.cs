
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QLCHDienThoai.DAL
{
    public class ThongKeDAL
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QLCHDienThoai;Integrated Security=True";

        private SqlDataAdapter TaoAdapter(
            string sql, SqlConnection conn,
            DateTime tuNgay, DateTime denNgay)
        {
            SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);

            adapter.SelectCommand.Parameters.Add(
                "@TuNgay", SqlDbType.DateTime2).Value = tuNgay.Date;

            adapter.SelectCommand.Parameters.Add(
                "@DenNgay", SqlDbType.DateTime2).Value = denNgay.Date;

            return adapter;
        }


        public DataTable GetTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            using SqlConnection conn = new SqlConnection(connectionString);

            string sql = @"
        SELECT
            (
                SELECT ISNULL(SUM(ThanhTien), 0)
                FROM HoaDon
                WHERE TrangThai = N'Đã thanh toán'
                    AND NgayLap >= @TuNgay
                    AND NgayLap < DATEADD(DAY, 1, @DenNgay)
            ) AS TongDoanhThu,

            (
                SELECT COUNT(*)
                FROM HoaDon
                WHERE TrangThai = N'Đã thanh toán'
                    AND NgayLap >= @TuNgay
                    AND NgayLap < DATEADD(DAY, 1, @DenNgay)
            ) AS SoHoaDon,

            (
                SELECT ISNULL(SUM(ct.SoLuong), 0)
                FROM ChiTietHoaDon ct
                INNER JOIN HoaDon hd ON ct.MaHD = hd.MaHD
                WHERE hd.TrangThai = N'Đã thanh toán'
                    AND hd.NgayLap >= @TuNgay
                    AND hd.NgayLap < DATEADD(DAY, 1, @DenNgay)
            ) AS SoSanPhamBan,

            (
                SELECT ISNULL(SUM(SoLuongTon), 0)
                FROM SanPham
            ) AS TongTonKho;
    ";

            using SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);

            adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
            adapter.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            return dt;
        }


        public DataTable GetDoanhThuTheoThang(
            DateTime tuNgay, DateTime denNgay)
        {
            using SqlConnection conn =
                new SqlConnection(connectionString);

            string sql = @"
                SELECT
                    MONTH(NgayLap) AS Thang,
                    YEAR(NgayLap) AS Nam,
                    SUM(ThanhTien) AS DoanhThu
                FROM HoaDon
                WHERE TrangThai = N'Đã thanh toán'
                    AND NgayLap >= @TuNgay
                    AND NgayLap < DATEADD(DAY, 1, @DenNgay)
                GROUP BY YEAR(NgayLap), MONTH(NgayLap)
                ORDER BY Nam, Thang;
            ";

            using SqlDataAdapter adapter =
                TaoAdapter(sql, conn, tuNgay, denNgay);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            return dt;
        }

        public DataTable GetTopSanPham(
            DateTime tuNgay, DateTime denNgay)
        {
            using SqlConnection conn =
                new SqlConnection(connectionString);

            string sql = @"
                SELECT TOP 5
                    sp.TenSP AS TenSP,
                    SUM(ct.SoLuong) AS SoLuongBan
                FROM ChiTietHoaDon ct
                INNER JOIN HoaDon hd ON ct.MaHD = hd.MaHD
                INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
                WHERE hd.TrangThai = N'Đã thanh toán'
                    AND hd.NgayLap >= @TuNgay
                    AND hd.NgayLap < DATEADD(DAY, 1, @DenNgay)
                GROUP BY sp.MaSP, sp.TenSP
                ORDER BY SoLuongBan DESC;
            ";

            using SqlDataAdapter adapter =
                TaoAdapter(sql, conn, tuNgay, denNgay);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            return dt;
        }

        public DataTable GetNhapBanTheoThang(
            DateTime tuNgay, DateTime denNgay)
        {
            using SqlConnection conn =
                new SqlConnection(connectionString);

            string sql = @"
                SELECT
                    x.Nam,
                    x.Thang,
                    SUM(x.SoLuongNhap) AS SoLuongNhap,
                    SUM(x.SoLuongBan) AS SoLuongBan
                FROM
                (
                    SELECT
                        YEAR(pn.NgayNhap) AS Nam,
                        MONTH(pn.NgayNhap) AS Thang,
                        SUM(ct.SoLuong) AS SoLuongNhap,
                        0 AS SoLuongBan
                    FROM PhieuNhap pn
                    INNER JOIN ChiTietPhieuNhap ct
                        ON pn.MaPN = ct.MaPN
                    WHERE pn.NgayNhap >= @TuNgay
                        AND pn.NgayNhap < DATEADD(DAY, 1, @DenNgay)
                    GROUP BY YEAR(pn.NgayNhap), MONTH(pn.NgayNhap)

                    UNION ALL

                    SELECT
                        YEAR(hd.NgayLap) AS Nam,
                        MONTH(hd.NgayLap) AS Thang,
                        0 AS SoLuongNhap,
                        SUM(ct.SoLuong) AS SoLuongBan
                    FROM HoaDon hd
                    INNER JOIN ChiTietHoaDon ct
                        ON hd.MaHD = ct.MaHD
                    WHERE hd.TrangThai = N'Đã thanh toán'
                        AND hd.NgayLap >= @TuNgay
                        AND hd.NgayLap < DATEADD(DAY, 1, @DenNgay)
                    GROUP BY YEAR(hd.NgayLap), MONTH(hd.NgayLap)
                ) x
                GROUP BY x.Nam, x.Thang
                ORDER BY x.Nam, x.Thang;
            ";

            using SqlDataAdapter adapter =
                TaoAdapter(sql, conn, tuNgay, denNgay);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            return dt;
        }
    }
}
