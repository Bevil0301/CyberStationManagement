using System;

namespace CyberStationManagement.Models
{
    public class Session
    {
        public int SessionID { get; set; }
        public int? CustomerID { get; set; }
        public int ComputerID { get; set; }
        public int? StaffID { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal PricePerHour { get; set; }
        public decimal? FinalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }

        // Computed tiện dụng — không có trong DB
        public string CustomerName { get; set; }
        public string ComputerCode { get; set; }

        public TimeSpan Duration => EndTime.HasValue
            ? EndTime.Value - StartTime
            : DateTime.Now - StartTime;

        public decimal CurrentAmount =>
            (decimal)Duration.TotalHours * PricePerHour;
    }
}