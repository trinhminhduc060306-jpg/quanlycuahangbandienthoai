using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.DAL
{
    public class HoaDonDAL
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QLCHDienThoai;
              Integrated Security=True";

        // Lấy danh sách khách hàng
        public DataTable GetKhachHang()
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                string sql =
                    "SELECT MaKH, HoTen FROM KhachHang";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        // Lấy danh sách nhân viên
        public DataTable GetNhanVien()
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                string sql =
                    "SELECT MaNV, HoTen FROM NhanVien";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        // Lấy danh sách sản phẩm
        public DataTable GetSanPham()
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT MaSP, TenSP, GiaBan, SoLuongTon
                    FROM SanPham
                    WHERE TrangThai = 1
                      AND SoLuongTon > 0";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        // Lấy danh sách hóa đơn
        public DataTable GetDanhSachHoaDon()
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT MaHD, MaKH, MaNV, NgayLap,
                           TongTien, GiamGia, ThanhTien, TrangThai
                    FROM HoaDon";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        // Lấy chi tiết hóa đơn
        public DataTable GetChiTietHoaDon(string maHD)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT ct.MaSP, sp.TenSP,
                           ct.SoLuong, ct.DonGia, ct.ThanhTien
                    FROM ChiTietHoaDon ct
                    INNER JOIN SanPham sp
                        ON ct.MaSP = sp.MaSP
                    WHERE ct.MaHD = @MaHD";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, conn);

                adapter.SelectCommand.Parameters.Add(
                    "@MaHD", SqlDbType.NVarChar, 20).Value = maHD;

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        // Tính tổng tiền bằng SQL Function
        public decimal TinhTongTien(string maHD)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT dbo.fn_TinhTongTienHoaDon(@MaHD)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.Add(
                    "@MaHD", SqlDbType.NVarChar, 20).Value = maHD;

                conn.Open();

                object result = cmd.ExecuteScalar();

                return result == DBNull.Value
                    ? 0
                    : Convert.ToDecimal(result);
            }
        }

        public bool ThanhToan(
            HoaDonDTO hoaDon,
            List<ChiTietHoaDonDTO> chiTiet)
        {
            string maPX = "PX" + Guid.NewGuid()
                .ToString("N").Substring(0, 18).ToUpper();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlHoaDon = @"
                    INSERT INTO HoaDon
                    (
                        MaHD, MaKH, MaNV, NgayLap,
                        TongTien, GiamGia, ThanhTien,
                        TrangThai, PhuongThucThanhToan
                    )
                    VALUES
                    (
                        @MaHD, @MaKH, @MaNV, @NgayLap,
                        @TongTien, @GiamGia, @ThanhTien,
                        @TrangThai, @PhuongThucThanhToan
                    )";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlHoaDon, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaHD", SqlDbType.NVarChar, 20)
                                .Value = hoaDon.MaHD;

                            cmd.Parameters.Add("@MaKH", SqlDbType.NVarChar, 20)
                                .Value = string.IsNullOrWhiteSpace(hoaDon.MaKH)
                                    ? (object)DBNull.Value : hoaDon.MaKH;

                            cmd.Parameters.Add("@MaNV", SqlDbType.NVarChar, 20)
                                .Value = hoaDon.MaNV;

                            cmd.Parameters.Add("@NgayLap", SqlDbType.DateTime2)
                                .Value = hoaDon.NgayLap;

                            SqlParameter tongTien = cmd.Parameters.Add(
                                "@TongTien", SqlDbType.Decimal);
                            tongTien.Precision = 18;
                            tongTien.Scale = 2;
                            tongTien.Value = hoaDon.TongTien;

                            SqlParameter giamGia = cmd.Parameters.Add(
                                "@GiamGia", SqlDbType.Decimal);
                            giamGia.Precision = 18;
                            giamGia.Scale = 2;
                            giamGia.Value = hoaDon.GiamGia;

                            SqlParameter thanhTien = cmd.Parameters.Add(
                                "@ThanhTien", SqlDbType.Decimal);
                            thanhTien.Precision = 18;
                            thanhTien.Scale = 2;
                            thanhTien.Value = hoaDon.ThanhTien;

                            cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30)
                                .Value = hoaDon.TrangThai;

                            cmd.Parameters.Add(
                                "@PhuongThucThanhToan", SqlDbType.NVarChar, 20)
                                .Value = hoaDon.PhuongThucThanhToan;

                            cmd.ExecuteNonQuery();
                        }

                        // Them chi tiet hoa don, chua tru ton kho
                        foreach (ChiTietHoaDonDTO ct in chiTiet)
                        {
                            string sqlChiTiet = @"
                        INSERT INTO ChiTietHoaDon
                        (
                            MaHD, MaSP, SoLuong, DonGia, ThanhTien
                        )
                        VALUES
                        (
                            @MaHD, @MaSP, @SoLuong, @DonGia, @ThanhTien
                        )";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlChiTiet, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaHD", SqlDbType.NVarChar, 20)
                                    .Value = hoaDon.MaHD;

                                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20)
                                    .Value = ct.MaSP;

                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = ct.SoLuong;

                                SqlParameter donGia = cmd.Parameters.Add(
                                    "@DonGia", SqlDbType.Decimal);
                                donGia.Precision = 18;
                                donGia.Scale = 2;
                                donGia.Value = ct.DonGia;

                                SqlParameter thanhTienCT = cmd.Parameters.Add(
                                    "@ThanhTien", SqlDbType.Decimal);
                                thanhTienCT.Precision = 18;
                                thanhTienCT.Scale = 2;
                                thanhTienCT.Value = ct.ThanhTien;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Kiem tra tong so luong can xuat
                        string sqlKiemTraTon = @"
                    IF EXISTS
                    (
                        SELECT 1
                        FROM
                        (
                            SELECT MaSP, SUM(SoLuong) AS TongSoLuong
                            FROM ChiTietHoaDon
                            WHERE MaHD = @MaHD
                            GROUP BY MaSP
                        ) ct
                        LEFT JOIN SanPham sp ON ct.MaSP = sp.MaSP
                        WHERE sp.MaSP IS NULL
                           OR sp.TrangThai <> 1
                           OR sp.SoLuongTon < ct.TongSoLuong
                    )
                    THROW 50001, N'San pham khong du ton kho hoac khong hoat dong.', 1;";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlKiemTraTon, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaHD", SqlDbType.NVarChar, 20)
                                .Value = hoaDon.MaHD;

                            cmd.ExecuteNonQuery();
                        }

                        // Tu dong tao phieu xuat cho hoa don
                        string sqlTaoPhieuXuat = @"
                    INSERT INTO PhieuXuat
                    (
                        MaPX, MaHD, MaNV, NgayXuat,
                        TongTien, GhiChu, TrangThai, TrangThaiXuat
                    )
                    VALUES
                    (
                        @MaPX, @MaHD, NULL, SYSDATETIME(),
                        @TongTien, NULL, 1, N'Cho xuat'
                    );

                    INSERT INTO ChiTietPhieuXuat
                    (
                        MaPX, MaSP, SoLuong, DonGia, ThanhTien
                    )
                    SELECT
                        @MaPX, MaSP, SoLuong, DonGia, ThanhTien
                    FROM ChiTietHoaDon
                    WHERE MaHD = @MaHD;";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlTaoPhieuXuat, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20)
                                .Value = maPX;

                            cmd.Parameters.Add("@MaHD", SqlDbType.NVarChar, 20)
                                .Value = hoaDon.MaHD;

                            SqlParameter tongTien = cmd.Parameters.Add(
                                "@TongTien", SqlDbType.Decimal);
                            tongTien.Precision = 18;
                            tongTien.Scale = 2;
                            tongTien.Value = hoaDon.ThanhTien;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable TimKiemHoaDon(
    string maHD,
    string tenKH,
    int? thang,
    int? nam,
    DateTime? tuNgay,
    DateTime? denNgay)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                string sql = @"
            SELECT
                hd.MaHD,
                kh.HoTen AS TenKhachHang,
                nv.HoTen AS TenNhanVien,
                hd.NgayLap,
                hd.TongTien,
                hd.GiamGia,
                hd.ThanhTien,
                hd.PhuongThucThanhToan,
                hd.TrangThai
            FROM HoaDon hd
            LEFT JOIN KhachHang kh
                ON hd.MaKH = kh.MaKH
            LEFT JOIN NhanVien nv
                ON hd.MaNV = nv.MaNV
            WHERE
                (@MaHD = '' OR hd.MaHD LIKE @TimMaHD)
                AND (@TenKH = '' OR kh.HoTen LIKE @TimTenKH)
                AND (@Thang IS NULL OR MONTH(hd.NgayLap) = @Thang)
                AND (@Nam IS NULL OR YEAR(hd.NgayLap) = @Nam)
                AND (@TuNgay IS NULL OR hd.NgayLap >= @TuNgay)
                AND (@DenNgay IS NULL OR hd.NgayLap < DATEADD(DAY, 1, @DenNgay))
            ORDER BY hd.NgayLap DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaHD", SqlDbType.NVarChar, 20)
                        .Value = maHD ?? "";

                    cmd.Parameters.Add("@TimMaHD", SqlDbType.NVarChar, 50)
                        .Value = "%" + (maHD ?? "") + "%";

                    cmd.Parameters.Add("@TenKH", SqlDbType.NVarChar, 100)
                        .Value = tenKH ?? "";

                    cmd.Parameters.Add("@TimTenKH", SqlDbType.NVarChar, 150)
                        .Value = "%" + (tenKH ?? "") + "%";

                    cmd.Parameters.Add("@Thang", SqlDbType.Int)
                        .Value = (object)thang ?? DBNull.Value;

                    cmd.Parameters.Add("@Nam", SqlDbType.Int)
                        .Value = (object)nam ?? DBNull.Value;

                    cmd.Parameters.Add("@TuNgay", SqlDbType.DateTime2)
                        .Value = (object)tuNgay ?? DBNull.Value;

                    cmd.Parameters.Add("@DenNgay", SqlDbType.DateTime2)
                        .Value = (object)denNgay ?? DBNull.Value;

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }

                    return dt;
                }
            }
        }
    }
}