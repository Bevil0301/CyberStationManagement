using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using System;
using System.Collections.Generic;

namespace CyberStationManagement.BLL
{
    public class ProductBLL
    {
        private readonly ProductDAL _dal;

        public ProductBLL(ProductDAL dal)
        {
            _dal = dal;
        }

        public List<Product> GetAll() => _dal.GetAll();
        public List<Product> GetAvailable() => _dal.GetAvailable();
        public List<Product> Search(string kw) => _dal.Search(kw);
        public Product GetByID(int id) => _dal.GetByID(id);
        public string GenerateCode() => _dal.GenerateNextCode();
        public List<string> GetCategories() => _dal.GetCategories();
        public List<OrderDetail> GetOrderDetails(int id) => _dal.GetOrderDetails(id);

        // ----------------------------------------------------------------
        // ADD
        // ----------------------------------------------------------------
        public (bool ok, string msg) Add(Product p)
        {
            var err = Validate(p);
            if (err != null) return (false, err);
            try { _dal.Add(p); return (true, "Them san pham thanh cong!"); }
            catch (Exception ex) { return (false, "Loi: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // UPDATE
        // ----------------------------------------------------------------
        public (bool ok, string msg) Update(Product p)
        {
            var err = Validate(p);
            if (err != null) return (false, err);
            try { _dal.Update(p); return (true, "Cap nhat thanh cong!"); }
            catch (Exception ex) { return (false, "Loi: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // DELETE
        // ----------------------------------------------------------------
        public (bool ok, string msg) Delete(int id)
        {
            try { _dal.Delete(id); return (true, "Da xoa san pham."); }
            catch (Exception ex) { return (false, "Khong the xoa: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // ĐẶT HÀNG
        // ----------------------------------------------------------------
        public (bool ok, string msg, int orderID) PlaceOrder(
            int? sessionID, int? customerID, int? staffID,
            List<(int productID, int qty, decimal unitPrice)> items,
            decimal discount, string paymentMethod)
        {
            if (items == null || items.Count == 0)
                return (false, "Gio hang trong.", 0);
            if (discount < 0)
                return (false, "Giam gia khong hop le.", 0);

            foreach (var item in items)
            {
                var prod = _dal.GetByID(item.productID);
                if (prod == null)
                    return (false, $"San pham ID {item.productID} khong ton tai.", 0);
                if (prod.StockQuantity < item.qty)
                    return (false, $"'{prod.ProductName}' khong du hang (con {prod.StockQuantity}).", 0);
            }

            try
            {
                int orderID = _dal.CreateOrder(sessionID, customerID, staffID,
                                               items, discount, paymentMethod);
                return (true, $"Dat hang thanh cong! Ma don #{orderID}", orderID);
            }
            catch (Exception ex)
            {
                return (false, "Loi tao don hang: " + ex.Message, 0);
            }
        }

        // ----------------------------------------------------------------
        // VALIDATION
        // ----------------------------------------------------------------
        private string Validate(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.ProductName)) return "Ten san pham khong duoc de trong.";
            if (string.IsNullOrWhiteSpace(p.CategoryName)) return "Danh muc khong duoc de trong.";
            if (p.SalePrice < 0) return "Gia ban khong duoc am.";
            if (p.CostPrice < 0) return "Gia von khong duoc am.";
            if (p.StockQuantity < 0) return "So luong ton kho khong duoc am.";
            return null;
        }
    }
}