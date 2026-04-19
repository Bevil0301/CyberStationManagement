using System;
using System.Data;
using System.Data.SqlClient;

namespace CyberStationManagement.DAL
{
    public class ReportDAL
    {
        // ================================================================
        // DOANH THU THEO NGÀY
        // ================================================================
        public DataTable GetDailyRevenue(DateTime from, DateTime to)
        {
            string sql = @"SELECT
                CAST(i.InvoiceTime AS DATE)  AS NgayThanhToan,
                COUNT(*)                     AS SoHoaDon,
                SUM(i.ComputerFee)           AS TienMay,
                SUM(i.FoodFee)               AS TienDoAn,
                SUM(i.FinalAmount)           AS TongThu
            FROM Invoices i
            WHERE i.IsPaid = 1
              AND i.InvoiceTime >= @from
              AND i.InvoiceTime <  DATEADD(DAY, 1, @to)
            GROUP BY CAST(i.InvoiceTime AS DATE)
            ORDER BY CAST(i.InvoiceTime AS DATE)";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@from", from.Date),
                new SqlParameter("@to",   to.Date)
            });
        }

        // ================================================================
        // DOANH THU THEO THÁNG
        // ================================================================
        public DataTable GetMonthlyRevenue(int year)
        {
            string sql = @"SELECT
                MONTH(i.InvoiceTime) AS Thang,
                COUNT(*)             AS SoHoaDon,
                SUM(i.ComputerFee)   AS TienMay,
                SUM(i.FoodFee)       AS TienDoAn,
                SUM(i.FinalAmount)   AS TongThu
            FROM Invoices i
            WHERE i.IsPaid = 1 AND YEAR(i.InvoiceTime) = @year
            GROUP BY MONTH(i.InvoiceTime)
            ORDER BY MONTH(i.InvoiceTime)";
            return DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@year", year) });
        }

        // ================================================================
        // SỬ DỤNG MÁY THEO KHU VỰC
        // ================================================================
        public DataTable GetComputerUsageByArea(DateTime from, DateTime to)
        {
            string sql = @"SELECT
                c.AreaName,
                COUNT(DISTINCT s.SessionID)                                          AS SoPhien,
                SUM(ISNULL(s.DurationMinutes, DATEDIFF(MINUTE, s.StartTime, ISNULL(s.EndTime, GETDATE())))) AS TongPhut,
                SUM(ISNULL(s.FinalAmount, 0))                                        AS DoanhThu
            FROM Sessions s
            INNER JOIN Computers c ON s.ComputerID = c.ComputerID
            WHERE s.StartTime >= @from AND s.StartTime <= @to
            GROUP BY c.AreaName
            ORDER BY DoanhThu DESC";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@from", from),
                new SqlParameter("@to",   to)
            });
        }

        // ================================================================
        // TOP SẢN PHẨM BÁN CHẠY
        // ================================================================
        public DataTable GetTopProducts(DateTime from, DateTime to, int top = 10)
        {
            string sql = @"SELECT TOP (@top)
                p.ProductName, p.CategoryName,
                SUM(od.Quantity) AS SoLuongBan,
                SUM(od.Subtotal) AS DoanhThu
            FROM OrderDetails od
            INNER JOIN Products p ON od.ProductID = p.ProductID
            INNER JOIN Orders   o ON od.OrderID   = o.OrderID
            WHERE o.Status = 'Done'
              AND o.OrderTime >= @from AND o.OrderTime <= @to
            GROUP BY p.ProductName, p.CategoryName
            ORDER BY DoanhThu DESC";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@top",  top),
                new SqlParameter("@from", from),
                new SqlParameter("@to",   to)
            });
        }

        // ================================================================
        // TOP KHÁCH HÀNG
        // ================================================================
        public DataTable GetTopCustomers(DateTime from, DateTime to, int top = 10)
        {
            string sql = @"SELECT TOP (@top)
                u.FullName, cu.CustomerCode, cu.MembershipLevel,
                COUNT(DISTINCT i.SessionID) AS SoPhien,
                SUM(i.FinalAmount)          AS TongChiTieu
            FROM Invoices i
            INNER JOIN Customers cu ON i.CustomerID = cu.CustomerID
            INNER JOIN Users     u  ON cu.UserID    = u.UserID
            WHERE i.IsPaid = 1
              AND i.InvoiceTime >= @from AND i.InvoiceTime <= @to
            GROUP BY u.FullName, cu.CustomerCode, cu.MembershipLevel
            ORDER BY TongChiTieu DESC";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@top",  top),
                new SqlParameter("@from", from),
                new SqlParameter("@to",   to)
            });
        }

        // ================================================================
        // KPI DASHBOARD
        // ================================================================
        public DataTable GetDashboardKPI(DateTime forDate)
        {
            string sql = @"SELECT
        (SELECT COUNT(*) FROM Sessions  WHERE Status = 'Active')                    AS PhienHomNay,
        (SELECT ISNULL(SUM(FinalAmount),0) FROM Invoices
            WHERE IsPaid=1 AND CAST(InvoiceTime AS DATE)=@date)                     AS DoanhThuHomNay,
        (SELECT COUNT(*) FROM Computers WHERE Status = 'InUse')                     AS MayDangDung,
        (SELECT COUNT(*) FROM Computers WHERE Status = 'Available')                 AS MayTrong,
        (SELECT COUNT(*) FROM Computers WHERE Status = 'Maintenance')               AS MayBaoTri,
        (SELECT COUNT(*) FROM Products
            WHERE StockQuantity <= MinStockLevel AND IsAvailable = 1)               AS SPSapHet,
        (SELECT ISNULL(SUM(FinalAmount),0) FROM Invoices
            WHERE IsPaid=1
            AND MONTH(InvoiceTime)=MONTH(@date)
            AND YEAR(InvoiceTime)=YEAR(@date))                                      AS DoanhThuThangNay,
        (SELECT COUNT(*) FROM Customers
            WHERE MONTH(RegisteredAt)=MONTH(@date)
            AND YEAR(RegisteredAt)=YEAR(@date))                                     AS KHMoiThangNay";
            return DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@date", forDate.Date) });
        }

        // ================================================================
        // LỊCH SỬ PHIÊN
        // ================================================================
        public DataTable GetSessionHistory(DateTime from, DateTime to, string keyword = "")
        {
            string sql = @"SELECT s.SessionID, c.ComputerCode,
                                  u.FullName AS TenKhachHang,
                                  s.StartTime, s.EndTime,
                                  ISNULL(s.DurationMinutes, DATEDIFF(MINUTE, s.StartTime, ISNULL(s.EndTime, GETDATE()))) AS SoPhut,
                                  s.FinalAmount, s.PaymentMethod, s.Status
                           FROM Sessions s
                           INNER JOIN Computers  c  ON s.ComputerID  = c.ComputerID
                           LEFT JOIN  Customers  cu ON s.CustomerID  = cu.CustomerID
                           LEFT JOIN  Users      u  ON cu.UserID     = u.UserID
                           WHERE s.StartTime >= @from AND s.StartTime <= @to
                             AND (@kw = '' OR c.ComputerCode LIKE @kwLike
                                  OR u.FullName LIKE @kwLike)
                           ORDER BY s.StartTime DESC";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@from",   from),
                new SqlParameter("@to",     to),
                new SqlParameter("@kw",     keyword ?? ""),
                new SqlParameter("@kwLike", "%" + (keyword ?? "") + "%")
            });
        }

        // ================================================================
        // BÁO CÁO LƯƠNG — dùng bảng StaffShifts
        // ================================================================
        public DataTable GetStaffSalaryReport(int month, int year)
        {
            string sql = @"SELECT
                s.StaffCode, u.FullName, s.Position, s.ContractType,
                s.BaseSalary,
                COUNT(w.ShiftLogID)           AS SoCa,
                ISNULL(SUM(w.ActualHours), 0) AS TongGio,
                ROUND(s.BaseSalary / 26.0 * COUNT(w.ShiftLogID), 0) AS LuongUocTinh
            FROM Staff s
            INNER JOIN Users       u ON s.UserID  = u.UserID
            LEFT JOIN  StaffShifts w ON s.StaffID = w.StaffID
                AND MONTH(w.WorkDate) = @month
                AND YEAR(w.WorkDate)  = @year
                AND w.Status IN ('Present', 'Late')
            GROUP BY s.StaffCode, u.FullName, s.Position, s.ContractType, s.BaseSalary
            ORDER BY s.StaffCode";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@month", month),
                new SqlParameter("@year",  year)
            });
        }
    }
}