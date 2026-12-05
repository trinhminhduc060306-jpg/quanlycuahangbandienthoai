
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QLCHDienThoai.DTO;


namespace QLCHDienThoai.DAL
{
    public class SanPhamDAL
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QLCHDienThoai;Integrated Security=True";

        private DataTable ExecuteTable(string procedure, Action<SqlCommand> addParams = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(procedure, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                addParams?.Invoke(cmd);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        private bool ExecuteNonQuery(string procedure, Action<SqlCommand> addParameters)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(procedure, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (addParameters != null)
                    addParameters(cmd);

                conn.Open();

                object result = cmd.ExecuteScalar();

                return result != null && Convert.ToInt32(result) == 1;
            }
        }

        private void AddParameters(SqlCommand cmd, SanPhamDTO sp)
        {
            cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = sp.MaSP;
            cmd.Parameters.Add("@TenSP", SqlDbType.NVarChar, 150).Value = sp.TenSP;
            cmd.Parameters.Add("@MaLoai", SqlDbType.NVarChar, 10).Value = sp.MaLoai;
            cmd.Parameters.Add("@MaHang", SqlDbType.NVarChar, 10).Value = sp.MaHang;

            cmd.Parameters.Add("@Model", SqlDbType.NVarChar, 100).Value =
                (object)sp.Model ?? DBNull.Value;

            cmd.Parameters.Add("@GiaNhap", SqlDbType.Decimal).Value = sp.GiaNhap;
            cmd.Parameters["@GiaNhap"].Precision = 18;
            cmd.Parameters["@GiaNhap"].Scale = 2;

            cmd.Parameters.Add("@GiaBan", SqlDbType.Decimal).Value = sp.GiaBan;
            cmd.Parameters["@GiaBan"].Precision = 18;
            cmd.Parameters["@GiaBan"].Scale = 2;

            cmd.Parameters.Add("@SoLuongTon", SqlDbType.Int).Value = sp.SoLuongTon;
            cmd.Parameters.Add("@BaoHanhThang", SqlDbType.Int).Value = sp.BaoHanhThang;

            cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 500).Value =
                (object)sp.MoTa ?? DBNull.Value;

            cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = sp.TrangThai;

            cmd.Parameters.Add("@RAM", SqlDbType.NVarChar, 20).Value =
                (object)sp.RAM ?? DBNull.Value;

            cmd.Parameters.Add("@BoNhoTrong", SqlDbType.NVarChar, 20).Value =
                (object)sp.BoNhoTrong ?? DBNull.Value;

            cmd.Parameters.Add("@ManHinh", SqlDbType.NVarChar, 100).Value =
                (object)sp.ManHinh ?? DBNull.Value;

            cmd.Parameters.Add("@DoPhanGiai", SqlDbType.NVarChar, 100).Value =
                (object)sp.DoPhanGiai ?? DBNull.Value;

            cmd.Parameters.Add("@CPU", SqlDbType.NVarChar, 200).Value =
                (object)sp.CPU ?? DBNull.Value;

            cmd.Parameters.Add("@Camera", SqlDbType.NVarChar, 200).Value =
                (object)sp.Camera ?? DBNull.Value;

            cmd.Parameters.Add("@DungLuongPin", SqlDbType.NVarChar, 50).Value =
                (object)sp.DungLuongPin ?? DBNull.Value;

            cmd.Parameters.Add("@HeDieuHanh", SqlDbType.NVarChar, 100).Value =
                (object)sp.HeDieuHanh ?? DBNull.Value;

            cmd.Parameters.Add("@MauSac", SqlDbType.NVarChar, 100).Value =
                (object)sp.MauSac ?? DBNull.Value;
        }

        public DataTable GetAll()
        {
            return ExecuteTable("sp_SanPham_LayDanhSach");
        }

        public SanPhamDTO GetById(string maSP)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_SanPham_LayTheoMa", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new SanPhamDTO
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        MaSP = reader["MaSP"].ToString(),
                        TenSP = reader["TenSP"].ToString(),
                        MaLoai = reader["MaLoai"].ToString(),
                        MaHang = reader["MaHang"].ToString(),
                        Model = reader["Model"] == DBNull.Value ? null : reader["Model"].ToString(),

                        GiaNhap = Convert.ToDecimal(reader["GiaNhap"]),
                        GiaBan = Convert.ToDecimal(reader["GiaBan"]),
                        SoLuongTon = Convert.ToInt32(reader["SoLuongTon"]),
                        BaoHanhThang = Convert.ToInt32(reader["BaoHanhThang"]),

                        TrangThai = Convert.ToBoolean(reader["TrangThai"]),
                        NgayTao = Convert.ToDateTime(reader["NgayTao"]),

                        RAM = reader["RAM"] == DBNull.Value ? null : reader["RAM"].ToString(),
                        BoNhoTrong = reader["BoNhoTrong"] == DBNull.Value ? null : reader["BoNhoTrong"].ToString(),
                        ManHinh = reader["ManHinh"] == DBNull.Value ? null : reader["ManHinh"].ToString(),
                        DoPhanGiai = reader["DoPhanGiai"] == DBNull.Value ? null : reader["DoPhanGiai"].ToString(),
                        CPU = reader["CPU"] == DBNull.Value ? null : reader["CPU"].ToString(),
                        Camera = reader["Camera"] == DBNull.Value ? null : reader["Camera"].ToString(),
                        DungLuongPin = reader["DungLuongPin"] == DBNull.Value ? null : reader["DungLuongPin"].ToString(),
                        HeDieuHanh = reader["HeDieuHanh"] == DBNull.Value ? null : reader["HeDieuHanh"].ToString(),
                        MauSac = reader["MauSac"] == DBNull.Value ? null : reader["MauSac"].ToString(),
                        MoTa = reader["MoTa"] == DBNull.Value ? null : reader["MoTa"].ToString()
                    };
                }
            }
        }

        public bool Insert(SanPhamDTO sp)
        {
            return ExecuteNonQuery("sp_SanPham_Them", cmd =>
            {
                AddParameters(cmd, sp);
            });
        }

        public bool Update(SanPhamDTO sp)
        {
            return ExecuteNonQuery("sp_SanPham_Sua", cmd =>
            {
                AddParameters(cmd, sp);
            });
        }

        public bool Delete(string maSP)
        {
            return ExecuteNonQuery("sp_SanPham_Xoa", cmd =>
            {
                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP;
            });
        }

        public DataTable Search(string keyword)
        {
            return ExecuteTable("sp_SanPham_TimKiem", cmd =>
            {
                cmd.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 150).Value =
                    keyword ?? "";
            });
        }

        public DataTable GetAllLoaiSanPham()
        {
            return ExecuteTable("sp_LoaiSanPham_LayDanhSach");
        }

        public DataTable TimKiem(string tuKhoa)
        {
            return Search(tuKhoa);
        }

        public DataTable GetAlldanhsach()
        {
            return ExecuteTable("sp_SanPham_LayDanhSachDayDu");
        }
    }
}
