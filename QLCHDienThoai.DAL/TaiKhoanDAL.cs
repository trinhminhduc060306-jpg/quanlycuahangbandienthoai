
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.DAL
{
    public class TaiKhoanDAL
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QLCHDienThoai;
              Integrated Security=True";

        private string HashMatKhau(string matKhau)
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

        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau)
        {
            string matKhauHash = HashMatKhau(matKhau);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MaTK, TenDangNhap, MatKhauHash,
                           MaNV, VaiTro, TrangThai
                    FROM TaiKhoan
                    WHERE TenDangNhap = @TenDangNhap
                      AND MatKhauHash = @MatKhauHash
                      AND TrangThai = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                    cmd.Parameters.AddWithValue("@MatKhauHash", matKhauHash);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TaiKhoanDTO
                            {
                                MaTK = Convert.ToInt32(reader["MaTK"]),
                                TenDangNhap = reader["TenDangNhap"].ToString(),
                                MatKhauHash = reader["MatKhauHash"].ToString(),
                                MaNV = reader["MaNV"] == DBNull.Value
                                    ? null
                                    : reader["MaNV"].ToString(),
                                VaiTro = reader["VaiTro"].ToString(),
                                TrangThai = Convert.ToBoolean(reader["TrangThai"])
                            };
                        }
                    }
                }
            }

            return null;
        }

        public List<TaiKhoanDTO> LayDanhSach()
        {
            List<TaiKhoanDTO> danhSach = new List<TaiKhoanDTO>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MaTK, TenDangNhap, MaNV, VaiTro, TrangThai
                    FROM TaiKhoan
                    ORDER BY MaTK";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TaiKhoanDTO tk = new TaiKhoanDTO
                            {
                                MaTK = Convert.ToInt32(reader["MaTK"]),
                                TenDangNhap = reader["TenDangNhap"].ToString(),
                                MaNV = reader["MaNV"] == DBNull.Value
                                    ? null
                                    : reader["MaNV"].ToString(),
                                VaiTro = reader["VaiTro"].ToString(),
                                TrangThai = Convert.ToBoolean(reader["TrangThai"])
                            };

                            danhSach.Add(tk);
                        }
                    }
                }
            }

            return danhSach;
        }

        public bool KiemTraTenDangNhap(string tenDangNhap)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM TaiKhoan
                    WHERE TenDangNhap = @TenDangNhap";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);

                    conn.Open();

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public bool Them(TaiKhoanDTO tk)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO TaiKhoan
                    (TenDangNhap, MatKhauHash, MaNV, VaiTro, TrangThai)
                    VALUES
                    (@TenDangNhap, @MatKhauHash, @MaNV, @VaiTro, @TrangThai)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
                    cmd.Parameters.AddWithValue("@MatKhauHash", tk.MatKhauHash);

                    cmd.Parameters.AddWithValue("@MaNV",
                        string.IsNullOrWhiteSpace(tk.MaNV)
                            ? (object)DBNull.Value
                            : tk.MaNV);

                    cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
                    cmd.Parameters.AddWithValue("@TrangThai", tk.TrangThai);

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sua(TaiKhoanDTO tk)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE TaiKhoan
                    SET MaNV = @MaNV,
                        VaiTro = @VaiTro
                    WHERE MaTK = @MaTK";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", tk.MaTK);

                    cmd.Parameters.AddWithValue("@MaNV",
                        string.IsNullOrWhiteSpace(tk.MaNV)
                            ? (object)DBNull.Value
                            : tk.MaNV);

                    cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro);

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DoiTrangThai(int maTK, bool trangThai)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE TaiKhoan
                    SET TrangThai = @TrangThai
                    WHERE MaTK = @MaTK";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", maTK);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
