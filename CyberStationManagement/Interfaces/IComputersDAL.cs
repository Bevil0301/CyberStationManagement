using CyberStationManagement.Models;
using System.Collections.Generic;


namespace DAL.Interfaces
{
    public interface IComputerDAL
    {
        List<Computer> GetAll();
        Computer GetById(int computerId);
        bool Add(Computer computer);
        bool Update(Computer computer);
        bool UpdateStatus(int computerId, string status);
        bool Delete(int computerId);
        List<Computer> GetByArea(string areaName);
    }

}