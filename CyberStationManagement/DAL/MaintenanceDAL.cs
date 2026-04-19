using CyberStationManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CyberStationManagement.DAL
{
    public class MaintenanceDAL
    {
        private const string BASE_SELECT = @"
            SELECT m.MaintenanceID, m.ComputerID, m.StaffID,
                   c.ComputerCode, m.MaintenanceType, m.Issue, m.Solution,
                   m.StartTime, m.EndTime, m.Cost, m.Status, m.Note,
                   ISNULL(u.FullName,'—') AS StaffName
            FROM MaintenanceLogs m
            JOIN Computers c ON m.ComputerID = c.ComputerID
            LEFT JOIN Staff st ON m.StaffID = st.StaffID
            LEFT JOIN Users u  ON st.UserID  = u.UserID";

        public List<MaintenanceModel> GetAll(string statusFilter = null)
        {
            string sql = BASE_SELECT;
            SqlParameter[] prms = null;
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "Tat ca")
            {
                sql += " WHERE m.Status = @s";
                prms = new[] { new SqlParameter("@s", statusFilter) };
            }
            sql += " ORDER BY m.StartTime DESC";
            var list = new List<MaintenanceModel>();
            foreach (DataRow r in DatabaseHelper.ExecuteQuery(sql, prms).Rows)
                list.Add(Map(r));
            return list;
        }

        public List<MaintenanceModel> GetByComputer(int computerID)
        {
            string sql = BASE_SELECT + " WHERE m.ComputerID=@cid ORDER BY m.StartTime DESC";
            var list = new List<MaintenanceModel>();
            foreach (DataRow r in DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@cid", computerID) }).Rows)
                list.Add(Map(r));
            return list;
        }

        public void Add(MaintenanceModel m)
        {
            DatabaseHelper.ExecuteNonQuery(@"
                INSERT INTO MaintenanceLogs
                    (ComputerID,StaffID,MaintenanceType,Issue,Solution,StartTime,EndTime,Cost,Status,Note)
                VALUES (@cid,@sid,@type,@iss,@sol,@st,@et,@cost,@stat,@note)",
                new[] {
                    new SqlParameter("@cid",  m.ComputerID),
                    new SqlParameter("@sid",  (object)m.StaffID ?? DBNull.Value),
                    new SqlParameter("@type", m.MaintenanceType),
                    new SqlParameter("@iss",  (object)m.Issue    ?? DBNull.Value),
                    new SqlParameter("@sol",  (object)m.Solution ?? DBNull.Value),
                    new SqlParameter("@st",   m.StartTime),
                    new SqlParameter("@et",   (object)m.EndTime  ?? DBNull.Value),
                    new SqlParameter("@cost", m.Cost),
                    new SqlParameter("@stat", m.Status),
                    new SqlParameter("@note", (object)m.Note     ?? DBNull.Value)
                });
        }

        public void UpdateStatus(int maintenanceID, string status, DateTime? endTime, decimal cost, string solution)
        {
            DatabaseHelper.ExecuteNonQuery(@"
                UPDATE MaintenanceLogs
                SET Status=@stat, EndTime=@et, Cost=@cost, Solution=@sol
                WHERE MaintenanceID=@id",
                new[] {
                    new SqlParameter("@stat", status),
                    new SqlParameter("@et",   (object)endTime  ?? DBNull.Value),
                    new SqlParameter("@cost", cost),
                    new SqlParameter("@sol",  (object)solution ?? DBNull.Value),
                    new SqlParameter("@id",   maintenanceID)
                });
        }

        public void Delete(int maintenanceID)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM MaintenanceLogs WHERE MaintenanceID=@id",
                new[] { new SqlParameter("@id", maintenanceID) });
        }

        // Thống kê chi phí bảo trì theo tháng
        public DataTable GetCostReport(int month, int year)
        {
            return DatabaseHelper.ExecuteQuery(@"
                SELECT c.ComputerCode, c.AreaName,
                       COUNT(*)        AS SoLan,
                       SUM(m.Cost)     AS TongChiPhi,
                       MAX(m.EndTime)  AS LanCuoi
                FROM MaintenanceLogs m
                JOIN Computers c ON m.ComputerID = c.ComputerID
                WHERE MONTH(m.StartTime)=@m AND YEAR(m.StartTime)=@y
                  AND m.Status='Done'
                GROUP BY c.ComputerCode, c.AreaName
                ORDER BY TongChiPhi DESC",
                new[] {
                    new SqlParameter("@m", month),
                    new SqlParameter("@y", year)
                });
        }

        private static MaintenanceModel Map(DataRow r) => new MaintenanceModel
        {
            MaintenanceID = (int)r["MaintenanceID"],
            ComputerID = (int)r["ComputerID"],
            StaffID = r["StaffID"] == DBNull.Value ? (int?)null : (int)r["StaffID"],
            ComputerCode = r["ComputerCode"].ToString(),
            MaintenanceType = r["MaintenanceType"].ToString(),
            Issue = r["Issue"] == DBNull.Value ? null : r["Issue"].ToString(),
            Solution = r["Solution"] == DBNull.Value ? null : r["Solution"].ToString(),
            StartTime = (DateTime)r["StartTime"],
            EndTime = r["EndTime"] == DBNull.Value ? (DateTime?)null : (DateTime)r["EndTime"],
            Cost = (decimal)r["Cost"],
            Status = r["Status"].ToString(),
            Note = r["Note"] == DBNull.Value ? null : r["Note"].ToString(),
            StaffName = r["StaffName"].ToString()
        };
    }
}