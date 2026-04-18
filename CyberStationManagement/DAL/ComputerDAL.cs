using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CyberStationManagement.Models;
using DAL.Interfaces; // Thêm namespace chứa Interface

namespace CyberStationManagement.DAL
{
    // 1. Thêm kế thừa từ Interface IComputerDAL
    public class ComputerDAL : IComputerDAL
    {
        // 2. Bỏ 'static' ở tất cả các hàm để thỏa mãn Interface
        public List<Computer> GetAll()
        {
            var list = new List<Computer>();
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Computers ORDER BY AreaName, ComputerCode");

            foreach (DataRow r in dt.Rows)
                list.Add(Map(r));
            return list;
        }

        public Computer GetById(int id) // Bổ sung hàm này
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Computers WHERE ComputerID = @id",
                new[] { new SqlParameter("@id", id) });
            return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
        }

        public bool UpdateStatus(int computerId, string status)
        {
            int rows = DatabaseHelper.ExecuteNonQuery(
                "UPDATE Computers SET Status = @s WHERE ComputerID = @id",
                new[] {
                    new SqlParameter("@s", status),
                    new SqlParameter("@id", computerId)
                });
            return rows > 0;
        }

        public bool Add(Computer c)
        {
            string sql = @"INSERT INTO Computers
                (ComputerCode, AreaName, PricePerHour, CPU, RAM, GPU, Status)
                VALUES (@code, @area, @price, @cpu, @ram, @gpu, 'Available')";
            return DatabaseHelper.ExecuteNonQuery(sql, new[] {
                new SqlParameter("@code",  c.ComputerCode),
                new SqlParameter("@area",  c.AreaName),
                new SqlParameter("@price", c.PricePerHour),
                new SqlParameter("@cpu",   c.CPU ?? ""),
                new SqlParameter("@ram",   c.RAM ?? ""),
                new SqlParameter("@gpu",   c.GPU ?? "")
            }) > 0;
        }

        public bool Update(Computer c)
        {
            string sql = @"UPDATE Computers SET
                AreaName=@area, PricePerHour=@price, CPU=@cpu,
                RAM=@ram, GPU=@gpu, Note=@note
                WHERE ComputerID=@id";
            return DatabaseHelper.ExecuteNonQuery(sql, new[] {
                new SqlParameter("@area",  c.AreaName),
                new SqlParameter("@price", c.PricePerHour),
                new SqlParameter("@cpu",   c.CPU ?? ""),
                new SqlParameter("@ram",   c.RAM ?? ""),
                new SqlParameter("@gpu",   c.GPU ?? ""),
                new SqlParameter("@note",  c.Note ?? ""),
                new SqlParameter("@id",    c.ComputerID)
            }) > 0;
        }

        public bool Delete(int id) // Bổ sung hàm này cho Nội dung 1
        {
            return DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Computers WHERE ComputerID = @id",
                new[] { new SqlParameter("@id", id) }) > 0;
        }

        public List<Computer> GetByArea(string areaName) // Thêm để đủ Interface
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Computers WHERE AreaName = @a",
                new[] { new SqlParameter("@a", areaName) });
            var list = new List<Computer>();
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        private Computer Map(DataRow r) => new Computer
        {
            ComputerID = (int)r["ComputerID"],
            ComputerCode = r["ComputerCode"].ToString(),
            AreaName = r["AreaName"].ToString(),
            PricePerHour = (decimal)r["PricePerHour"],
            CPU = r["CPU"]?.ToString(),
            RAM = r["RAM"]?.ToString(),
            GPU = r["GPU"]?.ToString(),
            Status = r["Status"]?.ToString(),
            Note = r["Note"]?.ToString()
        };
    }
}