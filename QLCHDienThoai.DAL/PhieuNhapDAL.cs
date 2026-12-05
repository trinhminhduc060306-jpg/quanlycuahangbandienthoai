using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.DAL
{
    public class PhieuNhapDAL
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QLCHDienThoai;
              Integrated Security=True";

        public DataTable GetAll()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MaPN, MaNCC, MaNV, NgayNhap,
                           TongTien, GhiChu
                    FROM PhieuNhap";

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public bool Insert(
            PhieuNhapDTO pn,
            List<ChiTietPhieuNhapDTO> chiTiet)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlTransaction transaction =
                    conn.BeginTransaction())
                {
                    try
                    {
                        string queryPhieuNhap = @"
                            INSERT INTO PhieuNhap
                            (MaPN, MaNCC, MaNV, NgayNhap,
                             TongTien, GhiChu)
                            VALUES
                            (@MaPN, @MaNCC, @MaNV, @NgayNhap,
                             @TongTien, @GhiChu)";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                queryPhieuNhap, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@MaPN", pn.MaPN);

                            cmd.Parameters.AddWithValue(
                                "@MaNCC", pn.MaNCC);

                            cmd.Parameters.AddWithValue(
                                "@MaNV", pn.MaNV);

                            cmd.Parameters.AddWithValue(
                                "@NgayNhap", pn.NgayNhap);

                            cmd.Parameters.AddWithValue(
                                "@TongTien", pn.TongTien);

                            cmd.Parameters.AddWithValue(
                                "@GhiChu",
                                string.IsNullOrWhiteSpace(pn.GhiChu)
                                    ? (object)DBNull.Value
                                    : pn.GhiChu);

                            cmd.ExecuteNonQuery();
                        }

                        string queryChiTiet = @"
                            INSERT INTO ChiTietPhieuNhap
                            (MaPN, MaSP, SoLuong, DonGia, ThanhTien)
                            VALUES
                            (@MaPN, @MaSP, @SoLuong,
                             @DonGia, @ThanhTien)";

                        foreach (ChiTietPhieuNhapDTO ct in chiTiet)
                        {
                            using (SqlCommand cmd =
                                new SqlCommand(
                                    queryChiTiet, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@MaPN", pn.MaPN);

                                cmd.Parameters.AddWithValue(
                                    "@MaSP", ct.MaSP);

                                cmd.Parameters.AddWithValue(
                                    "@SoLuong", ct.SoLuong);

                                cmd.Parameters.AddWithValue(
                                    "@DonGia", ct.DonGia);

                                cmd.Parameters.AddWithValue(
                                    "@ThanhTien", ct.ThanhTien);

                                cmd.ExecuteNonQuery();
                            }
                            string queryUpdateKho = @"
    UPDATE SanPham
    SET SoLuongTon = SoLuongTon + @SoLuong
    WHERE MaSP = @MaSP";

                            using (SqlCommand cmdUpdate =
                                new SqlCommand(queryUpdateKho, conn, transaction))
                            {
                                cmdUpdate.Parameters.AddWithValue(
                                    "@SoLuong", ct.SoLuong);

                                cmdUpdate.Parameters.AddWithValue(
                                    "@MaSP", ct.MaSP);

                                int rowsAffected = cmdUpdate.ExecuteNonQuery();

                                if (rowsAffected == 0)
                                {
                                    throw new Exception(
                                        "Không tìm thấy sản phẩm: " + ct.MaSP);
                                }
                            }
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
        public DataTable GetNhaCungCap()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaNCC, TenNCC FROM NhaCungCap";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public DataTable GetNhanVien()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaNV, HoTen FROM NhanVien";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public DataTable GetSanPham()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT MaSP, TenSP, GiaNhap, SoLuongTon
            FROM SanPham
            WHERE TrangThai = 1";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public DataTable GetChiTiet(string maPN)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MaPN, MaSP, SoLuong,
                           DonGia, ThanhTien
                    FROM ChiTietPhieuNhap
                    WHERE MaPN = @MaPN";

                using (SqlCommand cmd =
                    new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaPN", maPN);

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }
    }
}