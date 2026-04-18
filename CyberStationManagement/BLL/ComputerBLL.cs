using CyberStationManagement.Models;
using DAL.Interfaces;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class ComputerBLL
    {
        private readonly IComputerDAL _computerDAL;

        // Constructor: "Tiêm" Interface vào để dùng cho cả 2 version
        public ComputerBLL(IComputerDAL computerDAL)
        {
            _computerDAL = computerDAL;
        }

        public List<Computer> GetAllComputers()
        {
            return _computerDAL.GetAll();
        }

        public bool AddComputer(Computer computer)
        {
            // Nghiệp vụ: Mã máy không được để trống
            if (string.IsNullOrEmpty(computer.ComputerCode))
                throw new Exception("Mã máy tính không được để trống!");

            return _computerDAL.Add(computer);
        }

        public bool UpdateComputer(Computer computer)
        {
            return _computerDAL.Update(computer);
        }
        public bool UpdateComputerStatus(int computerId, string status)
        {
            return _computerDAL.UpdateStatus(computerId, status);
        }

        public bool DeleteComputer(int id)
        {
            // Nghiệp vụ: Kiểm tra xem máy có đang được sử dụng không trước khi xóa
            var computer = _computerDAL.GetById(id);
            if (computer != null && computer.Status == "InUse")
            {
                throw new Exception("Máy đang có khách sử dụng, không thể xóa!");
            }
            return _computerDAL.Delete(id);
        }

        // Logic quan trọng cho Nội dung 2: Thay đổi trạng thái máy
        public bool ChangeStatus(int id, string newStatus)
        {
            // Kiểm tra tính hợp lệ của trạng thái
            string[] validStatuses = { "Available", "InUse", "Maintenance", "Broken" };
            if (Array.IndexOf(validStatuses, newStatus) == -1)
                throw new Exception("Trạng thái máy không hợp lệ!");

            return _computerDAL.UpdateStatus(id, newStatus);
        }
    }
}