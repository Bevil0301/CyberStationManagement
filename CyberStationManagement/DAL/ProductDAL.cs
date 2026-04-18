using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CyberStationManagement.Models;
using CyberStationManagement.Interfaces;

namespace CyberStationManagement.DAL
{
    public class ProductDAL : IProductDAL
    {

        public int CreateOrder(int? sessionID, int? customerID, int? staffID,
                       List<(int productID, int qty, decimal unitPrice)> items,
                       decimal discount, string paymentMethod)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    decimal total = 0;
                    foreach (var item in items) total += item.qty * item.unitPrice;

                    // 1. Chèn vào bảng Orders
                    string sqlOrder = @"INSERT INTO Orders (SessionID, CustomerID, StaffID, TotalAmount, DiscountAmount, FinalAmount, PaymentMethod, Status) 
                                VALUES (@sid, @cid, @stid, @total, @disc, @final, @pay, 'Done');
                                SELECT SCOPE_IDENTITY();";

                    int orderID;
                    using (var cmd = new SqlCommand(sqlOrder, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@sid", (object)sessionID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@cid", (object)customerID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@stid", (object)staffID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@total", total);
                        cmd.Parameters.AddWithValue("@disc", discount);
                        cmd.Parameters.AddWithValue("@final", total - discount);
                        cmd.Parameters.AddWithValue("@pay", paymentMethod);
                        orderID = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 2. Chèn OrderDetails và Trừ kho
                    foreach (var item in items)
                    {
                        string sqlDetail = "INSERT INTO OrderDetails (OrderID, ProductID, Quantity, UnitPrice) VALUES (@oid, @pid, @q, @p)";
                        using (var cmd = new SqlCommand(sqlDetail, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@oid", orderID);
                            cmd.Parameters.AddWithValue("@pid", item.productID);
                            cmd.Parameters.AddWithValue("@q", item.qty);
                            cmd.Parameters.AddWithValue("@p", item.unitPrice);
                            cmd.ExecuteNonQuery();
                        }

                        string sqlUpdateStock = "UPDATE Products SET StockQuantity = StockQuantity - @q WHERE ProductID = @pid";
                        using (var cmd = new SqlCommand(sqlUpdateStock, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@q", item.qty);
                            cmd.Parameters.AddWithValue("@pid", item.productID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                    return orderID;
                }
                catch { tran.Rollback(); throw; }
            }
        }
        public List<Product> GetAll()
        {
            var list = new List<Product>();
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Products ORDER BY CategoryName, ProductName");
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public List<Product> GetAvailable()
        {
            var list = new List<Product>();
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Products WHERE IsAvailable = 1 AND StockQuantity > 0");
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public Product GetByID(int productID)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Products WHERE ProductID = @id",
                new[] { new SqlParameter("@id", productID) });
            return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
        }

        public bool Add(Product p)
        {
            string sql = @"INSERT INTO Products (ProductCode, CategoryName, ProductName, CostPrice, SalePrice, StockQuantity, MinStockLevel, Unit, IsAvailable) 
                           VALUES (@code, @cat, @name, @cost, @sale, @stock, @min, @unit, @avail)";
            return DatabaseHelper.ExecuteNonQuery(sql, new[] {
                new SqlParameter("@code", p.ProductCode),
                new SqlParameter("@cat", p.CategoryName),
                new SqlParameter("@name", p.ProductName),
                new SqlParameter("@cost", p.CostPrice),
                new SqlParameter("@sale", p.SalePrice),
                new SqlParameter("@stock", p.StockQuantity),
                new SqlParameter("@min", p.MinStockLevel),
                new SqlParameter("@unit", p.Unit),
                new SqlParameter("@avail", p.IsAvailable)
            }) > 0;
        }

        public bool Update(Product p)
        {
            string sql = @"UPDATE Products SET CategoryName=@cat, ProductName=@name, CostPrice=@cost, SalePrice=@sale, 
                           StockQuantity=@stock, MinStockLevel=@min, Unit=@unit, IsAvailable=@avail WHERE ProductID=@id";
            return DatabaseHelper.ExecuteNonQuery(sql, new[] {
                new SqlParameter("@cat", p.CategoryName),
                new SqlParameter("@name", p.ProductName),
                new SqlParameter("@cost", p.CostPrice),
                new SqlParameter("@sale", p.SalePrice),
                new SqlParameter("@stock", p.StockQuantity),
                new SqlParameter("@min", p.MinStockLevel),
                new SqlParameter("@unit", p.Unit),
                new SqlParameter("@avail", p.IsAvailable),
                new SqlParameter("@id", p.ProductID)
            }) > 0;
        }

        public bool Delete(int productID)
        {
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM Products WHERE ProductID = @id",
                new[] { new SqlParameter("@id", productID) }) > 0;
        }

        public bool UpdateStock(int productID, int quantity)
        {
            return DatabaseHelper.ExecuteNonQuery("UPDATE Products SET StockQuantity = StockQuantity + @q WHERE ProductID = @id",
                new[] { new SqlParameter("@q", quantity), new SqlParameter("@id", productID) }) > 0;
        }

        public List<Product> Search(string keyword) { return new List<Product>(); }
        public string GenerateNextCode() { return "SP001"; }
        public List<string> GetCategories() { return new List<string>(); }
        public List<OrderDetail> GetOrderDetails(int orderId) { return new List<OrderDetail>(); }

        private Product Map(DataRow r) => new Product
        {
            ProductID = (int)r["ProductID"],
            ProductCode = r["ProductCode"].ToString(),
            CategoryName = r["CategoryName"].ToString(),
            ProductName = r["ProductName"].ToString(),
            CostPrice = (decimal)r["CostPrice"],
            SalePrice = (decimal)r["SalePrice"],
            StockQuantity = (int)r["StockQuantity"],
            MinStockLevel = (int)r["MinStockLevel"],
            Unit = r["Unit"].ToString(),
            IsAvailable = (bool)r["IsAvailable"]
        };

    }
}