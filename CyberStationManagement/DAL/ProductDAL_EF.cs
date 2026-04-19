using CyberStationManagement.DAL.EF;
using CyberStationManagement.Interfaces;
using CyberStationManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberStationManagement.DAL
{
    /// <summary>
    /// Phiên bản Entity Framework của ProductDAL.
    /// Dùng thay thế ProductDAL (ADO.NET) bằng cách truyền vào ProductBLL.
    /// </summary>
    public class ProductDAL_EF : IProductDAL
    {
        private readonly CyberDbContext _db = new CyberDbContext();

        public List<Product> GetAll()
            => _db.Products.OrderBy(p => p.CategoryName).ThenBy(p => p.ProductName).ToList();

        public List<Product> GetAvailable()
            => _db.Products.Where(p => p.IsAvailable && p.StockQuantity > 0).ToList();

        public Product GetByID(int productID)
            => _db.Products.Find(productID);

        public bool Add(Product p)
        {
            _db.Products.Add(p);
            return _db.SaveChanges() > 0;
        }

        public bool Update(Product p)
        {
            var existing = _db.Products.Find(p.ProductID);
            if (existing == null) return false;
            _db.Entry(existing).CurrentValues.SetValues(p);
            return _db.SaveChanges() > 0;
        }

        public bool Delete(int productID)
        {
            var p = _db.Products.Find(productID);
            if (p == null) return false;
            _db.Products.Remove(p);
            return _db.SaveChanges() > 0;
        }

        public bool UpdateStock(int productID, int quantity)
        {
            var p = _db.Products.Find(productID);
            if (p == null) return false;
            p.StockQuantity += quantity;
            return _db.SaveChanges() > 0;
        }

        public int CreateOrder(int? sessionID, int? customerID, int? staffID,
                               List<(int productID, int qty, decimal unitPrice)> items,
                               decimal discount, string paymentMethod)
        {
            using (var db = new CyberDbContext())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    decimal total = 0;
                    foreach (var item in items) total += item.qty * item.unitPrice;

                    var order = new Order
                    {
                        SessionID = sessionID,
                        CustomerID = customerID,
                        StaffID = staffID,
                        TotalAmount = total,
                        DiscountAmount = discount,
                        FinalAmount = total - discount,
                        PaymentMethod = paymentMethod,
                        Status = "Done",
                        OrderTime = DateTime.Now
                    };
                    db.Orders.Add(order);
                    db.SaveChanges();

                    foreach (var item in items)
                    {
                        db.OrderDetails.Add(new OrderDetail
                        {
                            OrderID = order.OrderID,
                            ProductID = item.productID,
                            Quantity = item.qty,
                            UnitPrice = item.unitPrice
                        });

                        var product = db.Products.Find(item.productID);
                        if (product != null) product.StockQuantity -= item.qty;
                    }

                    db.SaveChanges();
                    tran.Commit();
                    return order.OrderID;
                }
                catch { tran.Rollback(); throw; }
            }
        }
    }
}