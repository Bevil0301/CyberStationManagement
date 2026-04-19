using CyberStationManagement.DAL;
using System;
using System.Data;

namespace CyberStationManagement.BLL
{
    public class ReportBLL
    {
        private readonly ReportDAL _dal;

        public ReportBLL() { _dal = new ReportDAL(); }
        public ReportBLL(ReportDAL dal) { _dal = dal; }

        public DataTable GetDailyRevenue(DateTime from, DateTime to)
        {
            if (from > to) throw new ArgumentException("Ngày bắt đầu phải nhỏ hơn ngày kết thúc.");
            return _dal.GetDailyRevenue(from, to);
        }

        public DataTable GetMonthlyRevenue(int year)
        {
            if (year < 2000 || year > DateTime.Now.Year + 1)
                throw new ArgumentException("Năm không hợp lệ.");
            return _dal.GetMonthlyRevenue(year);
        }

        public DataTable GetComputerUsageByArea(DateTime from, DateTime to)
            => _dal.GetComputerUsageByArea(from, to);

        public DataTable GetTopProducts(DateTime from, DateTime to, int top = 10)
            => _dal.GetTopProducts(from, to, top);

        public DataTable GetTopCustomers(DateTime from, DateTime to, int top = 10)
            => _dal.GetTopCustomers(from, to, top);

        public DataTable GetDashboardKPI(DateTime forDate)
            => _dal.GetDashboardKPI(forDate);

        public DataTable GetSessionHistory(DateTime from, DateTime to, string keyword = "")
            => _dal.GetSessionHistory(from, to, keyword);

        public DataTable GetStaffSalaryReport(int month, int year)
            => _dal.GetStaffSalaryReport(month, year);
    }
}