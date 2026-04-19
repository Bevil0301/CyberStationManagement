using System;

namespace CyberStationManagement.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public int UserID { get; set; }
        public string CustomerCode { get; set; }
        public decimal Balance { get; set; }
        public decimal TotalSpent { get; set; }
        public int LoyaltyPoints { get; set; }
        public string MembershipLevel { get; set; }
        public DateTime RegisteredAt { get; set; }

        // Join từ Users
        public string Username { get; set; }
        public bool IsActive { get; set; }
        public bool IsLocked { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }
}