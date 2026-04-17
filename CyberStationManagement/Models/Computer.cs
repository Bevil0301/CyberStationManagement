using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberStationManagement.Models
{
    public class Computer
    {
        public int ComputerID { get; set; }
        public string ComputerCode { get; set; }
        public string AreaName { get; set; }
        public decimal PricePerHour { get; set; }
        public string CPU { get; set; }
        public string RAM { get; set; }
        public string GPU { get; set; }
        public string Status { get; set; } // Available / InUse / Maintenance / Broken
        public string Note { get; set; }
    }
}
