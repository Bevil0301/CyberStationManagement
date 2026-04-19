using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CyberStationManagement.Models;
using DAL.Interfaces;

namespace CyberStationManagement.DAL
{
    public class ComputerDAL : IComputerDAL
    {
        public List<Computer> GetAll()
        {
            var list = new List<Computer>();
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Computers ORDER BY AreaName, ComputerCode");
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public Computer GetById(int computerId)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Computers WHERE ComputerID = @id",
                new[] { new SqlParameter("@id", computerId) });
            return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
        }

        public List<Computer> GetByStatus(string status)
        {
            var list = new List<Computer>();
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Computers WHERE Status = @s ORDER BY ComputerCode",
                new[] { new SqlParameter("@s", status) });
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public List<Computer> GetByArea(string areaName)
        {
            var list = new List<Computer>();
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Computers WHERE AreaName = @a ORDER BY ComputerCode",
                new[] { new SqlParameter("@a", areaName) });
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public bool Add(Computer c)
        {
            string sql = @"INSERT INTO Computers
                (ComputerCode, AreaName, PricePerHour, CPU, RAM, GPU, Monitor, Status, Note)
                VALUES (@code, @area, @price, @cpu, @ram, @gpu, @mon, 'Available', @note)";
            return DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[] {
                new SqlParameter("@code",  c.ComputerCode),
                new SqlParameter("@area",  c.AreaName),
                new SqlParameter("@price", c.PricePerHour),
                new SqlParameter("@cpu",   (object)c.CPU     ?? DBNull.Value),
                new SqlParameter("@ram",   (object)c.RAM     ?? DBNull.Value),
                new SqlParameter("@gpu",   (object)c.GPU     ?? DBNull.Value),
                new SqlParameter("@mon",   (object)c.Monitor ?? DBNull.Value),
                new SqlParameter("@note",  (object)c.Note    ?? DBNull.Value)
            }) > 0;
        }

        public bool Update(Computer c)
        {
            string sql = @"UPDATE Computers SET
                AreaName=@area, PricePerHour=@price, CPU=@cpu,
                RAM=@ram, GPU=@gpu, Monitor=@mon, Note=@note
                WHERE ComputerID=@id";
            return DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter[] {
                new SqlParameter("@area",  c.AreaName),
                new SqlParameter("@price", c.PricePerHour),
                new SqlParameter("@cpu",   (object)c.CPU     ?? DBNull.Value),
                new SqlParameter("@ram",   (object)c.RAM     ?? DBNull.Value),
                new SqlParameter("@gpu",   (object)c.GPU     ?? DBNull.Value),
                new SqlParameter("@mon",   (object)c.Monitor ?? DBNull.Value),
                new SqlParameter("@note",  (object)c.Note    ?? DBNull.Value),
                new SqlParameter("@id",    c.ComputerID)
            }) > 0;
        }

        public bool UpdateStatus(int computerId, string status)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "UPDATE Computers SET Status = @s WHERE ComputerID = @id",
                new[] {
                    new SqlParameter("@s",  status),
                    new SqlParameter("@id", computerId)
                }) > 0;
        }

        public bool Delete(int computerId)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Computers WHERE ComputerID = @id",
                new[] { new SqlParameter("@id", computerId) }) > 0;
        }

        private Computer Map(DataRow r) => new Computer
        {
            ComputerID = (int)r["ComputerID"],
            ComputerCode = r["ComputerCode"].ToString(),
            AreaName = r["AreaName"].ToString(),
            PricePerHour = (decimal)r["PricePerHour"],
            CPU = r["CPU"] == DBNull.Value ? "" : r["CPU"].ToString(),
            RAM = r["RAM"] == DBNull.Value ? "" : r["RAM"].ToString(),
            GPU = r["GPU"] == DBNull.Value ? "" : r["GPU"].ToString(),
            Monitor = r["Monitor"] == DBNull.Value ? "" : r["Monitor"].ToString(),
            Status = r["Status"].ToString(),
            Note = r["Note"] == DBNull.Value ? "" : r["Note"].ToString()
        };
    }
}