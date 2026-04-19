// ============================================================
// FIX: DatabaseHelper.cs
// Vấn đề: GetConnection() trả về connection chưa Open.
// CustomerDAL dùng pattern: using (var conn = GetConnection())
//                            using (var cmd = new SqlCommand(sql, conn))
//                            using (var dr = cmd.ExecuteReader())  <-- LỖI: conn chưa open
//
// Giải pháp: Sửa GetConnection() tự động Open connection trước khi trả về.
// ============================================================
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

        /// <summary>
        /// Trả về SqlConnection đã được Open sẵn.
        /// Caller chịu trách nhiệm Dispose (dùng using).
        /// </summary>
        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(_connStr);
            conn.Open();   // ← FIX: tự mở connection
            return conn;
        }

        // Trả về DataTable — dùng cho SELECT nhiều dòng
        public static DataTable ExecuteQuery(string sql, SqlParameter[] prms = null)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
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
                return cmd.ExecuteScalar();
            }
        }
    }
}