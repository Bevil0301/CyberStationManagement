// ============================================================
// MaintenanceModel.cs
// ============================================================
using System;

namespace CyberStationManagement.Models
{
    public class MaintenanceModel
    {
        public int MaintenanceID { get; set; }
        public int ComputerID { get; set; }
        public int? StaffID { get; set; }
        public string ComputerCode { get; set; }
        public string MaintenanceType { get; set; }  // Preventive/Corrective/Upgrade
        public string Issue { get; set; }
        public string Solution { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal Cost { get; set; }
        public string Status { get; set; }  // Pending/InProgress/Done
        public string Note { get; set; }
        public string StaffName { get; set; }

        public string DurationStr => EndTime.HasValue
            ? $"{(EndTime.Value - StartTime).TotalHours:N1} gio"
            : "Dang xu ly";
    }
}