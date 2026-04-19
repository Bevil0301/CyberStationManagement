using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CyberStationManagement.DAL.EF;
using CyberStationManagement.Models;

namespace CyberStationManagement.DAL
{
    /// <summary>
    /// Phiên bản Entity Framework của CustomerDAL.
    /// Thay thế CustomerDAL bằng cách đổi dependency trong frmMain:
    ///   new CustomerBLL(new CustomerDAL_EF())
    /// </summary>
    public class CustomerDAL_EF
    {
        private CyberDbContext Db() => new CyberDbContext();

        // ----------------------------------------------------------------
        // GET ALL
        // ----------------------------------------------------------------
        public List<Customer> GetAll()
        {
            using (var db = Db())
            {
                return db.Customers
                    .Join(db.Users, c => c.UserID, u => u.UserID,
                          (c, u) => new Customer
                          {
                              CustomerID = c.CustomerID,
                              UserID = c.UserID,
                              CustomerCode = c.CustomerCode,
                              Balance = c.Balance,
                              TotalSpent = c.TotalSpent,
                              LoyaltyPoints = c.LoyaltyPoints,
                              MembershipLevel = c.MembershipLevel,
                              RegisteredAt = c.RegisteredAt,
                              FullName = u.FullName,
                              Username = u.Username,
                              PhoneNumber = u.PhoneNumber,
                              Email = u.Email,
                              IsActive = u.IsActive,
                              IsLocked = u.IsLocked
                          })
                    .OrderBy(c => c.CustomerID)
                    .ToList();
            }
        }

        // ----------------------------------------------------------------
        // GET BY ID
        // ----------------------------------------------------------------
        public Customer GetCustomerByID(int customerID)
        {
            using (var db = Db())
            {
                return db.Customers
                    .Join(db.Users, c => c.UserID, u => u.UserID,
                          (c, u) => new Customer
                          {
                              CustomerID = c.CustomerID,
                              UserID = c.UserID,
                              CustomerCode = c.CustomerCode,
                              Balance = c.Balance,
                              TotalSpent = c.TotalSpent,
                              LoyaltyPoints = c.LoyaltyPoints,
                              MembershipLevel = c.MembershipLevel,
                              RegisteredAt = c.RegisteredAt,
                              FullName = u.FullName,
                              Username = u.Username,
                              PhoneNumber = u.PhoneNumber,
                              Email = u.Email,
                              IsActive = u.IsActive,
                              IsLocked = u.IsLocked
                          })
                    .FirstOrDefault(c => c.CustomerID == customerID);
            }
        }

        // ----------------------------------------------------------------
        // GET BY CODE
        // ----------------------------------------------------------------
        public Customer GetCustomerByCode(string code)
        {
            using (var db = Db())
            {
                return db.Customers
                    .Join(db.Users, c => c.UserID, u => u.UserID,
                          (c, u) => new Customer
                          {
                              CustomerID = c.CustomerID,
                              UserID = c.UserID,
                              CustomerCode = c.CustomerCode,
                              Balance = c.Balance,
                              TotalSpent = c.TotalSpent,
                              LoyaltyPoints = c.LoyaltyPoints,
                              MembershipLevel = c.MembershipLevel,
                              RegisteredAt = c.RegisteredAt,
                              FullName = u.FullName,
                              Username = u.Username,
                              PhoneNumber = u.PhoneNumber,
                              Email = u.Email,
                              IsActive = u.IsActive,
                              IsLocked = u.IsLocked
                          })
                    .FirstOrDefault(c => c.CustomerCode == code);
            }
        }

        // ----------------------------------------------------------------
        // SEARCH
        // ----------------------------------------------------------------
        public List<Customer> Search(string kw)
        {
            kw = (kw ?? "").ToLower();
            using (var db = Db())
            {
                return db.Customers
                    .Join(db.Users, c => c.UserID, u => u.UserID,
                          (c, u) => new Customer
                          {
                              CustomerID = c.CustomerID,
                              UserID = c.UserID,
                              CustomerCode = c.CustomerCode,
                              Balance = c.Balance,
                              TotalSpent = c.TotalSpent,
                              LoyaltyPoints = c.LoyaltyPoints,
                              MembershipLevel = c.MembershipLevel,
                              RegisteredAt = c.RegisteredAt,
                              FullName = u.FullName,
                              Username = u.Username,
                              PhoneNumber = u.PhoneNumber,
                              Email = u.Email,
                              IsActive = u.IsActive,
                              IsLocked = u.IsLocked
                          })
                    .Where(c => c.CustomerCode.ToLower().Contains(kw)
                             || c.FullName.ToLower().Contains(kw)
                             || c.PhoneNumber.ToLower().Contains(kw))
                    .ToList();
            }
        }

