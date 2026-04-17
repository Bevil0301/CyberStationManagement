using System.Collections.Generic;
using CyberStationManagement.Interfaces;
using CyberStationManagement.Models;

namespace CyberStationManagement.BLL
{
    public class CustomerBLL
    {
        private readonly ICustomerDAL _dal;

        // Nhận Interface — không quan tâm ADO.NET hay EF
        public CustomerBLL(ICustomerDAL dal)
        {
            _dal = dal;
        }

        public List<Customer> GetAll() => _dal.GetAll();

        public Customer GetByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;
            return _dal.GetByCode(code.Trim().ToUpper());
        }

        public (bool ok, string error) Add(Customer c)
        {
            if (string.IsNullOrWhiteSpace(c.FullName))
                return (false, "Vui lòng nhập họ tên!");
            if (string.IsNullOrWhiteSpace(c.CustomerCode))
                return (false, "Vui lòng nhập mã khách hàng!");

            // Kiểm tra mã đã tồn tại chưa
            if (_dal.GetByCode(c.CustomerCode) != null)
                return (false, "Mã khách hàng đã tồn tại!");

            return _dal.Add(c) ? (true, "") : (false, "Lỗi khi thêm, thử lại!");
        }

        public (bool ok, string error) Update(Customer c)
        {
            if (string.IsNullOrWhiteSpace(c.FullName))
                return (false, "Vui lòng nhập họ tên!");
            return _dal.Update(c) ? (true, "") : (false, "Lỗi cập nhật!");
        }

        public (bool ok, string error) Delete(int customerID)
        {
            return _dal.Delete(customerID)
                ? (true, "")
                : (false, "Không thể xóa khách hàng này!");
        }

        public (bool ok, string error) TopUp(int customerID,
            decimal amount, int staffID)
        {
            if (amount <= 0)
                return (false, "Số tiền nạp phải lớn hơn 0!");

            // Tính bonus: nạp >= 200k tặng 10%
            decimal bonus = amount >= 200000 ? amount * 0.1m : 0;

            return _dal.TopUp(customerID, amount, bonus, staffID)
                ? (true, bonus > 0
                    ? string.Format("Nạp thành công! Bonus: {0:N0}đ", bonus)
                    : "Nạp tiền thành công!")
                : (false, "Lỗi nạp tiền!");
        }
    }
}