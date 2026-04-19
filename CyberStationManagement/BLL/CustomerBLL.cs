using CyberStationManagement.DAL;
using CyberStationManagement.Interfaces;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;

namespace CyberStationManagement.BLL
{
    public class CustomerBLL
    {
        private readonly CustomerDAL _dal = new CustomerDAL();

        public CustomerBLL(CustomerDAL dal) { _dal = dal; }

        public Customer GetCustomerByID(int id) => _dal.GetCustomerByID(id);
        public Customer GetCustomerByCode(string code) => _dal.GetCustomerByCode(code);
        public void DeductBalance(int customerId, decimal amount) => _dal.DeductBalance(customerId, amount);
        public List<Customer> GetAll() => _dal.GetAll();
        public Customer GetByID(int id) => _dal.GetCustomerByID(id);
        public List<Customer> Search(string kw) => _dal.Search(kw);
        public DataTable GetTopUpHistory(int id) => _dal.GetTopUpHistory(id);
        public string GenerateNextCode() => _dal.GenerateNextCustomerCode();

        // ----------------------------------------------------------------
        // THÊM KHÁCH HÀNG — dùng SHA-256
        // ----------------------------------------------------------------
        public (bool ok, string msg) Add(Customer c, string username, string rawPassword)
        {
            if (string.IsNullOrWhiteSpace(c.FullName))
                return (false, "Ho ten khong duoc de trong.");
            if (string.IsNullOrWhiteSpace(username) || username.Length < 4)
                return (false, "Ten dang nhap phai it nhat 4 ky tu.");
            if (string.IsNullOrWhiteSpace(rawPassword) || rawPassword.Length < 6)
                return (false, "Mat khau phai it nhat 6 ky tu.");
            if (!string.IsNullOrEmpty(c.Email) && !IsValidEmail(c.Email))
                return (false, "Email khong hop le.");
            if (_dal.UsernameExists(username))
                return (false, "Ten dang nhap da ton tai.");

            // ✅ SHA-256 thay vì MD5
            string hash = PasswordHelper.Hash(rawPassword);

            try
            {
                _dal.Add(c, username, hash);
                return (true, "Them khach hang thanh cong!");
            }
            catch (Exception ex) { return (false, "Loi: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // CẬP NHẬT
        // ----------------------------------------------------------------
        public (bool ok, string msg) Update(Customer c)
        {
            if (string.IsNullOrWhiteSpace(c.FullName))
                return (false, "Ho ten khong duoc de trong.");
            if (!string.IsNullOrEmpty(c.Email) && !IsValidEmail(c.Email))
                return (false, "Email khong hop le.");
            try
            {
                _dal.Update(c);
                return (true, "Cap nhat thanh cong!");
            }
            catch (Exception ex) { return (false, "Loi: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // XOÁ
        // ----------------------------------------------------------------
        public (bool ok, string msg) Delete(int userID)
        {
            try
            {
                _dal.Delete(userID);
                return (true, "Da xoa khach hang.");
            }
            catch (Exception ex)
            {
                return (false, "Khong the xoa (co the con du lieu lien quan): " + ex.Message);
            }
        }

        // ----------------------------------------------------------------
        // NẠP TIỀN — tính bonus
        // ----------------------------------------------------------------
        public (bool ok, string msg) TopUp(int customerID, int staffID,
                                           decimal amount, string paymentMethod, string note)
        {
            if (amount <= 0)
                return (false, "So tien nap phai lon hon 0.");

            decimal bonus = 0;
            if (amount >= 500000) bonus = Math.Round(amount * 0.10m);
            else if (amount >= 200000) bonus = Math.Round(amount * 0.05m);
            else if (amount >= 100000) bonus = Math.Round(amount * 0.02m);

            try
            {
                _dal.TopUp(customerID, staffID, amount, bonus, paymentMethod, note);
                string bonusMsg = bonus > 0 ? $" (thuong them {bonus:N0}d)" : "";
                return (true, $"Nap {amount:N0}d thanh cong{bonusMsg}!");
            }
            catch (Exception ex) { return (false, "Loi nap tien: " + ex.Message); }
        }

        private bool IsValidEmail(string email)
            => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}