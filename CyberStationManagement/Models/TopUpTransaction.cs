using CyberStationManagement.Models;
using System;

namespace CyberStationManagement.Models
{
    public class TopUpTransaction
    {
        public int TransactionID { get; set; }
        public int CustomerID { get; set; }        // ← thêm
        public int? StaffID { get; set; }          // ← thêm
        public decimal Amount { get; set; }
        public decimal BonusAmount { get; set; }   // ← thêm
        public decimal BalanceBefore { get; set; } // ← thêm
        public decimal BalanceAfter { get; set; }  // ← thêm
        public string PaymentMethod { get; set; }  // ← thêm
        public string TransactionCode { get; set; }// ← thêm
        public DateTime TransactionTime { get; set; } // ← thêm (thay CreatedAt)
        public string Status { get; set; }         // ← thêm
        public string Note { get; set; }
    }
}