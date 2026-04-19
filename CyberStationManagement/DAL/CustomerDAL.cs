using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CyberStationManagement.Models;
using CyberStationManagement.Utils; // Đảm bảo có using này để gọi DatabaseHelper

namespace CyberStationManagement.DAL
{
    public class CustomerDAL
    {
        // ----------------------------------------------------------------
        // GET ALL (join Users để lấy FullName, Username, Phone, Email)
        // ----------------------------------------------------------------
        public List<Customer> GetAll()
        {
            var list = new List<Customer>();
            string sql = @"
                SELECT c.CustomerID, c.UserID, c.CustomerCode, c.Balance,
                       c.TotalSpent, c.LoyaltyPoints, c.MembershipLevel, c.RegisteredAt,
                       u.FullName, u.Username, u.PhoneNumber, u.Email, u.IsActive, u.IsLocked
                FROM Customers c
                INNER JOIN Users u ON c.UserID = u.UserID
                ORDER BY c.CustomerID";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                    list.Add(MapFromReader(dr));
            }
            return list;
        }

        // ----------------------------------------------------------------
        // GET BY ID (Đã đổi tên thành GetCustomerByID cho khớp BLL)
        // ----------------------------------------------------------------
        public Customer GetCustomerByID(int customerID)
        {
            string sql = @"
                SELECT c.CustomerID, c.UserID, c.CustomerCode, c.Balance,
                       c.TotalSpent, c.LoyaltyPoints, c.MembershipLevel, c.RegisteredAt,
                       u.FullName, u.Username, u.PhoneNumber, u.Email, u.IsActive, u.IsLocked
                FROM Customers c
                INNER JOIN Users u ON c.UserID = u.UserID
                WHERE c.CustomerID = @CustomerID";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                using (var dr = cmd.ExecuteReader())
                    return dr.Read() ? MapFromReader(dr) : null;
            }
        }

        // ----------------------------------------------------------------
        // GET BY CODE (Mới thêm - Dùng cho frmOpenSession)
        // ----------------------------------------------------------------
        public Customer GetCustomerByCode(string code)
        {
            string sql = @"
                SELECT c.CustomerID, c.UserID, c.CustomerCode, c.Balance,
                       c.TotalSpent, c.LoyaltyPoints, c.MembershipLevel, c.RegisteredAt,
                       u.FullName, u.Username, u.PhoneNumber, u.Email, u.IsActive, u.IsLocked
                FROM Customers c
                INNER JOIN Users u ON c.UserID = u.UserID
                WHERE c.CustomerCode = @Code";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Code", code);
                using (var dr = cmd.ExecuteReader())
                    return dr.Read() ? MapFromReader(dr) : null;
            }
        }

        // ----------------------------------------------------------------
        // DEDUCT BALANCE (Mới thêm - Trừ tiền khi đóng máy)
        // ----------------------------------------------------------------
        public bool DeductBalance(int customerId, decimal amount)
        {
            string sql = @"
                UPDATE Customers 
                SET Balance = Balance - @Amount, 
                    TotalSpent = TotalSpent + @Amount 
                WHERE CustomerID = @ID AND Balance >= @Amount";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@ID", customerId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ----------------------------------------------------------------
        // SEARCH by name / phone / code
        // ----------------------------------------------------------------
        public List<Customer> Search(string keyword)
        {
            var list = new List<Customer>();
            string sql = @"
                SELECT c.CustomerID, c.UserID, c.CustomerCode, c.Balance,
                       c.TotalSpent, c.LoyaltyPoints, c.MembershipLevel, c.RegisteredAt,
                       u.FullName, u.Username, u.PhoneNumber, u.Email, u.IsActive, u.IsLocked
                FROM Customers c
                INNER JOIN Users u ON c.UserID = u.UserID
                WHERE u.FullName LIKE @kw OR u.PhoneNumber LIKE @kw
                   OR c.CustomerCode LIKE @kw OR u.Username LIKE @kw
                ORDER BY c.CustomerID";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                using (var dr = cmd.ExecuteReader())
                    while (dr.Read()) list.Add(MapFromReader(dr));
            }
            return list;
        }

        // ----------------------------------------------------------------
        // ADD – tạo User rồi Customer trong 1 transaction
        // ----------------------------------------------------------------
        public bool Add(Customer c, string username, string passwordHash)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    string sqlUser = @"
                        INSERT INTO Users (Username, PasswordHash, FullName, Email, PhoneNumber, Role)
                        VALUES (@Username, @PasswordHash, @FullName, @Email, @Phone, 'Customer');
                        SELECT SCOPE_IDENTITY();";

                    int userID;
                    using (var cmd = new SqlCommand(sqlUser, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        cmd.Parameters.AddWithValue("@FullName", c.FullName);
                        cmd.Parameters.AddWithValue("@Email", (object)c.Email ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Phone", (object)c.PhoneNumber ?? DBNull.Value);
                        userID = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    string sqlCust = @"
                        INSERT INTO Customers (UserID, CustomerCode, Balance, MembershipLevel)
                        VALUES (@UserID, @Code, @Balance, @Level)";

                    using (var cmd = new SqlCommand(sqlCust, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.Parameters.AddWithValue("@Code", c.CustomerCode);
                        cmd.Parameters.AddWithValue("@Balance", c.Balance);
                        cmd.Parameters.AddWithValue("@Level", c.MembershipLevel);
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        // ----------------------------------------------------------------
        // UPDATE thông tin khách (Users + Customers)
        // ----------------------------------------------------------------
        public bool Update(Customer c)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    // ✅ FIX: Them IsLocked vao SQL de Khoa/Mo tai khoan hoat dong
                    string sqlUser = @"
                        UPDATE Users SET FullName=@FullName, Email=@Email,
                            PhoneNumber=@Phone, IsActive=@IsActive, IsLocked=@IsLocked
                        WHERE UserID=@UserID";
                    using (var cmd = new SqlCommand(sqlUser, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@FullName", c.FullName);
                        cmd.Parameters.AddWithValue("@Email", (object)c.Email ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Phone", (object)c.PhoneNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@IsActive", c.IsActive);
                        cmd.Parameters.AddWithValue("@IsLocked", c.IsLocked);
                        cmd.Parameters.AddWithValue("@UserID", c.UserID);
                        cmd.ExecuteNonQuery();
                    }

                    string sqlCust = @"
                        UPDATE Customers SET MembershipLevel=@Level, LoyaltyPoints=@Points
                        WHERE CustomerID=@CustomerID";
                    using (var cmd = new SqlCommand(sqlCust, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@Level", c.MembershipLevel);
                        cmd.Parameters.AddWithValue("@Points", c.LoyaltyPoints);
                        cmd.Parameters.AddWithValue("@CustomerID", c.CustomerID);
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        // ----------------------------------------------------------------
        // DELETE
        // ----------------------------------------------------------------
        public bool Delete(int userID)
        {
            string sql = "DELETE FROM Users WHERE UserID=@UserID";
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ----------------------------------------------------------------
        // TOP-UP: nạp tiền vào tài khoản khách
        // ----------------------------------------------------------------
        public bool TopUp(int customerID, int staffID, decimal amount, decimal bonus, string paymentMethod, string note)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    decimal balanceBefore;
                    using (var cmd = new SqlCommand("SELECT Balance FROM Customers WHERE CustomerID=@ID", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@ID", customerID);
                        balanceBefore = Convert.ToDecimal(cmd.ExecuteScalar());
                    }

                    decimal balanceAfter = balanceBefore + amount + bonus;

                    using (var cmd = new SqlCommand("UPDATE Customers SET Balance=@bal WHERE CustomerID=@ID", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@bal", balanceAfter);
                        cmd.Parameters.AddWithValue("@ID", customerID);
                        cmd.ExecuteNonQuery();
                    }

                    string sqlTx = @"
                        INSERT INTO TopUpTransactions
                            (CustomerID, StaffID, Amount, BonusAmount,
                             BalanceBefore, BalanceAfter, PaymentMethod, Note, Status)
                        VALUES
                            (@CustID, @StaffID, @Amount, @Bonus,
                             @Before, @After, @Pay, @Note, 'Success')";
                    using (var cmd = new SqlCommand(sqlTx, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@CustID", customerID);
                        cmd.Parameters.AddWithValue("@StaffID", staffID == 0 ? DBNull.Value : (object)staffID);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@Bonus", bonus);
                        cmd.Parameters.AddWithValue("@Before", balanceBefore);
                        cmd.Parameters.AddWithValue("@After", balanceAfter);
                        cmd.Parameters.AddWithValue("@Pay", paymentMethod);
                        cmd.Parameters.AddWithValue("@Note", (object)note ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        // ----------------------------------------------------------------
        // Lấy lịch sử nạp tiền của 1 khách
        // ----------------------------------------------------------------
        public DataTable GetTopUpHistory(int customerID)
        {
            string sql = @"
                SELECT t.TransactionID, t.TransactionTime, t.Amount, t.BonusAmount,
                       t.BalanceBefore, t.BalanceAfter, t.PaymentMethod, t.Status, t.Note,
                       u.FullName AS StaffName
                FROM TopUpTransactions t
                LEFT JOIN Staff s ON t.StaffID = s.StaffID
                LEFT JOIN Users u ON s.UserID = u.UserID
                WHERE t.CustomerID = @ID
                ORDER BY t.TransactionTime DESC";
            var dt = new DataTable();
            using (var conn = DatabaseHelper.GetConnection())
            using (var da = new SqlDataAdapter(sql, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@ID", customerID);
                da.Fill(dt);
            }
            return dt;
        }

        // ----------------------------------------------------------------
        // Sinh CustomerCode tự động
        // ----------------------------------------------------------------
        public string GenerateNextCustomerCode()
        {
            string sql = "SELECT ISNULL(MAX(CAST(SUBSTRING(CustomerCode,3,10) AS INT)),0)+1 FROM Customers";
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                int next = Convert.ToInt32(cmd.ExecuteScalar());
                return "KH" + next.ToString("D3");
            }
        }

        // ----------------------------------------------------------------
        // Kiểm tra Username đã tồn tại chưa
        // ----------------------------------------------------------------
        public bool UsernameExists(string username)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@u", conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // ----------------------------------------------------------------
        // MAPPER
        // ----------------------------------------------------------------
        private Customer MapFromReader(SqlDataReader dr)
        {
            return new Customer
            {
                CustomerID = (int)dr["CustomerID"],
                UserID = (int)dr["UserID"],
                CustomerCode = dr["CustomerCode"].ToString(),
                Balance = (decimal)dr["Balance"],
                TotalSpent = (decimal)dr["TotalSpent"],
                LoyaltyPoints = (int)dr["LoyaltyPoints"],
                MembershipLevel = dr["MembershipLevel"].ToString(),
                RegisteredAt = (DateTime)dr["RegisteredAt"],
                FullName = dr["FullName"].ToString(),
                Username = dr["Username"].ToString(),
                PhoneNumber = dr["PhoneNumber"] == DBNull.Value ? "" : dr["PhoneNumber"].ToString(),
                Email = dr["Email"] == DBNull.Value ? "" : dr["Email"].ToString(),
                IsActive = (bool)dr["IsActive"],
                IsLocked = (bool)dr["IsLocked"]
            };
        }
    }
}