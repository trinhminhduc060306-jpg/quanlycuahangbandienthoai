using Microsoft.Data.SqlClient;
using System;

namespace QLCHDienThoai.DAL
{
    public class Database
    {
        private static readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;
              Database=QLCHDienThoai;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}