namespace CyberStationManagement.Models
{
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // Tính từ DB hoặc computed
        public decimal Subtotal
        {
            get => _subtotal > 0 ? _subtotal : Quantity * UnitPrice;
            set => _subtotal = value;
        }
        private decimal _subtotal;
    }
}