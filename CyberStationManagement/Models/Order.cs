using System;

namespace CyberStationManagement.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int? SessionID { get; set; }
        public int? CustomerID { get; set; }
        public int? StaffID { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }  // Pending / Done / Cancelled
        public DateTime OrderTime { get; set; } = DateTime.Now;
    }
}