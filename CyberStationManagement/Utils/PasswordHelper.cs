using System;
using System.Security.Cryptography;
using System.Text;

namespace CyberStationManagement.Utils
{
    /// <summary>
    /// Helper băm mật khẩu bằng SHA-256.
    /// Cách dùng:
    ///   string hash = PasswordHelper.Hash("matkhau123");
    ///   bool ok     = PasswordHelper.Verify("matkhau123", hash);
    /// </summary>
    public static class PasswordHelper
    {
        /// <summary>
        /// Băm mật khẩu bằng SHA-256, trả về chuỗi hex 64 ký tự chữ thường.
        /// </summary>
        public static string Hash(string rawPassword)
        {
            if (string.IsNullOrEmpty(rawPassword))
                throw new ArgumentException("Password khong duoc rong.");

            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawPassword));
                var sb = new StringBuilder(64);
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        /// <summary>
        /// Kiểm tra mật khẩu thô có khớp với hash đã lưu không.
        /// </summary>
        public static bool Verify(string rawPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(rawPassword) || string.IsNullOrEmpty(storedHash))
                return false;
            return string.Equals(Hash(rawPassword), storedHash,
                                 StringComparison.OrdinalIgnoreCase);
        }
    }
}