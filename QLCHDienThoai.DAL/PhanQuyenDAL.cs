using Microsoft.Data.SqlClient;

namespace QLCHDienThoai.DAL
{
    public class PhanQuyenDAL
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QLCHDienThoai;Integrated Security=True";

        public bool KiemTraQuyen(string tenVaiTro, string maChucNang)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT DuocPhep
                               FROM PhanQuyen
                               WHERE TenVaiTro = @TenVaiTro
                               AND MaChucNang = @MaChucNang";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TenVaiTro", tenVaiTro);
                    cmd.Parameters.AddWithValue("@MaChucNang", maChucNang);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    return result != null && Convert.ToBoolean(result);
                }
            }
        }
    }
}