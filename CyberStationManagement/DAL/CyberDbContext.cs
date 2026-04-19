using CyberStationManagement.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Runtime.Remoting.Contexts;

namespace CyberStationManagement.DAL.EF
{
    // Lớp này kế thừa từ DbContext của Entity Framework
    public class CyberDbContext : DbContext
    {
        // 1. Khởi tạo và trỏ đến tên ConnectionString trong App.config
        public CyberDbContext() : base("name=CyberDB")
        {
            // Vô hiệu hóa việc tự động tạo DB nếu bạn đã tạo DB bằng SQL script trước đó
            Database.SetInitializer<CyberDbContext>(null);
        }

        // 2. Khai báo các tập thực thể (tương ứng với các bảng trong SQL)
        public DbSet<Computer> Computers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<TopUpTransaction> TopUpTransactions { get; set; }

        // 3. Cấu hình chi tiết (Fluent API) nếu tên cột hoặc kiểu dữ liệu khác biệt
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ví dụ: Chỉ định rõ bảng Computers trong DB
            modelBuilder.Entity<Computer>().ToTable("Computers");

            // Nếu khóa chính không phải là "Id" (của bạn là ComputerID)
            modelBuilder.Entity<Computer>().HasKey(c => c.ComputerID);
        }
    }
}