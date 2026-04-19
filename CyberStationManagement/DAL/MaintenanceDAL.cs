using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CyberStationManagement.Models;

namespace CyberStationManagement.DAL
{
    public class MaintenanceDAL
    {
        // ================================================================
        // GET ALL
        // ================================================================
        public List<MaintenanceModel> GetAll(string statusFilter = null)
        {
            var list = new List<MaintenanceModel>();
            string sql = @"SELECT m.MaintenanceID, m.ComputerID, m.StaffID,
                                  c.ComputerCode,
                                  m.MaintenanceType, m.Issue, m.Solution,
                                  m.StartTime, m.EndTime, m.Cost, m.Status, m.Note,
                                  u.FullName AS StaffName
                           FROM MaintenanceLogs m
                           INNER JOIN Computers c  ON m.ComputerID = c.ComputerID
                           LEFT JOIN  Staff     s  ON m.StaffID    = s.StaffID
                           LEFT JOIN  Users     u  ON s.UserID     = u.UserID
                           WHERE @status IS NULL OR m.Status = @status
                           ORDER BY m.StartTime DESC";
            var dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@status",
                    string.IsNullOrEmpty(statusFilter) ? (object)DBNull.Value : statusFilter)
            });
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        // ================================================================
        // GET BY COMPUTER
        // ================================================================
        public List<MaintenanceModel> GetByComputer(int computerID)
        {
            var list = new List<MaintenanceModel>();
            string sql = @"SELECT m.MaintenanceID, m.ComputerID, m.StaffID,
                                  c.ComputerCode,
                                  m.MaintenanceType, m.Issue, m.Solution,
                                  m.StartTime, m.EndTime, m.Cost, m.Status, m.Note,
                                  u.FullName AS StaffName
                           FROM MaintenanceLogs m
                           INNER JOIN Computers c  ON m.ComputerID = c.ComputerID
                           LEFT JOIN  Staff     s  ON m.StaffID    = s.StaffID
                           LEFT JOIN  Users     u  ON s.UserID     = u.UserID
                           WHERE m.ComputerID = @cid
                           ORDER BY m.StartTime DESC";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@cid", computerID) });
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        // ================================================================
        // ADD
        // ================================================================
        public void Add(MaintenanceModel m)
        {
            string sql = @"INSERT INTO MaintenanceLogs
                (ComputerID, StaffID, MaintenanceType, Issue, Solution,
                 StartTime, Cost, Status, Note)
                VALUES (@cid, @stf, @type, @issue, @sol,
                        @start, @cost, @status, @note)";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@cid",    m.ComputerID),
                new SqlParameter("@stf",    (object)m.StaffID       ?? DBNull.Value),
                new SqlParameter("@type",   m.MaintenanceType),
                new SqlParameter("@issue",  (object)m.Issue         ?? DBNull.Value),
                new SqlParameter("@sol",    (object)m.Solution      ?? DBNull.Value),
                new SqlParameter("@start",  m.StartTime),
                new SqlParameter("@cost",   m.Cost),
                new SqlParameter("@status", m.Status ?? "Pending"),
                new SqlParameter("@note",   (object)m.Note          ?? DBNull.Value)
            });
        }

        // ================================================================
        // UPDATE STATUS — Status: Pending / InProgress / Done
        // ================================================================
        public void UpdateStatus(int maintenanceID, string newStatus,
                                 DateTime? endTime, decimal cost, string solution)
        {
            string sql = @"UPDATE MaintenanceLogs SET
                Status   = @status,
                EndTime  = @end,
                Cost     = @cost,
                Solution = @sol
                WHERE MaintenanceID = @id";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@status", newStatus),
                new SqlParameter("@end",    (object)endTime  ?? DBNull.Value),
                new SqlParameter("@cost",   cost),
                new SqlParameter("@sol",    (object)solution ?? DBNull.Value),
                new SqlParameter("@id",     maintenanceID)
            });
        }

        // ================================================================
        // DELETE
        // ================================================================
        public void Delete(int maintenanceID)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM MaintenanceLogs WHERE MaintenanceID = @id",
                new[] { new SqlParameter("@id", maintenanceID) });
        }

        // ================================================================
        // CHI PHÍ BẢO TRÌ THEO THÁNG
        // ================================================================
        public DataTable GetCostReport(int month, int year)
        {
            string sql = @"SELECT c.ComputerCode, m.MaintenanceType,
                                  m.Issue, m.Solution, m.Cost,
                                  m.StartTime, m.EndTime, m.Status,
                                  u.FullName AS StaffName
                           FROM MaintenanceLogs m
                           INNER JOIN Computers c  ON m.ComputerID = c.ComputerID
                           LEFT JOIN  Staff     s  ON m.StaffID    = s.StaffID
                           LEFT JOIN  Users     u  ON s.UserID     = u.UserID
                           WHERE MONTH(m.StartTime) = @month
                             AND YEAR(m.StartTime)  = @year
                           ORDER BY m.StartTime";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@month", month),
                new SqlParameter("@year",  year)
            });
        }

        // ================================================================
        // MAP
        // ================================================================
        private MaintenanceModel Map(DataRow r) => new MaintenanceModel
        {
            MaintenanceID = (int)r["MaintenanceID"],
            ComputerID = (int)r["ComputerID"],
            StaffID = r["StaffID"] == DBNull.Value ? (int?)null : (int)r["StaffID"],
            ComputerCode = r["ComputerCode"].ToString(),
            MaintenanceType = r["MaintenanceType"].ToString(),
            Issue = r["Issue"] == DBNull.Value ? "" : r["Issue"].ToString(),
            Solution = r["Solution"] == DBNull.Value ? "" : r["Solution"].ToString(),
            StartTime = (DateTime)r["StartTime"],
            EndTime = r["EndTime"] == DBNull.Value ? (DateTime?)null : (DateTime)r["EndTime"],
            Cost = r["Cost"] == DBNull.Value ? 0 : (decimal)r["Cost"],
            Status = r["Status"].ToString(),
            Note = r["Note"] == DBNull.Value ? "" : r["Note"].ToString(),
            StaffName = r["StaffName"] == DBNull.Value ? "" : r["StaffName"].ToString()
        };
    }
}