        // ----------------------------------------------------------------
        // ADD — tạo cả User + Customer trong 1 transaction
        // ----------------------------------------------------------------
        public void Add(Customer c, string username, string passwordHash)
        {
            using (var db = Db())
            using (var tx = db.Database.BeginTransaction())
            {
                try
                {
                    var user = new User
                    {
                        Username = username,
                        PasswordHash = passwordHash,
                        FullName = c.FullName,
                        PhoneNumber = c.PhoneNumber,
                        Email = c.Email,
                        Role = "Customer",
                        IsActive = true,
                        IsLocked = false,
                        CreatedAt = DateTime.Now
                    };
                    db.Users.Add(user);
                    db.SaveChanges();

                    var cust = new Customer
                    {
                        UserID = user.UserID,
                        CustomerCode = c.CustomerCode,
                        Balance = 0,
                        TotalSpent = 0,
                        LoyaltyPoints = 0,
                        MembershipLevel = "Bronze",
                        RegisteredAt = DateTime.Now
                    };
                    db.Customers.Add(cust);
                    db.SaveChanges();
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        // ----------------------------------------------------------------
        // UPDATE
        // ----------------------------------------------------------------
        public void Update(Customer c)
        {
            using (var db = Db())
            {
                var user = db.Users.Find(c.UserID);
                if (user == null) throw new Exception("Không tìm thấy tài khoản.");
                user.FullName = c.FullName;
                user.PhoneNumber = c.PhoneNumber;
                user.Email = c.Email;
                user.IsLocked = c.IsLocked;
                user.IsActive = c.IsActive;
                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // DELETE
        // ----------------------------------------------------------------
        public void Delete(int userID)
        {
            using (var db = Db())
            {
                var user = db.Users.Find(userID);
                if (user != null)
                {
                    db.Users.Remove(user); // CASCADE tự xoá Customer
                    db.SaveChanges();
                }
            }
        }

        // ----------------------------------------------------------------
        // TOP UP
        // ----------------------------------------------------------------
        public void TopUp(int customerID, int staffID, decimal amount, decimal bonus,
                           string paymentMethod, string note)
        {
            using (var db = Db())
            using (var tx = db.Database.BeginTransaction())
            {
                try
                {
                    var cust = db.Customers.Find(customerID);
                    if (cust == null) throw new Exception("Khách hàng không tồn tại.");

                    decimal before = cust.Balance;
                    cust.Balance += amount + bonus;

                    // Ghi transaction
                    db.TopUpTransactions.Add(new TopUpTransaction
                    {
                        CustomerID = customerID,
                        StaffID = staffID > 0 ? (int?)staffID : null,
                        Amount = amount,
                        BonusAmount = bonus,
                        BalanceBefore = before,
                        BalanceAfter = cust.Balance,
                        PaymentMethod = paymentMethod,
                        TransactionTime = DateTime.Now,
                        Status = "Success",
                        Note = note
                    });

                    db.SaveChanges();
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        // ----------------------------------------------------------------
        // DEDUCT BALANCE
        // ----------------------------------------------------------------
        public void DeductBalance(int customerID, decimal amount)
        {
            using (var db = Db())
            {
                var cust = db.Customers.Find(customerID);
                if (cust == null) throw new Exception("Khách hàng không tồn tại.");
                if (cust.Balance < amount) throw new Exception("Số dư không đủ.");
                cust.Balance -= amount;
                cust.TotalSpent += amount;
                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // HELPERS
        // ----------------------------------------------------------------
        public bool UsernameExists(string username)
        {
            using (var db = Db())
                return db.Users.Any(u => u.Username == username);
        }

        public string GenerateNextCustomerCode()
        {
            using (var db = Db())
            {
                int count = db.Customers.Count();
                return $"KH{(count + 1):D3}";
            }
        }

        public DataTable GetTopUpHistory(int customerID)
        {
            // Dùng ADO.NET helper vì EF projection to DataTable cần thêm thư viện
            string sql = @"
                SELECT t.TransactionTime AS ThoiGian,
                       t.Amount         AS SoTienNap,
                       t.BonusAmount    AS Thuong,
                       t.BalanceBefore  AS SoDuTruoc,
                       t.BalanceAfter   AS SoDuSau,
                       t.PaymentMethod  AS HinhThuc,
                       t.Status         AS TrangThai,
                       t.Note           AS GhiChu
                FROM TopUpTransactions t
                WHERE t.CustomerID = @cid
                ORDER BY t.TransactionTime DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new[] { new System.Data.SqlClient.SqlParameter("@cid", customerID) });
        }
    }

    // ── Stub entity classes (chỉ cần nếu CyberDbContext chưa có) ─────────
    // Xoá các class dưới nếu project đã khai báo rồi trong CyberDbContext.cs

}