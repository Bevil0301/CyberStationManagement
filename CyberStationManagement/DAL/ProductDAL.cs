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
        // ----------------------------------------------------------------
        // GET ALL
        // ----------------------------------------------------------------
        public List<Product> GetAll()
        {
            var list = new List<Product>();
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Products ORDER BY CategoryName, ProductName");
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public List<Product> GetAvailable()
        {
            var list = new List<Product>();
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Products WHERE IsAvailable = 1 AND StockQuantity > 0");
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public Product GetByID(int productID)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Products WHERE ProductID = @id",
                new[] { new SqlParameter("@id", productID) });
            return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
        }

        // ----------------------------------------------------------------
        // SEARCH
        // ----------------------------------------------------------------
        public List<Product> Search(string keyword)
        {
            var list = new List<Product>();
            if (string.IsNullOrWhiteSpace(keyword)) return GetAll();
            DataTable dt = DatabaseHelper.ExecuteQuery(
                @"SELECT * FROM Products
                  WHERE ProductName LIKE @kw OR ProductCode LIKE @kw OR CategoryName LIKE @kw
                  ORDER BY CategoryName, ProductName",
                new[] { new SqlParameter("@kw", $"%{keyword}%") });
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        // ----------------------------------------------------------------
        // GENERATE CODE
        // ----------------------------------------------------------------
        public string GenerateNextCode()
        {
            object val = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Products");
            int n = val == DBNull.Value ? 0 : (int)val;
            return $"SP{(n + 1):D3}";
        }

        // ----------------------------------------------------------------
        // CATEGORIES
        // ----------------------------------------------------------------
        public List<string> GetCategories()
        {
            var list = new List<string>();
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT DISTINCT CategoryName FROM Products ORDER BY CategoryName");
            foreach (DataRow r in dt.Rows) list.Add(r[0].ToString());
            return list;
        }

        // ----------------------------------------------------------------
        // ADD — bao gồm ImagePath
        // ----------------------------------------------------------------
        public bool Add(Product p)
        {
            string sql = @"
                INSERT INTO Products
                    (ProductCode, CategoryName, ProductName, CostPrice, SalePrice,
                     StockQuantity, MinStockLevel, Unit, IsAvailable, ImagePath)
                VALUES
                    (@code, @cat, @name, @cost, @sale,
                     @stock, @min, @unit, @avail, @img)";
            return DatabaseHelper.ExecuteNonQuery(sql, new[] {
                new SqlParameter("@code",  p.ProductCode),
                new SqlParameter("@cat",   p.CategoryName),
                new SqlParameter("@name",  p.ProductName),
                new SqlParameter("@cost",  p.CostPrice),
                new SqlParameter("@sale",  p.SalePrice),
                new SqlParameter("@stock", p.StockQuantity),
                new SqlParameter("@min",   p.MinStockLevel),
                new SqlParameter("@unit",  (object)p.Unit      ?? DBNull.Value),
                new SqlParameter("@avail", p.IsAvailable),
                new SqlParameter("@img",   (object)p.ImagePath ?? DBNull.Value)
            }) > 0;
        }

        // ----------------------------------------------------------------
        // UPDATE — bao gồm ImagePath
        // ----------------------------------------------------------------
        public bool Update(Product p)
        {
            string sql = @"
                UPDATE Products SET
                    CategoryName   = @cat,
                    ProductName    = @name,
                    CostPrice      = @cost,
                    SalePrice      = @sale,
                    StockQuantity  = @stock,
                    MinStockLevel  = @min,
                    Unit           = @unit,
                    IsAvailable    = @avail,
                    ImagePath      = @img
                WHERE ProductID = @id";
            return DatabaseHelper.ExecuteNonQuery(sql, new[] {
                new SqlParameter("@cat",   p.CategoryName),
                new SqlParameter("@name",  p.ProductName),
                new SqlParameter("@cost",  p.CostPrice),
                new SqlParameter("@sale",  p.SalePrice),
                new SqlParameter("@stock", p.StockQuantity),
                new SqlParameter("@min",   p.MinStockLevel),
                new SqlParameter("@unit",  (object)p.Unit      ?? DBNull.Value),
                new SqlParameter("@avail", p.IsAvailable),
                new SqlParameter("@img",   (object)p.ImagePath ?? DBNull.Value),
                new SqlParameter("@id",    p.ProductID)
            }) > 0;
        }

        // ----------------------------------------------------------------
        // DELETE
        // ----------------------------------------------------------------
        public bool Delete(int productID)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Products WHERE ProductID = @id",
                new[] { new SqlParameter("@id", productID) }) > 0;
        }

        public bool UpdateStock(int productID, int quantity)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "UPDATE Products SET StockQuantity = StockQuantity + @q WHERE ProductID = @id",
                new[] { new SqlParameter("@q", quantity), new SqlParameter("@id", productID) }) > 0;
        }

        // ----------------------------------------------------------------
        // ORDER DETAILS — Subtotal tính từ Quantity * UnitPrice (không đọc từ DB)
        // ----------------------------------------------------------------
        public List<OrderDetail> GetOrderDetails(int orderId)
        {
            var list = new List<OrderDetail>();
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM OrderDetails WHERE OrderID = @id",
                new[] { new SqlParameter("@id", orderId) });
            foreach (DataRow r in dt.Rows)
                list.Add(new OrderDetail
                {
                    OrderDetailID = (int)r["OrderDetailID"],
                    OrderID = (int)r["OrderID"],
                    ProductID = (int)r["ProductID"],
                    Quantity = (int)r["Quantity"],
                    UnitPrice = (decimal)r["UnitPrice"]
                    // Subtotal tự tính: Quantity * UnitPrice (computed property)
                });
            return list;
        }

        // ----------------------------------------------------------------
        // CREATE ORDER
        // ----------------------------------------------------------------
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

                    string sqlOrder = @"
                        INSERT INTO Orders
                            (SessionID, CustomerID, StaffID, TotalAmount, DiscountAmount,
                             FinalAmount, PaymentMethod, Status)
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

                    foreach (var item in items)
                    {
                        using (var cmd = new SqlCommand(
                            "INSERT INTO OrderDetails (OrderID, ProductID, Quantity, UnitPrice) VALUES (@oid, @pid, @q, @p)",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@oid", orderID);
                            cmd.Parameters.AddWithValue("@pid", item.productID);
                            cmd.Parameters.AddWithValue("@q", item.qty);
                            cmd.Parameters.AddWithValue("@p", item.unitPrice);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand(
                            "UPDATE Products SET StockQuantity = StockQuantity - @q WHERE ProductID = @pid",
                            conn, tran))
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

        // ----------------------------------------------------------------
        // MAPPER — đọc ImagePath an toàn nếu cột tồn tại
        // ----------------------------------------------------------------
        private Product Map(DataRow r) => new Product
        {
            ProductID = (int)r["ProductID"],
            ProductCode = r["ProductCode"] == DBNull.Value ? "" : r["ProductCode"].ToString(),
            CategoryName = r["CategoryName"].ToString(),
            ProductName = r["ProductName"].ToString(),
            CostPrice = (decimal)r["CostPrice"],
            SalePrice = (decimal)r["SalePrice"],
            StockQuantity = (int)r["StockQuantity"],
            MinStockLevel = (int)r["MinStockLevel"],
            Unit = r["Unit"] == DBNull.Value ? "" : r["Unit"].ToString(),
            IsAvailable = (bool)r["IsAvailable"],
            ImagePath = r.Table.Columns.Contains("ImagePath") && r["ImagePath"] != DBNull.Value
                            ? r["ImagePath"].ToString() : null
        };
    }
}