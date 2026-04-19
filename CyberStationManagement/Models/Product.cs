namespace CyberStationManagement.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductCode { get; set; }
        public string CategoryName { get; set; }
        public string ProductName { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public int StockQuantity { get; set; }
        public int MinStockLevel { get; set; }
        public string Unit { get; set; }
        public bool IsAvailable { get; set; }

        /// <summary>
        /// Đường dẫn tương đối tới file ảnh, ví dụ: "ProductImages\sp001.jpg"
        /// Null = dùng ảnh mặc định.
        /// </summary>
        public string ImagePath { get; set; }

        // Cảnh báo tồn kho thấp
        public bool IsLowStock => StockQuantity <= MinStockLevel;
    }
}