using System;
using System.Data;
using System.Data.SqlClient;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.DAL
{
    public class KhachHangDAL
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QLCHDienThoai;
              Integrated Security=True";

        public DataTable GetAll()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MaKH, HoTen, SDT, Email, DiaChi, NgayTao
                    FROM KhachHang";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public bool Insert(KhachHangDTO kh)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO KhachHang
                    (MaKH, HoTen, SDT, Email, DiaChi, NgayTao)
                    VALUES
                    (@MaKH, @HoTen, @SDT, @Email, @DiaChi, @NgayTao)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    AddParameters(cmd, kh);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Update(KhachHangDTO kh)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE KhachHang
                    SET HoTen = @HoTen,
                        SDT = @SDT,
                        Email = @Email,
                        DiaChi = @DiaChi
                    WHERE MaKH = @MaKH";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    AddParameters(cmd, kh);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Delete(string maKH)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM KhachHang WHERE MaKH = @MaKH";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable Search(string keyword)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MaKH, HoTen, SDT, Email, DiaChi, NgayTao
                    FROM KhachHang
                    WHERE MaKH LIKE @Keyword
                       OR HoTen LIKE @Keyword
                       OR SDT LIKE @Keyword
                       OR Email LIKE @Keyword";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        private void AddParameters(SqlCommand cmd, KhachHangDTO kh)
        {
            cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
            cmd.Parameters.AddWithValue("@HoTen", kh.HoTen);
            cmd.Parameters.AddWithValue("@SDT",
                string.IsNullOrEmpty(kh.SDT) ? (object)DBNull.Value : kh.SDT);
            cmd.Parameters.AddWithValue("@Email",
                string.IsNullOrEmpty(kh.Email) ? (object)DBNull.Value : kh.Email);
            cmd.Parameters.AddWithValue("@DiaChi",
                string.IsNullOrEmpty(kh.DiaChi) ? (object)DBNull.Value : kh.DiaChi);
            cmd.Parameters.AddWithValue("@NgayTao", kh.NgayTao);
        }
    }
}