using System;

namespace CyberStationManagement.Models
{
    public class StaffModel
    {
        public int StaffID { get; set; }
        public int UserID { get; set; }
        public string StaffCode { get; set; }
        public string Position { get; set; }
        public decimal BaseSalary { get; set; }
        public DateTime HireDate { get; set; }
        public string ContractType { get; set; }  // FullTime / PartTime / Probation
        public bool IsActive { get; set; }

        // Join từ Users
        public string FullName { get; set; }
        public string Username { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public bool IsLocked { get; set; }

        // Tính lương ước tính (26 ngày công/tháng)
        public decimal MonthlySalaryEstimate(int daysWorked)
            => Math.Round(BaseSalary / 26m * daysWorked);
    }
}