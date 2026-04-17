using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CyberStationManagement.Models;

namespace CyberStationManagement.DAL
{
    public class SessionDAL
    {
        // Lấy tất cả session đang Active (để hiển thị timer)
        public static List<Session> GetActiveSessions()
        {
            string sql = @"
                SELECT s.*, c.ComputerCode,
                       u.FullName AS CustomerName
                FROM Sessions s
                JOIN Computers c ON s.ComputerID = c.ComputerID
                LEFT JOIN Customers cu ON s.CustomerID = cu.CustomerID
                LEFT JOIN Users u ON cu.UserID = u.UserID
                WHERE s.Status = 'Active'";

            var list = new List<Session>();
            foreach (System.Data.DataRow r in DatabaseHelper.ExecuteQuery(sql).Rows)
                list.Add(Map(r));
            return list;
        }

        // Mở phiên mới
        public static int OpenSession(int computerId, int? customerId,
                                      int? staffId, decimal pricePerHour)
        {
            string sql = @"
                INSERT INTO Sessions
                    (ComputerID, CustomerID, StaffID, StartTime, PricePerHour, Status)
                OUTPUT INSERTED.SessionID
                VALUES (@cid, @kh, @nv, GETDATE(), @price, 'Active')";

            object result = DatabaseHelper.ExecuteScalar(sql, new[] {
                new SqlParameter("@cid",   computerId),
                new SqlParameter("@kh",    (object)customerId ?? DBNull.Value),
                new SqlParameter("@nv",    (object)staffId ?? DBNull.Value),
                new SqlParameter("@price", pricePerHour)
            });
            return (int)result;
        }

        // Kết thúc phiên — tính tiền, cập nhật trạng thái
        public static bool CloseSession(int sessionId, decimal finalAmount,
                                        string paymentMethod)
        {
            string sql = @"
                UPDATE Sessions SET
                    EndTime       = GETDATE(),
                    DurationMinutes = DATEDIFF(MINUTE, StartTime, GETDATE()),
                    FinalAmount   = @amt,
                    PaymentMethod = @pay,
                    Status        = 'Completed'
                WHERE SessionID = @id";

            return DatabaseHelper.ExecuteNonQuery(sql, new[] {
                new SqlParameter("@amt", finalAmount),
                new SqlParameter("@pay", paymentMethod),
                new SqlParameter("@id",  sessionId)
            }) > 0;
        }

        // Lấy tổng tiền đồ ăn của 1 session
        public static decimal GetFoodTotal(int sessionId)
        {
            string sql = @"
                SELECT ISNULL(SUM(od.Subtotal), 0)
                FROM Orders o
                JOIN OrderDetails od ON o.OrderID = od.OrderID
                WHERE o.SessionID = @id AND o.Status = 'Done'";

            object val = DatabaseHelper.ExecuteScalar(sql,
                new[] { new SqlParameter("@id", sessionId) });
            return val == DBNull.Value ? 0 : (decimal)val;
        }

        private static Session Map(System.Data.DataRow r) => new Session
        {
            SessionID = (int)r["SessionID"],
            ComputerID = (int)r["ComputerID"],
            ComputerCode = r.Table.Columns.Contains("ComputerCode")
                           ? r["ComputerCode"].ToString() : "",
            CustomerName = r.Table.Columns.Contains("CustomerName")
                           ? r["CustomerName"].ToString() : "Vãng lai",
            CustomerID = r["CustomerID"] == DBNull.Value
                           ? (int?)null : (int)r["CustomerID"],
            StartTime = (DateTime)r["StartTime"],
            PricePerHour = (decimal)r["PricePerHour"],
            Status = r["Status"].ToString()
        };
    }
}