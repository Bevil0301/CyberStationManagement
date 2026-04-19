using System;
using System.Data;
using System.Data.SqlClient;

namespace CyberStationManagement.DAL
{
    public class ReportDAL
    {
        // ================================================================
        // 1. DOANH THU THEO NGÀY
        // FIX: Dùng LEFT JOIN + GROUP BY thay vì subquery trong SUM()
        // ================================================================
        public DataTable GetDailyRevenue(DateTime fromDate, DateTime toDate)
        {
            string sql = @"
                SELECT
                    CAST(s.EndTime AS DATE)                AS NgayKetThuc,
                    COUNT(DISTINCT s.SessionID)            AS SoPhien,
                    ISNULL(SUM(s.FinalAmount), 0)          AS DoanhThuMay,
                    ISNULL(SUM(od.Subtotal), 0)            AS DoanhThuDoAn,
                    ISNULL(SUM(s.FinalAmount), 0)
                        + ISNULL(SUM(od.Subtotal), 0)      AS TongDoanhThu
                FROM Sessions s
                LEFT JOIN Orders o
                    ON  o.SessionID = s.SessionID
                    AND o.Status    = 'Done'
                LEFT JOIN OrderDetails od
                    ON  od.OrderID  = o.OrderID
                WHERE s.Status  = 'Completed'
                  AND s.EndTime >= @From
                  AND s.EndTime <  DATEADD(DAY, 1, @To)
                GROUP BY CAST(s.EndTime AS DATE)
                ORDER BY NgayKetThuc";

            return DatabaseHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@From", fromDate.Date),
                new SqlParameter("@To",   toDate.Date)
            });
        }

        // ================================================================
        // 2. DOANH THU THEO THÁNG
        // FIX: Dùng JOIN thay vì correlated subquery
        // ================================================================
        public DataTable GetMonthlyRevenue(int year)
        {
            string sql = @"
                SELECT
                    MONTH(s.EndTime)                        AS Thang,
                    COUNT(DISTINCT s.SessionID)             AS SoPhien,
                    ISNULL(SUM(s.FinalAmount), 0)           AS DoanhThuMay,
                    ISNULL(SUM(od.Subtotal), 0)             AS DoanhThuDoAn,
                    ISNULL(SUM(s.FinalAmount), 0)
                        + ISNULL(SUM(od.Subtotal), 0)       AS TongDoanhThu
                FROM Sessions s
                LEFT JOIN Orders o
                    ON  o.SessionID = s.SessionID
                    AND o.Status    = 'Done'
                LEFT JOIN OrderDetails od
                    ON  od.OrderID  = o.OrderID
                WHERE s.Status   = 'Completed'
                  AND YEAR(s.EndTime) = @Year
                GROUP BY MONTH(s.EndTime)
                ORDER BY Thang";

            return DatabaseHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@Year", year)
            });
        }

        // ================================================================
        // 3. THỐNG KÊ SỬ DỤNG MÁY THEO KHU VỰC
        // ================================================================
        public DataTable GetComputerUsageByArea(DateTime fromDate, DateTime toDate)
        {
            string sql = @"
                SELECT
                    c.AreaName                              AS KhuVuc,
                    COUNT(DISTINCT c.ComputerID)            AS SoMay,
                    COUNT(DISTINCT s.SessionID)             AS TongPhien,
                    ISNULL(SUM(s.DurationMinutes), 0)       AS TongPhutSuDung,
                    ISNULL(SUM(s.FinalAmount), 0)           AS DoanhThu
                FROM Computers c
                LEFT JOIN Sessions s
                    ON  s.ComputerID = c.ComputerID
                    AND s.Status     = 'Completed'
                    AND s.EndTime   >= @From
                    AND s.EndTime   <  DATEADD(DAY,1,@To)
                GROUP BY c.AreaName
                ORDER BY DoanhThu DESC";

            return DatabaseHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@From", fromDate.Date),
                new SqlParameter("@To",   toDate.Date)
            });
        }

        // ================================================================
        // 4. TOP SẢN PHẨM BÁN CHẠY
        // ================================================================
        public DataTable GetTopProducts(DateTime fromDate, DateTime toDate, int top = 10)
        {
            string sql = @"
                SELECT TOP (@Top)
                    p.ProductCode                               AS MaSP,
                    p.ProductName                               AS TenSanPham,
                    p.CategoryName                              AS DanhMuc,
                    SUM(od.Quantity)                            AS SoLuongBan,
                    SUM(od.Quantity * od.UnitPrice)             AS DoanhThu,
                    SUM(od.Quantity * p.CostPrice)              AS TongGiaVon,
                    SUM(od.Quantity * od.UnitPrice)
                        - SUM(od.Quantity * p.CostPrice)        AS LoiNhuan
                FROM OrderDetails od
                JOIN Products p ON od.ProductID = p.ProductID
                JOIN Orders   o ON od.OrderID   = o.OrderID
                WHERE o.Status     = 'Done'
                  AND o.OrderTime >= @From
                  AND o.OrderTime <  DATEADD(DAY, 1, @To)
                GROUP BY p.ProductCode, p.ProductName, p.CategoryName
                ORDER BY SoLuongBan DESC";

            return DatabaseHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@Top",  top),
                new SqlParameter("@From", fromDate.Date),
                new SqlParameter("@To",   toDate.Date)
            });
        }

        // ================================================================
        // 5. TOP KHÁCH HÀNG CHI NHIỀU NHẤT
        // ================================================================
        public DataTable GetTopCustomers(DateTime fromDate, DateTime toDate, int top = 10)
        {
            string sql = @"
                SELECT TOP (@Top)
                    cu.CustomerCode                         AS MaKH,
                    u.FullName                              AS HoTen,
                    cu.MembershipLevel                      AS HangTV,
                    COUNT(DISTINCT s.SessionID)             AS SoPhien,
                    ISNULL(SUM(s.FinalAmount), 0)           AS ChiTieuMay,
                    ISNULL(SUM(od.Quantity * od.UnitPrice),0) AS ChiTieuDoAn,
                    ISNULL(SUM(s.FinalAmount),0)
                        + ISNULL(SUM(od.Quantity * od.UnitPrice),0) AS TongChiTieu
                FROM Customers cu
                JOIN Users u    ON cu.UserID     = u.UserID
                LEFT JOIN Sessions s
                    ON  s.CustomerID = cu.CustomerID
                    AND s.Status     = 'Completed'
                    AND s.EndTime   >= @From
                    AND s.EndTime   <  DATEADD(DAY,1,@To)
                LEFT JOIN Orders o
                    ON  o.CustomerID = cu.CustomerID
                    AND o.Status     = 'Done'
                    AND o.OrderTime >= @From
                    AND o.OrderTime <  DATEADD(DAY,1,@To)
                LEFT JOIN OrderDetails od ON od.OrderID = o.OrderID
                GROUP BY cu.CustomerCode, u.FullName, cu.MembershipLevel
                ORDER BY TongChiTieu DESC";

            return DatabaseHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@Top",  top),
                new SqlParameter("@From", fromDate.Date),
                new SqlParameter("@To",   toDate.Date)
            });
        }

        // ================================================================
        // 6. DASHBOARD KPI
        // ================================================================
        public DataTable GetDashboardKPI(DateTime forDate)
        {
            string sql = @"
                SELECT
                    (SELECT COUNT(*)
                     FROM Sessions
                     WHERE CAST(EndTime AS DATE) = @Date
                       AND Status = 'Completed')            AS PhienHomNay,

                    (SELECT ISNULL(SUM(FinalAmount), 0)
                     FROM Sessions
                     WHERE CAST(EndTime AS DATE) = @Date
                       AND Status = 'Completed')            AS DoanhThuHomNay,

                    (SELECT COUNT(*)
                     FROM Computers WHERE Status = 'InUse')    AS MayDangDung,

                    (SELECT COUNT(*)
                     FROM Computers WHERE Status = 'Available') AS MayTrong,

                    (SELECT COUNT(*)
                     FROM Computers WHERE Status = 'Maintenance') AS MayBaoTri,

                    (SELECT COUNT(*)
                     FROM Products
                     WHERE StockQuantity <= MinStockLevel
                       AND IsAvailable = 1)                 AS SPSapHet,

                    (SELECT ISNULL(SUM(FinalAmount), 0)
                     FROM Sessions
                     WHERE YEAR(EndTime)  = YEAR(@Date)
                       AND MONTH(EndTime) = MONTH(@Date)
                       AND Status = 'Completed')            AS DoanhThuThangNay,

                    (SELECT COUNT(*)
                     FROM Customers
                     WHERE YEAR(RegisteredAt)  = YEAR(@Date)
                       AND MONTH(RegisteredAt) = MONTH(@Date)) AS KHMoiThangNay";

            return DatabaseHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@Date", forDate.Date)
            });
        }

        // ================================================================
        // 7. LỊCH SỬ PHIÊN SỬ DỤNG
        // ================================================================
        public DataTable GetSessionHistory(DateTime fromDate, DateTime toDate,
                                           string keyword = "")
        {
            string sql = @"
                SELECT
                    s.SessionID,
                    c.ComputerCode                              AS MaMay,
                    c.AreaName                                  AS KhuVuc,
                    ISNULL(u.FullName, N'Vang lai')             AS KhachHang,
                    FORMAT(s.StartTime, 'dd/MM/yyyy HH:mm')     AS GioVao,
                    FORMAT(s.EndTime,   'dd/MM/yyyy HH:mm')     AS GioRa,
                    s.DurationMinutes                           AS ThoiGian,
                    s.PricePerHour                              AS GiaGio,
                    ISNULL(s.FinalAmount, 0)                    AS ThanhTien,
                    ISNULL(s.PaymentMethod, '')                 AS HinhThucTT,
                    s.Status                                    AS TrangThai
                FROM Sessions s
                JOIN  Computers c  ON s.ComputerID  = c.ComputerID
                LEFT JOIN Customers cu ON s.CustomerID = cu.CustomerID
                LEFT JOIN Users     u  ON cu.UserID    = u.UserID
                WHERE s.StartTime >= @From
                  AND s.StartTime <  DATEADD(DAY, 1, @To)
                  AND (@Kw = '' OR u.FullName      LIKE '%' + @Kw + '%'
                               OR c.ComputerCode  LIKE '%' + @Kw + '%')
                ORDER BY s.StartTime DESC";

            return DatabaseHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@From", fromDate.Date),
                new SqlParameter("@To",   toDate.Date),
                new SqlParameter("@Kw",   keyword ?? "")
            });
        }

        // ================================================================
        // 8. BÁO CÁO LƯƠNG NHÂN VIÊN
        // ================================================================
        public DataTable GetStaffSalaryReport(int month, int year)
        {
            string sql = @"
                SELECT
                    st.StaffCode                            AS MaNV,
                    u.FullName                              AS HoTen,
                    st.Position                             AS ChucVu,
                    st.BaseSalary                           AS LuongCoBan,
                    COUNT(ss.ShiftLogID)                    AS SoCa,
                    ISNULL(SUM(ss.ActualHours), 0)          AS TongGio,
                    ROUND(st.BaseSalary / 26.0
                          * COUNT(ss.ShiftLogID), 0)        AS LuongUocTinh
                FROM Staff st
                JOIN  Users      u  ON st.UserID   = u.UserID
                LEFT JOIN StaffShifts ss
                    ON  ss.StaffID    = st.StaffID
                    AND MONTH(ss.WorkDate) = @Month
                    AND YEAR(ss.WorkDate)  = @Year
                    AND ss.Status IN ('Present','Late')
                GROUP BY st.StaffCode, u.FullName, st.Position, st.BaseSalary
                ORDER BY u.FullName";

            return DatabaseHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@Month", month),
                new SqlParameter("@Year",  year)
            });
        }
    }
}