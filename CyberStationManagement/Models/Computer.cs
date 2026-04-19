namespace CyberStationManagement.Models
{
    public class Computer
    {
        public int ComputerID { get; set; }
        public string ComputerCode { get; set; }
        public string AreaName { get; set; }  // VIP/Gaming/Thuong/Pro/Standard/Basic/Cabin
        public decimal PricePerHour { get; set; }
        public string IPAddress { get; set; }
        public string CPU { get; set; }
        public string RAM { get; set; }
        public string GPU { get; set; }
        public string Monitor { get; set; }  // ✅ Thêm cột Monitor từ DB
        public string Status { get; set; }  // Available/InUse/Maintenance/Broken
        public string Note { get; set; }
    }
}