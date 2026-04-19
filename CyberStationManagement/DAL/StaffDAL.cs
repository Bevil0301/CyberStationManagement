using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CyberStationManagement.Models;

namespace CyberStationManagement.DAL
{
    public class StaffDAL
    {
        // ================================================================
        // GET ALL
        // ================================================================
        public List<StaffModel> GetAll()
        {
            var list = new List<StaffModel>();
            string sql = @"SELECT s.StaffID, s.UserID, s.StaffCode, s.Position,
                                  s.BaseSalary, s.HireDate, s.ContractType, s.IsActive,
                                  u.FullName, u.Username, u.PhoneNumber, u.Email, u.IsLocked
                           FROM Staff s
                           INNER JOIN Users u ON s.UserID = u.UserID
                           ORDER BY s.StaffCode";
            var dt = DatabaseHelper.ExecuteQuery(sql);
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        // ================================================================
        // SEARCH
        // ================================================================
        public List<StaffModel> Search(string keyword)
        {
            var list = new List<StaffModel>();
            string sql = @"SELECT s.StaffID, s.UserID, s.StaffCode, s.Position,
                                  s.BaseSalary, s.HireDate, s.ContractType, s.IsActive,
                                  u.FullName, u.Username, u.PhoneNumber, u.Email, u.IsLocked
                           FROM Staff s
                           INNER JOIN Users u ON s.UserID = u.UserID
                           WHERE u.FullName   LIKE @kw
                              OR s.StaffCode  LIKE @kw
                              OR s.Position   LIKE @kw
                              OR u.Username   LIKE @kw
                           ORDER BY s.StaffCode";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@kw", "%" + keyword + "%") });
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        // ================================================================
        // GET BY ID
        // ================================================================
        public StaffModel GetByID(int staffID)
        {
            string sql = @"SELECT s.StaffID, s.UserID, s.StaffCode, s.Position,
                                  s.BaseSalary, s.HireDate, s.ContractType, s.IsActive,
                                  u.FullName, u.Username, u.PhoneNumber, u.Email, u.IsLocked
                           FROM Staff s
                           INNER JOIN Users u ON s.UserID = u.UserID
                           WHERE s.StaffID = @id";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@id", staffID) });
            return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
        }

        // ================================================================
        // ADD
        // ================================================================
        public void Add(StaffModel st, string username, string passwordHash)
        {
            string sql = @"
                DECLARE @uid INT;
                INSERT INTO Users (Username, PasswordHash, FullName, Email, PhoneNumber,
                                   Role, IsActive, IsLocked, FailedLoginCount, CreatedAt)
                VALUES (@uname, @pwd, @fullName, @email, @phone,
                        'Staff', 1, 0, 0, GETDATE());
                SET @uid = SCOPE_IDENTITY();
                INSERT INTO Staff (UserID, StaffCode, Position, BaseSalary,
                                   HireDate, ContractType, IsActive)
                VALUES (@uid, @code, @pos, @salary, @hire, @contract, 1);";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@uname",    username),
                new SqlParameter("@pwd",      passwordHash),
                new SqlParameter("@fullName", st.FullName),
                new SqlParameter("@email",    (object)st.Email       ?? DBNull.Value),
                new SqlParameter("@phone",    (object)st.PhoneNumber ?? DBNull.Value),
                new SqlParameter("@code",     st.StaffCode),
                new SqlParameter("@pos",      st.Position     ?? "Nhan vien"),
                new SqlParameter("@salary",   st.BaseSalary),
                new SqlParameter("@hire",     st.HireDate),
                new SqlParameter("@contract", st.ContractType ?? "FullTime")
            });
        }

        // ================================================================
        // UPDATE
        // ================================================================
        public void Update(StaffModel st)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Users SET FullName=@fn, Email=@em, PhoneNumber=@ph WHERE UserID=@uid",
                new SqlParameter[] {
                    new SqlParameter("@fn",  st.FullName),
                    new SqlParameter("@em",  (object)st.Email       ?? DBNull.Value),
                    new SqlParameter("@ph",  (object)st.PhoneNumber ?? DBNull.Value),
                    new SqlParameter("@uid", st.UserID)
                });
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Staff SET Position=@pos, BaseSalary=@sal, ContractType=@ct WHERE StaffID=@id",
                new SqlParameter[] {
                    new SqlParameter("@pos", st.Position     ?? "Nhan vien"),
                    new SqlParameter("@sal", st.BaseSalary),
                    new SqlParameter("@ct",  st.ContractType ?? "FullTime"),
                    new SqlParameter("@id",  st.StaffID)
                });
        }

        // ================================================================
        // DELETE — ON DELETE CASCADE tự xoá Staff
        // ================================================================
        public void Delete(int userID)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Users WHERE UserID = @uid",
                new[] { new SqlParameter("@uid", userID) });
        }

        // ================================================================
        // USERNAME EXISTS
        // ================================================================
        public bool UsernameExists(string username)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT 1 FROM Users WHERE Username = @u",
                new[] { new SqlParameter("@u", username) });
            return dt.Rows.Count > 0;
        }

        // ================================================================
        // GENERATE NEXT CODE
        // ================================================================
        public string GenerateNextCode()
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT TOP 1 StaffCode FROM Staff ORDER BY StaffCode DESC");
            if (dt.Rows.Count == 0) return "NV001";
            string last = dt.Rows[0][0].ToString();
            if (int.TryParse(last.Replace("NV", ""), out int num))
                return "NV" + (num + 1).ToString("D3");
            return "NV001";
        }

        // ================================================================
        // CA LÀM VIỆC — bảng StaffShifts, cột ShiftStart/ShiftEnd (TIME)
        // ================================================================
        public void AddShift(int staffID, string shiftName, DateTime workDate,
                             TimeSpan startTime, TimeSpan endTime)
        {
            string sql = @"INSERT INTO StaffShifts
                (StaffID, ShiftName, ShiftStart, ShiftEnd, WorkDate, Status)
                VALUES (@sid, @name, @start, @end, @date, 'Scheduled')";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@sid",   staffID),
                new SqlParameter("@name",  shiftName),
                new SqlParameter("@start", startTime),
                new SqlParameter("@end",   endTime),
                new SqlParameter("@date",  workDate.Date)
            });
        }

        public DataTable GetShifts(int staffID, int month, int year)
        {
            string sql = @"SELECT ShiftLogID, ShiftName, WorkDate, ShiftStart, ShiftEnd,
                                  CheckInTime, CheckOutTime, ActualHours, Status, Note
                           FROM StaffShifts
                           WHERE StaffID         = @sid
                             AND MONTH(WorkDate) = @month
                             AND YEAR(WorkDate)  = @year
                           ORDER BY WorkDate";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@sid",   staffID),
                new SqlParameter("@month", month),
                new SqlParameter("@year",  year)
            });
        }

        // ================================================================
        // MAP
        // ================================================================
        private StaffModel Map(DataRow r) => new StaffModel
        {
            StaffID = (int)r["StaffID"],
            UserID = (int)r["UserID"],
            StaffCode = r["StaffCode"].ToString(),
            Position = r["Position"].ToString(),
            BaseSalary = (decimal)r["BaseSalary"],
            HireDate = (DateTime)r["HireDate"],
            ContractType = r["ContractType"] == DBNull.Value ? "FullTime" : r["ContractType"].ToString(),
            IsActive = (bool)r["IsActive"],
            FullName = r["FullName"].ToString(),
            Username = r["Username"].ToString(),
            PhoneNumber = r["PhoneNumber"] == DBNull.Value ? "" : r["PhoneNumber"].ToString(),
            Email = r["Email"] == DBNull.Value ? "" : r["Email"].ToString(),
            IsLocked = (bool)r["IsLocked"]
        };
    }
}