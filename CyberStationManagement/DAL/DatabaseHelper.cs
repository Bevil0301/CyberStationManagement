using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace CyberStationManagement.DAL
{
    public class DatabaseHelper
    {
        private static readonly string _connStr =
            ConfigurationManager.ConnectionStrings["CyberDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connStr);
        }

        // Trả về DataTable — dùng cho SELECT nhiều dòng
        public static DataTable ExecuteQuery(string sql, SqlParameter[] prms = null)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                conn.Open();
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        // Trả về số dòng bị ảnh hưởng — dùng cho INSERT/UPDATE/DELETE
        public static int ExecuteNonQuery(string sql, SqlParameter[] prms = null)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Trả về 1 giá trị đơn — dùng cho SELECT COUNT, MAX, SUM...
        public static object ExecuteScalar(string sql, SqlParameter[] prms = null)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}