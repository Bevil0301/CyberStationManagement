using System;
using System.Collections.Generic;
using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using DAL.Interfaces;

namespace BLL
{
    public class ComputerBLL
    {
        private readonly IComputerDAL _computerDAL;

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
            if (string.IsNullOrEmpty(computer.ComputerCode))
                throw new Exception("Ma may tinh khong duoc de trong!");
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
            var computer = _computerDAL.GetById(id);
            if (computer != null && computer.Status == "InUse")
                throw new Exception("May dang co khach su dung, khong the xoa!");
            return _computerDAL.Delete(id);
        }

        public bool ChangeStatus(int id, string newStatus)
        {
            string[] validStatuses = { "Available", "InUse", "Maintenance", "Broken" };
            if (Array.IndexOf(validStatuses, newStatus) == -1)
                throw new Exception("Trang thai may khong hop le!");
            return _computerDAL.UpdateStatus(id, newStatus);
        }
    }
}