using CyberStationManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CyberStationManagement.DAL
{
    public class StaffDAL
    {
        // ----------------------------------------------------------------
        // GET ALL
        // ----------------------------------------------------------------
        public List<StaffModel> GetAll()
        {
            string sql = @"
                SELECT s.StaffID, s.UserID, s.StaffCode, s.Position,
                       s.BaseSalary, s.HireDate, s.ContractType, s.IsActive,
                       u.FullName, u.Username, u.PhoneNumber, u.Email,
                       u.IsLocked
                FROM Staff s
                JOIN Users u ON s.UserID = u.UserID
                ORDER BY s.StaffID";
            var list = new List<StaffModel>();
            foreach (DataRow r in DatabaseHelper.ExecuteQuery(sql).Rows)
                list.Add(Map(r));
            return list;
        }

        // ----------------------------------------------------------------
        // GET BY ID
        // ----------------------------------------------------------------
        public StaffModel GetByID(int staffID)
        {
            string sql = @"
                SELECT s.StaffID, s.UserID, s.StaffCode, s.Position,
                       s.BaseSalary, s.HireDate, s.ContractType, s.IsActive,
                       u.FullName, u.Username, u.PhoneNumber, u.Email, u.IsLocked
                FROM Staff s JOIN Users u ON s.UserID = u.UserID
                WHERE s.StaffID = @id";
            var dt = DatabaseHelper.ExecuteQuery(sql, new[] { new SqlParameter("@id", staffID) });
            return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
        }

        // ----------------------------------------------------------------
        // SEARCH
        // ----------------------------------------------------------------
        public List<StaffModel> Search(string kw)
        {
            string sql = @"
                SELECT s.StaffID, s.UserID, s.StaffCode, s.Position,
                       s.BaseSalary, s.HireDate, s.ContractType, s.IsActive,
                       u.FullName, u.Username, u.PhoneNumber, u.Email, u.IsLocked
                FROM Staff s JOIN Users u ON s.UserID = u.UserID
                WHERE u.FullName LIKE @kw OR s.StaffCode LIKE @kw
                   OR u.PhoneNumber LIKE @kw
                ORDER BY s.StaffID";
            var list = new List<StaffModel>();
            foreach (DataRow r in DatabaseHelper.ExecuteQuery(sql,
                new[] { new SqlParameter("@kw", $"%{kw}%") }).Rows)
                list.Add(Map(r));
            return list;
        }

        // ----------------------------------------------------------------
        // ADD — tạo User + Staff trong transaction
        // ----------------------------------------------------------------
        public void Add(StaffModel st, string username, string passwordHash)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    // Insert User
                    string sqlUser = @"
                        INSERT INTO Users (Username,PasswordHash,FullName,Email,PhoneNumber,Role)
                        OUTPUT INSERTED.UserID
                        VALUES (@u,@p,@fn,@em,@ph,'Staff')";
                    int userID;
                    using (var cmd = new SqlCommand(sqlUser, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", passwordHash);
                        cmd.Parameters.AddWithValue("@fn", st.FullName);
                        cmd.Parameters.AddWithValue("@em", (object)st.Email ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ph", (object)st.PhoneNumber ?? DBNull.Value);
                        userID = (int)cmd.ExecuteScalar();
                    }

                    // Insert Staff
                    string sqlStaff = @"
                        INSERT INTO Staff (UserID,StaffCode,Position,BaseSalary,HireDate,ContractType)
                        VALUES (@uid,@code,@pos,@sal,@hire,@ct)";
                    using (var cmd = new SqlCommand(sqlStaff, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@uid", userID);
                        cmd.Parameters.AddWithValue("@code", st.StaffCode);
                        cmd.Parameters.AddWithValue("@pos", st.Position);
                        cmd.Parameters.AddWithValue("@sal", st.BaseSalary);
                        cmd.Parameters.AddWithValue("@hire", st.HireDate);
                        cmd.Parameters.AddWithValue("@ct", st.ContractType ?? "FullTime");
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        // ----------------------------------------------------------------
        // UPDATE
        // ----------------------------------------------------------------
        public void Update(StaffModel st)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    DatabaseHelper.ExecuteNonQuery(@"
                        UPDATE Users SET FullName=@fn,Email=@em,PhoneNumber=@ph,IsLocked=@lk
                        WHERE UserID=@uid",
                        new[] {
                            new SqlParameter("@fn",  st.FullName),
                            new SqlParameter("@em",  (object)st.Email       ?? DBNull.Value),
                            new SqlParameter("@ph",  (object)st.PhoneNumber ?? DBNull.Value),
                            new SqlParameter("@lk",  st.IsLocked),
                            new SqlParameter("@uid", st.UserID)
                        });

                    DatabaseHelper.ExecuteNonQuery(@"
                        UPDATE Staff SET Position=@pos,BaseSalary=@sal,
                            HireDate=@hire,ContractType=@ct,IsActive=@act
                        WHERE StaffID=@sid",
                        new[] {
                            new SqlParameter("@pos",  st.Position),
                            new SqlParameter("@sal",  st.BaseSalary),
                            new SqlParameter("@hire", st.HireDate),
                            new SqlParameter("@ct",   st.ContractType ?? "FullTime"),
                            new SqlParameter("@act",  st.IsActive),
                            new SqlParameter("@sid",  st.StaffID)
                        });
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        // ----------------------------------------------------------------
        // DELETE (xóa User → cascade xóa Staff)
        // ----------------------------------------------------------------
        public void Delete(int userID)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Users WHERE UserID=@id",
                new[] { new SqlParameter("@id", userID) });
        }

        // ----------------------------------------------------------------
        // GENERATE NEXT CODE
        // ----------------------------------------------------------------
        public string GenerateNextCode()
        {
            object val = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Staff");
            int n = val == DBNull.Value ? 0 : (int)val;
            return $"NV{(n + 1):D3}";
        }

        public bool UsernameExists(string username)
        {
            object val = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username=@u",
                new[] { new SqlParameter("@u", username) });
            return (int)val > 0;
        }

        // ----------------------------------------------------------------
        // CA LÀM VIỆC
        // ----------------------------------------------------------------
        public DataTable GetShifts(int staffID, int month, int year)
        {
            string sql = @"
                SELECT ShiftLogID, ShiftName, WorkDate, CheckInTime, CheckOutTime,
                       ActualHours, OvertimeHours, Status, Note
                FROM StaffShifts
                WHERE StaffID=@sid
                  AND MONTH(WorkDate)=@m AND YEAR(WorkDate)=@y
                ORDER BY WorkDate";
            return DatabaseHelper.ExecuteQuery(sql, new[] {
                new SqlParameter("@sid", staffID),
                new SqlParameter("@m",   month),
                new SqlParameter("@y",   year)
            });
        }

        public void AddShift(int staffID, string shiftName, DateTime workDate,
                             TimeSpan shiftStart, TimeSpan shiftEnd)
        {
            DatabaseHelper.ExecuteNonQuery(@"
                INSERT INTO StaffShifts (StaffID,ShiftName,ShiftStart,ShiftEnd,WorkDate,Status)
                VALUES (@sid,@sn,@ss,@se,@wd,'Scheduled')",
                new[] {
                    new SqlParameter("@sid", staffID),
                    new SqlParameter("@sn",  shiftName),
                    new SqlParameter("@ss",  shiftStart),
                    new SqlParameter("@se",  shiftEnd),
                    new SqlParameter("@wd",  workDate.Date)
                });
        }

        // ----------------------------------------------------------------
        // MAPPER
        // ----------------------------------------------------------------
        private static StaffModel Map(DataRow r) => new StaffModel
        {
            StaffID = (int)r["StaffID"],
            UserID = (int)r["UserID"],
            StaffCode = r["StaffCode"].ToString(),
            Position = r["Position"].ToString(),
            BaseSalary = (decimal)r["BaseSalary"],
            HireDate = (DateTime)r["HireDate"],
            ContractType = r["ContractType"].ToString(),
            IsActive = (bool)r["IsActive"],
            FullName = r["FullName"].ToString(),
            Username = r["Username"].ToString(),
            PhoneNumber = r["PhoneNumber"] == DBNull.Value ? null : r["PhoneNumber"].ToString(),
            Email = r["Email"] == DBNull.Value ? null : r["Email"].ToString(),
            IsLocked = (bool)r["IsLocked"]
        };
    }
}