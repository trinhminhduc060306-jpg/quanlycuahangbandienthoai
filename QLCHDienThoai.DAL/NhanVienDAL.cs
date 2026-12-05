using System;
using System.Data;
using System.Data.SqlClient;
using QLCHDienThoai.DTO;

namespace QLCHDienThoai.DAL
{
    public class NhanVienDAL
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QLCHDienThoai;
              Integrated Security=True";

        // Lấy danh sách nhân viên
        public DataTable GetAll()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MaNV, HoTen, SDT, Email, DiaChi,
                           NgaySinh, ChucVu, TrangThai
                    FROM NhanVien";

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        // Thêm nhân viên
        public bool Insert(NhanVienDTO nv)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO NhanVien
                    (MaNV, HoTen, SDT, Email, DiaChi,
                     NgaySinh, ChucVu, TrangThai)
                    VALUES
                    (@MaNV, @HoTen, @SDT, @Email, @DiaChi,
                     @NgaySinh, @ChucVu, @TrangThai)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    AddParameters(cmd, nv);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Cập nhật nhân viên
        public bool Update(NhanVienDTO nv)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE NhanVien
                    SET HoTen = @HoTen,
                        SDT = @SDT,
                        Email = @Email,
                        DiaChi = @DiaChi,
                        NgaySinh = @NgaySinh,
                        ChucVu = @ChucVu,
                        TrangThai = @TrangThai
                    WHERE MaNV = @MaNV";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    AddParameters(cmd, nv);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Xóa nhân viên
        public bool Delete(string maNV)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query =
                    "DELETE FROM NhanVien WHERE MaNV = @MaNV";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@MaNV", SqlDbType.NVarChar, 20)
                        .Value = maNV;

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Tìm kiếm nhân viên
        public DataTable Search(string keyword)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MaNV, HoTen, SDT, Email, DiaChi,
                           NgaySinh, ChucVu, TrangThai
                    FROM NhanVien
                    WHERE MaNV LIKE @Keyword
                       OR HoTen LIKE @Keyword
                       OR SDT LIKE @Keyword
                       OR ChucVu LIKE @Keyword";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100)
                        .Value = "%" + keyword + "%";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // Thêm tham số cho câu lệnh SQL
        private void AddParameters(SqlCommand cmd, NhanVienDTO nv)
        {
            cmd.Parameters.Add("@MaNV", SqlDbType.NVarChar, 20)
                .Value = nv.MaNV;

            cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100)
                .Value = nv.HoTen;

            cmd.Parameters.Add("@SDT", SqlDbType.NVarChar, 15)
                .Value = (object)nv.SDT ?? DBNull.Value;

            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100)
                .Value = (object)nv.Email ?? DBNull.Value;

            cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 255)
                .Value = (object)nv.DiaChi ?? DBNull.Value;

            cmd.Parameters.Add("@NgaySinh", SqlDbType.Date)
                .Value = (object)nv.NgaySinh ?? DBNull.Value;

            cmd.Parameters.Add("@ChucVu", SqlDbType.NVarChar, 50)
                .Value = (object)nv.ChucVu ?? DBNull.Value;

            cmd.Parameters.Add("@TrangThai", SqlDbType.Bit)
                .Value = nv.TrangThai;
        }
    }
}