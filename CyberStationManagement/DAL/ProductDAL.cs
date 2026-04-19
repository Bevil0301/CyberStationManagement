using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CyberStationManagement.Models;

namespace CyberStationManagement.DAL
{
    public class ProductDAL
    {
        public List<Product> GetAll()
        {
            var list = new List<Product>();
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Products ORDER BY CategoryName, ProductName");
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public List<Product> GetAvailable()
        {
            var list = new List<Product>();
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Products WHERE IsAvailable=1 AND StockQuantity>0 ORDER BY CategoryName, ProductName");
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public List<Product> Search(string keyword)
        {
            var list = new List<Product>();
            string sql = @"SELECT * FROM Products
                           WHERE ProductName  LIKE @kw
                              OR ProductCode  LIKE @kw
                              OR CategoryName LIKE @kw
                           ORDER BY CategoryName, ProductName";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@kw", "%" + keyword + "%") });
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public Product GetByID(int productID)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Products WHERE ProductID = @id",
                new[] { new SqlParameter("@id", productID) });
            return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
        }

        public void Add(Product p)
        {
            string sql = @"INSERT INTO Products
                (ProductCode, CategoryName, ProductName, CostPrice, SalePrice,
                 StockQuantity, MinStockLevel, Unit, IsAvailable, ImagePath)
                VALUES (@code, @cat, @name, @cost, @sale,
                        @stock, @min, @unit, @avail, @img)";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@code",  (object)p.ProductCode  ?? DBNull.Value),
                new SqlParameter("@cat",   p.CategoryName),
                new SqlParameter("@name",  p.ProductName),
                new SqlParameter("@cost",  p.CostPrice),
                new SqlParameter("@sale",  p.SalePrice),
                new SqlParameter("@stock", p.StockQuantity),
                new SqlParameter("@min",   p.MinStockLevel),
                new SqlParameter("@unit",  (object)p.Unit         ?? DBNull.Value),
                new SqlParameter("@avail", p.IsAvailable),
                new SqlParameter("@img",   (object)p.ImagePath    ?? DBNull.Value)
            });
        }

        public void Update(Product p)
        {
            string sql = @"UPDATE Products SET
                CategoryName=@cat, ProductName=@name, CostPrice=@cost,
                SalePrice=@sale, StockQuantity=@stock, MinStockLevel=@min,
                Unit=@unit, IsAvailable=@avail, ImagePath=@img
                WHERE ProductID=@id";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[]
            {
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
            });
        }

        public void Delete(int productID)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Products WHERE ProductID = @id",
                new[] { new SqlParameter("@id", productID) });
        }

        public void UpdateStock(int productID, int quantity)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Products SET StockQuantity = StockQuantity + @qty WHERE ProductID = @id",
                new[] {
                    new SqlParameter("@qty", quantity),
                    new SqlParameter("@id",  productID)
                });
        }

        public List<string> GetCategories()
        {
            var list = new List<string>();
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT DISTINCT CategoryName FROM Products ORDER BY CategoryName");
            foreach (DataRow r in dt.Rows) list.Add(r[0].ToString());
            return list;
        }

        public string GenerateNextCode()
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT TOP 1 ProductCode FROM Products WHERE ProductCode IS NOT NULL ORDER BY ProductCode DESC");
            if (dt.Rows.Count == 0) return "SP001";
            string last = dt.Rows[0][0].ToString();
            if (int.TryParse(last.Replace("SP", ""), out int num))
                return "SP" + (num + 1).ToString("D3");
            return "SP001";
        }

        // ================================================================
        // CREATE ORDER
        // Subtotal là COMPUTED COLUMN (Quantity * UnitPrice) PERSISTED
        // => KHÔNG insert cột Subtotal, SQL tự tính
        // ================================================================
        public int CreateOrder(int? sessionID, int? customerID, int? staffID,
                               List<(int productID, int qty, decimal unitPrice)> items,
                               decimal discount, string paymentMethod)
        {
            decimal total = 0;
            foreach (var item in items) total += item.qty * item.unitPrice;
            decimal final = total - discount;

            using (var conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert Order
                        string sqlOrder = @"INSERT INTO Orders
                            (SessionID, CustomerID, StaffID, OrderTime, TotalAmount,
                             DiscountAmount, FinalAmount, PaymentMethod, Status)
                            VALUES (@sid, @cid, @stf, GETDATE(), @total,
                                    @disc, @final, @pay, 'Done');
                            SELECT SCOPE_IDENTITY();";
                        int orderID;
                        using (var cmd = new SqlCommand(sqlOrder, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@sid", (object)sessionID ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@cid", (object)customerID ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@stf", (object)staffID ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@total", total);
                            cmd.Parameters.AddWithValue("@disc", discount);
                            cmd.Parameters.AddWithValue("@final", final);
                            cmd.Parameters.AddWithValue("@pay", paymentMethod ?? "Cash");
                            orderID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Insert OrderDetails — KHÔNG có cột Subtotal (computed)
                        foreach (var item in items)
                        {
                            string sqlDetail = @"INSERT INTO OrderDetails
                                (OrderID, ProductID, Quantity, UnitPrice)
                                VALUES (@oid, @pid, @qty, @up);
                                UPDATE Products SET StockQuantity = StockQuantity - @qty
                                WHERE ProductID = @pid;";
                            using (var cmd = new SqlCommand(sqlDetail, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@oid", orderID);
                                cmd.Parameters.AddWithValue("@pid", item.productID);
                                cmd.Parameters.AddWithValue("@qty", item.qty);
                                cmd.Parameters.AddWithValue("@up", item.unitPrice);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return orderID;
                    }
                    catch { tran.Rollback(); throw; }
                }
            }
        }

        public List<OrderDetail> GetOrderDetails(int orderID)
        {
            var list = new List<OrderDetail>();
            string sql = @"SELECT od.OrderDetailID, od.OrderID, od.ProductID,
                                  od.Quantity, od.UnitPrice, od.Subtotal
                           FROM OrderDetails od
                           WHERE od.OrderID = @oid";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@oid", orderID) });
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new OrderDetail
                {
                    OrderDetailID = (int)r["OrderDetailID"],
                    OrderID = (int)r["OrderID"],
                    ProductID = (int)r["ProductID"],
                    Quantity = (int)r["Quantity"],
                    UnitPrice = (decimal)r["UnitPrice"],
                    Subtotal = r["Subtotal"] == DBNull.Value ? 0 : (decimal)r["Subtotal"]
                });
            }
            return list;
        }

        private Product Map(DataRow r) => new Product
        {
            ProductID = (int)r["ProductID"],
            ProductCode = r["ProductCode"] == DBNull.Value ? "" : r["ProductCode"].ToString(),
            CategoryName = r["CategoryName"].ToString(),
            ProductName = r["ProductName"].ToString(),
            CostPrice = (decimal)r["CostPrice"],
            SalePrice = (decimal)r["SalePrice"],
            StockQuantity = (int)r["StockQuantity"],
            MinStockLevel = r["MinStockLevel"] == DBNull.Value ? 5 : (int)r["MinStockLevel"],
            Unit = r["Unit"] == DBNull.Value ? "" : r["Unit"].ToString(),
            IsAvailable = (bool)r["IsAvailable"],
            ImagePath = r["ImagePath"] == DBNull.Value ? null : r["ImagePath"].ToString()
        };
    }
}