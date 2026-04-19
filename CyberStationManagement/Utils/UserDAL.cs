using System.Data.SqlClient;
using CyberStationManagement.Models;

namespace CyberStationManagement.DAL
{
    public class UserDAL
    {
        public User Login(string username, string passwordHash)
        {
            string sql = @"SELECT UserID, Username, FullName, Email, PhoneNumber,
                                  Role, IsActive, IsLocked, FailedLoginCount
                           FROM Users
                           WHERE Username = @u AND PasswordHash = @p";
            var dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@u", username),
                new SqlParameter("@p", passwordHash)
            });
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new User
            {
                UserID = (int)r["UserID"],
                Username = r["Username"].ToString(),
                FullName = r["FullName"].ToString(),
                Role = r["Role"].ToString(),
                IsActive = (bool)r["IsActive"],
                IsLocked = (bool)r["IsLocked"],
                FailedLoginCount = (int)r["FailedLoginCount"]
            };
        }

        public void UpdateFailedLogin(int userId, int count)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Users SET FailedLoginCount = @c WHERE UserID = @id",
                new SqlParameter[] {
                    new SqlParameter("@c",  count),
                    new SqlParameter("@id", userId)
                });
        }

        public void LockAccount(int userId)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Users SET IsLocked = 1 WHERE UserID = @id",
                new[] { new SqlParameter("@id", userId) });
        }

        public bool ChangePassword(int userId, string newPasswordHash)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "UPDATE Users SET PasswordHash = @pwd WHERE UserID = @id",
                new[] {
                    new SqlParameter("@pwd", newPasswordHash),
                    new SqlParameter("@id",  userId)
                }) > 0;
        }
    }
}