using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using CyberStationManagement.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;

namespace CyberStationManagement.BLL
{
    public class StaffBLL
    {
        private readonly StaffDAL _dal;
        public StaffBLL() { _dal = new StaffDAL(); }
        public StaffBLL(StaffDAL dal) { _dal = dal; }

        public List<StaffModel> GetAll() => _dal.GetAll();
        public List<StaffModel> Search(string kw) => _dal.Search(kw);
        public StaffModel GetByID(int id) => _dal.GetByID(id);
        public string GenerateCode() => _dal.GenerateNextCode();
        public DataTable GetShifts(int sid, int m, int y) => _dal.GetShifts(sid, m, y);

        // ----------------------------------------------------------------
        // THÊM NHÂN VIÊN — SHA-256
        // ----------------------------------------------------------------
        public (bool ok, string msg) Add(StaffModel st, string username, string rawPassword)
        {
            if (string.IsNullOrWhiteSpace(st.FullName))
                return (false, "Ho ten khong duoc de trong.");
            if (string.IsNullOrWhiteSpace(username) || username.Length < 4)
                return (false, "Ten dang nhap phai it nhat 4 ky tu.");
            if (string.IsNullOrWhiteSpace(rawPassword) || rawPassword.Length < 6)
                return (false, "Mat khau phai it nhat 6 ky tu.");
            if (st.BaseSalary < 0)
                return (false, "Luong co ban khong duoc am.");
            if (!string.IsNullOrEmpty(st.Email) && !IsValidEmail(st.Email))
                return (false, "Email khong hop le.");
            if (_dal.UsernameExists(username))
                return (false, "Ten dang nhap da ton tai.");

            try
            {
                // ✅ SHA-256
                string hash = PasswordHelper.Hash(rawPassword);
                _dal.Add(st, username, hash);
                return (true, "Them nhan vien thanh cong!");
            }
            catch (Exception ex) { return (false, "Loi: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // CẬP NHẬT
        // ----------------------------------------------------------------
        public (bool ok, string msg) Update(StaffModel st)
        {
            if (string.IsNullOrWhiteSpace(st.FullName))
                return (false, "Ho ten khong duoc de trong.");
            if (st.BaseSalary < 0)
                return (false, "Luong co ban khong duoc am.");
            try
            {
                _dal.Update(st);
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
                return (true, "Da xoa nhan vien.");
            }
            catch (Exception ex)
            {
                return (false, "Khong the xoa: " + ex.Message);
            }
        }

        // ----------------------------------------------------------------
        // CA LÀM VIỆC
        // ----------------------------------------------------------------
        public (bool ok, string msg) AddShift(int staffID, string shiftName,
                                               DateTime workDate, string startStr, string endStr)
        {
            if (!TimeSpan.TryParse(startStr, out TimeSpan start))
                return (false, "Gio bat dau khong hop le (HH:mm).");
            if (!TimeSpan.TryParse(endStr, out TimeSpan end))
                return (false, "Gio ket thuc khong hop le (HH:mm).");
            if (end <= start)
                return (false, "Gio ket thuc phai sau gio bat dau.");
            try
            {
                _dal.AddShift(staffID, shiftName, workDate, start, end);
                return (true, "Da them ca lam viec.");
            }
            catch (Exception ex) { return (false, "Loi: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // TÍNH LƯƠNG ƯỚC TÍNH
        // ----------------------------------------------------------------
        public (decimal luong, int soCa, decimal tongGio) CalculateSalary(
            int staffID, int month, int year)
        {
            var dt = _dal.GetShifts(staffID, month, year);
            int soCa = 0;
            decimal tongGio = 0;
            foreach (System.Data.DataRow r in dt.Rows)
            {
                string s = r["Status"].ToString();
                if (s == "Present" || s == "Late") { soCa++; }
                if (r["ActualHours"] != System.DBNull.Value)
                    tongGio += Convert.ToDecimal(r["ActualHours"]);
            }
            var st = _dal.GetByID(staffID);
            decimal luong = st != null ? st.MonthlySalaryEstimate(soCa) : 0;
            return (luong, soCa, tongGio);
        }

        private bool IsValidEmail(string email)
            => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}