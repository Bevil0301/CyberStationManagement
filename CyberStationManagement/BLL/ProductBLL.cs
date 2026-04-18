using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace CyberStationManagement.BLL
{
    public class ProductBLL
    {
        private readonly ProductDAL _dal = new ProductDAL();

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
        public List<OrderDetail> GetOrderDetails(int orderId)
        {
            return _dal.GetOrderDetails(orderId);
        }

        // ----------------------------------------------------------------
        // ADD
        // ----------------------------------------------------------------
        public (bool ok, string msg) Add(Product p)
        {
            var err = Validate(p);
            if (err != null) return (false, err);
            try
            {
                _dal.Add(p);
                return (true, "Thêm sản phẩm thành công!");
            }
            catch (Exception ex) { return (false, "Lỗi: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // UPDATE
        // ----------------------------------------------------------------
        public (bool ok, string msg) Update(Product p)
        {
            var err = Validate(p);
            if (err != null) return (false, err);
            try
            {
                _dal.Update(p);
                return (true, "Cập nhật thành công!");
            }
            catch (Exception ex) { return (false, "Lỗi: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // DELETE
        // ----------------------------------------------------------------
        public (bool ok, string msg) Delete(int id)
        {
            try
            {
                _dal.Delete(id);
                return (true, "Đã xoá sản phẩm.");
            }
            catch (Exception ex) { return (false, "Không thể xoá: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // ĐẶT HÀNG (tạo order từ danh sách items)
        // ----------------------------------------------------------------
        public (bool ok, string msg, int orderID) PlaceOrder(
            int? sessionID, int? customerID, int? staffID,
            List<(int productID, int qty, decimal unitPrice)> items,
            decimal discount, string paymentMethod)
        {
            if (items == null || items.Count == 0)
                return (false, "Giỏ hàng trống.", 0);
            if (discount < 0)
                return (false, "Giảm giá không hợp lệ.", 0);

            // Kiểm tra stock
            foreach (var (pid, qty, _) in items)
            {
                var prod = _dal.GetByID(pid);
                if (prod == null)
                    return (false, $"Sản phẩm ID {pid} không tồn tại.", 0);
                if (prod.StockQuantity < qty)
                    return (false, $"'{prod.ProductName}' không đủ hàng (còn {prod.StockQuantity}).", 0);
            }

            try
            {
                int orderID = _dal.CreateOrder(sessionID, customerID, staffID, items, discount, paymentMethod);
                return (true, $"Đặt hàng thành công! Mã đơn #{orderID}", orderID);
            }
            catch (Exception ex)
            {
                return (false, "Lỗi tạo đơn hàng: " + ex.Message, 0);
            }
        }

        // ----------------------------------------------------------------
        // VALIDATION
        // ----------------------------------------------------------------
        private string Validate(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.ProductName)) return "Tên sản phẩm không được để trống.";
            if (string.IsNullOrWhiteSpace(p.CategoryName)) return "Danh mục không được để trống.";
            if (p.SalePrice < 0) return "Giá bán không được âm.";
            if (p.CostPrice < 0) return "Giá vốn không được âm.";
            if (p.StockQuantity < 0) return "Số lượng tồn kho không được âm.";
            return null;
        }
        private void pnlMain_Paint(object sender, PaintEventArgs e) { }
        private void lblPassword_Click(object sender, EventArgs e) { }
        private void pnlUserWrapper_Paint(object sender, PaintEventArgs e) { }
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
    }
}
