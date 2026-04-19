using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CyberStationManagement.Models;

namespace CyberStationManagement.DAL
{
    public class CustomerDAL
    {
        // ================================================================
        // GET ALL
        // ================================================================
        public List<Customer> GetAll()
        {
            var list = new List<Customer>();
            string sql = @"SELECT c.CustomerID, c.UserID, c.CustomerCode, c.Balance,
                                  c.TotalSpent, c.LoyaltyPoints, c.MembershipLevel, c.RegisteredAt,
                                  u.Username, u.FullName, u.PhoneNumber, u.Email,
                                  u.IsActive, u.IsLocked
                           FROM Customers c
                           INNER JOIN Users u ON c.UserID = u.UserID
                           ORDER BY c.CustomerCode";
            var dt = DatabaseHelper.ExecuteQuery(sql);
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        // ================================================================
        // SEARCH
        // ================================================================
        public List<Customer> Search(string keyword)
        {
            var list = new List<Customer>();
            string sql = @"SELECT c.CustomerID, c.UserID, c.CustomerCode, c.Balance,
                                  c.TotalSpent, c.LoyaltyPoints, c.MembershipLevel, c.RegisteredAt,
                                  u.Username, u.FullName, u.PhoneNumber, u.Email,
                                  u.IsActive, u.IsLocked
                           FROM Customers c
                           INNER JOIN Users u ON c.UserID = u.UserID
                           WHERE u.FullName    LIKE @kw
                              OR c.CustomerCode LIKE @kw
                              OR u.PhoneNumber  LIKE @kw
                              OR u.Username     LIKE @kw
                           ORDER BY c.CustomerCode";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@kw", "%" + keyword + "%") });
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        // ================================================================
        // GET BY ID
        // ================================================================
        public Customer GetCustomerByID(int customerID)
        {
            string sql = @"SELECT c.CustomerID, c.UserID, c.CustomerCode, c.Balance,
                                  c.TotalSpent, c.LoyaltyPoints, c.MembershipLevel, c.RegisteredAt,
                                  u.Username, u.FullName, u.PhoneNumber, u.Email,
                                  u.IsActive, u.IsLocked
                           FROM Customers c
                           INNER JOIN Users u ON c.UserID = u.UserID
                           WHERE c.CustomerID = @id";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@id", customerID) });
            return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
        }

        // ================================================================
        // GET BY CODE
        // ================================================================
        public Customer GetCustomerByCode(string code)
        {
            string sql = @"SELECT c.CustomerID, c.UserID, c.CustomerCode, c.Balance,
                                  c.TotalSpent, c.LoyaltyPoints, c.MembershipLevel, c.RegisteredAt,
                                  u.Username, u.FullName, u.PhoneNumber, u.Email,
                                  u.IsActive, u.IsLocked
                           FROM Customers c
                           INNER JOIN Users u ON c.UserID = u.UserID
                           WHERE c.CustomerCode = @code";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@code", code) });
            return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
        }

        // ================================================================
        // ADD
        // ================================================================
        public void Add(Customer c, string username, string passwordHash)
        {
            string sql = @"
                DECLARE @uid INT;
                INSERT INTO Users (Username, PasswordHash, FullName, Email, PhoneNumber,
                                   Role, IsActive, IsLocked, FailedLoginCount, CreatedAt)
                VALUES (@uname, @pwd, @fullName, @email, @phone,
                        'Customer', 1, 0, 0, GETDATE());
                SET @uid = SCOPE_IDENTITY();
                INSERT INTO Customers (UserID, CustomerCode, Balance, TotalSpent,
                                       LoyaltyPoints, MembershipLevel, RegisteredAt)
                VALUES (@uid, @code, 0, 0, 0, 'Bronze', GETDATE());";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@uname",    username),
                new SqlParameter("@pwd",      passwordHash),
                new SqlParameter("@fullName", c.FullName),
                new SqlParameter("@email",    (object)c.Email       ?? DBNull.Value),
                new SqlParameter("@phone",    (object)c.PhoneNumber ?? DBNull.Value),
                new SqlParameter("@code",     c.CustomerCode)
            });
        }

        // ================================================================
        // UPDATE
        // ================================================================
        public void Update(Customer c)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Users SET FullName=@fn, Email=@em, PhoneNumber=@ph, IsActive=@ia, IsLocked=@il WHERE UserID=@uid",
                new SqlParameter[] {
                    new SqlParameter("@fn",  c.FullName),
                    new SqlParameter("@em",  (object)c.Email       ?? DBNull.Value),
                    new SqlParameter("@ph",  (object)c.PhoneNumber ?? DBNull.Value),
                    new SqlParameter("@ia",  c.IsActive),
                    new SqlParameter("@il",  c.IsLocked),
                    new SqlParameter("@uid", c.UserID)
                });
        }

        // ================================================================
        // DELETE
        // ================================================================
        public void Delete(int userID)
        {
            // FK ON DELETE CASCADE tự xoá Customers khi xoá Users
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Users WHERE UserID = @uid",
                new[] { new SqlParameter("@uid", userID) });
        }

        // ================================================================
        // TOP UP — ghi BalanceBefore / BalanceAfter theo đúng schema
        // ================================================================
        public void TopUp(int customerID, int staffID, decimal amount, decimal bonus,
                          string paymentMethod, string note)
        {
            // Lấy số dư hiện tại
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT Balance FROM Customers WHERE CustomerID = @cid",
                new[] { new SqlParameter("@cid", customerID) });
            decimal balBefore = dt.Rows.Count > 0 ? (decimal)dt.Rows[0]["Balance"] : 0;
            decimal balAfter = balBefore + amount + bonus;

            string sql = @"
                UPDATE Customers SET Balance = @after WHERE CustomerID = @cid;
                INSERT INTO TopUpTransactions
                    (CustomerID, StaffID, Amount, BonusAmount, BalanceBefore, BalanceAfter,
                     PaymentMethod, Status, Note, TransactionTime)
                VALUES (@cid, @stf, @amount, @bonus, @before, @after,
                        @pay, 'Success', @note, GETDATE());";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@cid",    customerID),
                new SqlParameter("@stf",    staffID > 0 ? (object)staffID : DBNull.Value),
                new SqlParameter("@amount", amount),
                new SqlParameter("@bonus",  bonus),
                new SqlParameter("@before", balBefore),
                new SqlParameter("@after",  balAfter),
                new SqlParameter("@pay",    paymentMethod),
                new SqlParameter("@note",   (object)note ?? DBNull.Value)
            });
        }

        // ================================================================
        // DEDUCT BALANCE
        // ================================================================
        public void DeductBalance(int customerID, decimal amount)
        {
            DatabaseHelper.ExecuteNonQuery(
                @"UPDATE Customers SET Balance = Balance - @amount,
                                      TotalSpent = TotalSpent + @amount
                  WHERE CustomerID = @cid",
                new SqlParameter[] {
                    new SqlParameter("@amount", amount),
                    new SqlParameter("@cid",    customerID)
                });
        }

        // ================================================================
        // TOP UP HISTORY
        // ================================================================
        public DataTable GetTopUpHistory(int customerID)
        {
            string sql = @"SELECT t.TransactionTime, t.Amount, t.BonusAmount,
                                  t.BalanceBefore, t.BalanceAfter,
                                  t.PaymentMethod, t.Status, t.Note,
                                  u.FullName AS StaffName
                           FROM TopUpTransactions t
                           LEFT JOIN Staff s ON t.StaffID = s.StaffID
                           LEFT JOIN Users u ON s.UserID  = u.UserID
                           WHERE t.CustomerID = @cid
                           ORDER BY t.TransactionTime DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@cid", customerID) });
        }

        // ================================================================
        // GENERATE NEXT CODE
        // ================================================================
        public string GenerateNextCustomerCode()
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT TOP 1 CustomerCode FROM Customers ORDER BY CustomerCode DESC");
            if (dt.Rows.Count == 0) return "KH001";
            string last = dt.Rows[0][0].ToString();
            if (int.TryParse(last.Replace("KH", ""), out int num))
                return "KH" + (num + 1).ToString("D3");
            return "KH001";
        }

        // ================================================================
        // USERNAME EXISTS
        // ================================================================
        public bool UsernameExists(string username)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT 1 FROM Users WHERE Username = @u",
                new[] { new SqlParameter("@u", username) });
            return dt.Rows.Count > 0;
        }

        // ================================================================
        // MAP
        // ================================================================
        private Customer Map(DataRow r) => new Customer
        {
            CustomerID = (int)r["CustomerID"],
            UserID = (int)r["UserID"],
            CustomerCode = r["CustomerCode"].ToString(),
            Balance = (decimal)r["Balance"],
            TotalSpent = (decimal)r["TotalSpent"],
            LoyaltyPoints = (int)r["LoyaltyPoints"],
            MembershipLevel = r["MembershipLevel"].ToString(),
            RegisteredAt = (DateTime)r["RegisteredAt"],
            Username = r["Username"].ToString(),
            FullName = r["FullName"].ToString(),
            PhoneNumber = r["PhoneNumber"] == DBNull.Value ? "" : r["PhoneNumber"].ToString(),
            Email = r["Email"] == DBNull.Value ? "" : r["Email"].ToString(),
            IsActive = (bool)r["IsActive"],
            IsLocked = (bool)r["IsLocked"]
        };
    }
}