using CyberStationManagement.DAL;
using CyberStationManagement.Interfaces;
using CyberStationManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;

namespace CyberStationManagement.BLL
{
    public class CustomerBLL
    {
        private readonly CustomerDAL _dal = new CustomerDAL();
        public CustomerBLL(CustomerDAL dal)
        {
            _dal = dal;
        }

        // 2. Các hàm trung gian Form đang gọi
        public Customer GetCustomerByID(int id)
        {
            // Cần đảm bảo CustomerDAL có hàm GetCustomerByID
            return _dal.GetCustomerByID(id);
        }

        public Customer GetCustomerByCode(string code)
        {
            // Cần đảm bảo CustomerDAL có hàm GetCustomerByCode
            return _dal.GetCustomerByCode(code);
        }

        public void DeductBalance(int customerId, decimal amount)
        {
            // Cần đảm bảo CustomerDAL có hàm DeductBalance
            _dal.DeductBalance(customerId, amount);
        }
        public List<Customer> GetAll() => _dal.GetAll();
        public Customer GetByID(int id) => _dal.GetCustomerByID(id);
        public List<Customer> Search(string kw) => _dal.Search(kw);
        public DataTable GetTopUpHistory(int id) => _dal.GetTopUpHistory(id);
        public string GenerateNextCode() => _dal.GenerateNextCustomerCode();

        // ----------------------------------------------------------------
        // THÊM KHÁCH HÀNG
        // ----------------------------------------------------------------
        public (bool ok, string msg) Add(Customer c, string username, string rawPassword)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(c.FullName))
                return (false, "Họ tên không được để trống.");
            if (string.IsNullOrWhiteSpace(username) || username.Length < 4)
                return (false, "Tên đăng nhập phải ít nhất 4 ký tự.");
            if (string.IsNullOrWhiteSpace(rawPassword) || rawPassword.Length < 6)
                return (false, "Mật khẩu phải ít nhất 6 ký tự.");
            if (!string.IsNullOrEmpty(c.Email) && !IsValidEmail(c.Email))
                return (false, "Email không hợp lệ.");
            if (_dal.UsernameExists(username))
                return (false, "Tên đăng nhập đã tồn tại.");

            // Hash password (MD5 đơn giản – production nên dùng bcrypt)
            string hash = HashPassword(rawPassword);

            try
            {
                _dal.Add(c, username, hash);
                return (true, "Thêm khách hàng thành công!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi: " + ex.Message);
            }
        }

        // ----------------------------------------------------------------
        // CẬP NHẬT
        // ----------------------------------------------------------------
        public (bool ok, string msg) Update(Customer c)
        {
            if (string.IsNullOrWhiteSpace(c.FullName))
                return (false, "Họ tên không được để trống.");
            if (!string.IsNullOrEmpty(c.Email) && !IsValidEmail(c.Email))
                return (false, "Email không hợp lệ.");

            try
            {
                _dal.Update(c);
                return (true, "Cập nhật thành công!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi: " + ex.Message);
            }
        }

        // ----------------------------------------------------------------
        // XOÁ
        // ----------------------------------------------------------------
        public (bool ok, string msg) Delete(int userID)
        {
            try
            {
                _dal.Delete(userID);
                return (true, "Đã xoá khách hàng.");
            }
            catch (Exception ex)
            {
                return (false, "Không thể xoá (có thể còn dữ liệu liên quan): " + ex.Message);
            }
        }

        // ----------------------------------------------------------------
        // NẠP TIỀN – có tính bonus theo mức nạp
        // ----------------------------------------------------------------
        public (bool ok, string msg) TopUp(int customerID, int staffID,
                                           decimal amount, string paymentMethod, string note)
        {
            if (amount <= 0)
                return (false, "Số tiền nạp phải lớn hơn 0.");

            // Bonus: nạp >= 500k được 10%, >= 200k được 5%, >= 100k được 2%
            decimal bonus = 0;
            if (amount >= 500000) bonus = Math.Round(amount * 0.10m);
            else if (amount >= 200000) bonus = Math.Round(amount * 0.05m);
            else if (amount >= 100000) bonus = Math.Round(amount * 0.02m);

            try
            {
                _dal.TopUp(customerID, staffID, amount, bonus, paymentMethod, note);
                string bonusMsg = bonus > 0 ? $" (thưởng thêm {bonus:N0}đ)" : "";
                return (true, $"Nạp {amount:N0}đ thành công{bonusMsg}!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi nạp tiền: " + ex.Message);
            }
        }

        // ----------------------------------------------------------------
        // HELPERS
        // ----------------------------------------------------------------
        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private string HashPassword(string raw)
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
                var hash = md5.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
