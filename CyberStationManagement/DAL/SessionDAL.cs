using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CyberStationManagement.Models;

namespace CyberStationManagement.DAL
{
    public class SessionDAL
    {
        // ================================================================
        // MỞ PHIÊN — trả về SessionID mới
        // ================================================================
        public int OpenSession(int computerID, int? customerID, int? staffID, decimal pricePerHour)
        {
            string sql = @"INSERT INTO Sessions
                (ComputerID, CustomerID, StaffID, StartTime, PricePerHour, Status)
                VALUES (@cid, @kh, @stf, GETDATE(), @price, 'Active');
                SELECT SCOPE_IDENTITY();";
            using (var conn = new SqlConnection(DatabaseHelper.ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@cid", computerID);
                cmd.Parameters.AddWithValue("@kh", (object)customerID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@stf", (object)staffID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@price", pricePerHour);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ================================================================
        // ĐÓNG PHIÊN
        // ================================================================
        public void CloseSession(int sessionID, decimal totalAmount, string paymentMethod)
        {
            string sql = @"UPDATE Sessions SET
                EndTime         = GETDATE(),
                DurationMinutes = DATEDIFF(MINUTE, StartTime, GETDATE()),
                TotalAmount     = @total,
                DiscountAmount  = 0,
                FinalAmount     = @total,
                PaymentMethod   = @pay,
                Status          = 'Completed'
                WHERE SessionID = @sid";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@total", totalAmount),
                new SqlParameter("@pay",   paymentMethod),
                new SqlParameter("@sid",   sessionID)
            });
        }

        // ================================================================
        // LẤY CÁC PHIÊN ĐANG HOẠT ĐỘNG (Status = 'Active')
        // ================================================================
        public List<Session> GetActiveSessions()
        {
            var list = new List<Session>();
            string sql = @"SELECT s.SessionID, s.ComputerID, s.CustomerID, s.StaffID,
                                  s.StartTime, s.EndTime, s.PricePerHour,
                                  s.TotalAmount, s.FinalAmount, s.PaymentMethod, s.Status,
                                  c.ComputerCode,
                                  u.FullName AS CustomerName
                           FROM Sessions s
                           INNER JOIN Computers  c  ON s.ComputerID  = c.ComputerID
                           LEFT JOIN  Customers  cu ON s.CustomerID  = cu.CustomerID
                           LEFT JOIN  Users      u  ON cu.UserID     = u.UserID
                           WHERE s.Status = 'Active'";
            var dt = DatabaseHelper.ExecuteQuery(sql);
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        // ================================================================
        // LẤY PHIÊN THEO SessionID
        // ================================================================
        public Session GetByID(int sessionID)
        {
            string sql = @"SELECT s.SessionID, s.ComputerID, s.CustomerID, s.StaffID,
                                  s.StartTime, s.EndTime, s.PricePerHour,
                                  s.TotalAmount, s.FinalAmount, s.PaymentMethod, s.Status,
                                  c.ComputerCode,
                                  u.FullName AS CustomerName
                           FROM Sessions s
                           INNER JOIN Computers  c  ON s.ComputerID  = c.ComputerID
                           LEFT JOIN  Customers  cu ON s.CustomerID  = cu.CustomerID
                           LEFT JOIN  Users      u  ON cu.UserID     = u.UserID
                           WHERE s.SessionID = @sid";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@sid", sessionID) });
            return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
        }

        // ================================================================
        // TỔNG TIỀN ĐỒ ĂN CỦA PHIÊN
        // ================================================================
        public decimal GetFoodTotal(int sessionID)
        {
            // Subtotal là computed column (Quantity * UnitPrice) PERSISTED
            string sql = @"SELECT ISNULL(SUM(od.Subtotal), 0)
                           FROM Orders o
                           INNER JOIN OrderDetails od ON o.OrderID = od.OrderID
                           WHERE o.SessionID = @sid AND o.Status = 'Done'";
            var result = DatabaseHelper.ExecuteScalar(sql,
                new[] { new SqlParameter("@sid", sessionID) });
            return result == null || result == DBNull.Value ? 0 : Convert.ToDecimal(result);
        }

        // ================================================================
        // MAP — FinalAmount map sang Session.FinalAmount (nullable decimal)
        // ================================================================
        private Session Map(DataRow r) => new Session
        {
            SessionID = (int)r["SessionID"],
            ComputerID = (int)r["ComputerID"],
            CustomerID = r["CustomerID"] == DBNull.Value ? (int?)null : (int)r["CustomerID"],
            StaffID = r["StaffID"] == DBNull.Value ? (int?)null : (int)r["StaffID"],
            StartTime = (DateTime)r["StartTime"],
            EndTime = r["EndTime"] == DBNull.Value ? (DateTime?)null : (DateTime)r["EndTime"],
            PricePerHour = (decimal)r["PricePerHour"],
            FinalAmount = r["FinalAmount"] == DBNull.Value ? (decimal?)null : (decimal)r["FinalAmount"],
            PaymentMethod = r["PaymentMethod"] == DBNull.Value ? null : r["PaymentMethod"].ToString(),
            Status = r["Status"].ToString(),
            ComputerCode = r["ComputerCode"].ToString(),
            CustomerName = r["CustomerName"] == DBNull.Value ? null : r["CustomerName"].ToString()
        };
    }
}