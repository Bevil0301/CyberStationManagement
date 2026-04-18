using CyberStationManagement.Interfaces; // Folder chứa IComputerDAL
using CyberStationManagement.Models;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace CyberStationManagement.DAL.EF
{
    public class ComputerDAL_EF : IComputerDAL
    {
        // 1. Dùng DbContext của EF thay vì DatabaseHelper
        private readonly CyberDbContext _db = new CyberDbContext();

        public List<Computer> GetAll()
        {
            // EF giúp lấy danh sách cực kỳ ngắn gọn
            return _db.Computers
                      .OrderBy(c => c.AreaName)
                      .ThenBy(c => c.ComputerCode)
                      .ToList();
        }

        public Computer GetById(int id)
        {
            return _db.Computers.Find(id);
        }

        public bool Add(Computer c)
        {
            _db.Computers.Add(c);
            return _db.SaveChanges() > 0;
        }

        public bool Update(Computer c)
        {
            var existing = _db.Computers.Find(c.ComputerID);
            if (existing == null) return false;

            // Cập nhật các trường
            existing.AreaName = c.AreaName;
            existing.PricePerHour = c.PricePerHour;
            existing.CPU = c.CPU;
            existing.RAM = c.RAM;
            existing.GPU = c.GPU;
            existing.Note = c.Note;

            return _db.SaveChanges() > 0;
        }

        public bool UpdateStatus(int computerId, string status)
        {
            var pc = _db.Computers.Find(computerId);
            if (pc != null)
            {
                pc.Status = status;
                return _db.SaveChanges() > 0;
            }
            return false;
        }

        public bool Delete(int id)
        {
            var pc = _db.Computers.Find(id);
            if (pc != null)
            {
                _db.Computers.Remove(pc);
                return _db.SaveChanges() > 0;
            }
            return false;
        }

        public List<Computer> GetByArea(string areaName)
        {
            return _db.Computers
                      .Where(c => c.AreaName == areaName)
                      .ToList();
        }
    }
}