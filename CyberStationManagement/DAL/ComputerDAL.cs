using System.Collections.Generic;
using System.Data.SqlClient;
using CyberStationManagement.Models;

namespace CyberStationManagement.DAL
{
    public class ComputerDAL
    {
        public static List<Computer> GetAll()
        {
            var list = new List<Computer>();
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Computers ORDER BY AreaName, ComputerCode");

            foreach (System.Data.DataRow r in dt.Rows)
                list.Add(Map(r));
            return list;
        }

        public static List<Computer> GetByStatus(string status)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Computers WHERE Status = @s ORDER BY ComputerCode",
                new[] { new SqlParameter("@s", status) });

            var list = new List<Computer>();
            foreach (System.Data.DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public static bool UpdateStatus(int computerId, string status)
        {
            int rows = DatabaseHelper.ExecuteNonQuery(
                "UPDATE Computers SET Status = @s WHERE ComputerID = @id",
                new[] {
                    new SqlParameter("@s", status),
                    new SqlParameter("@id", computerId)
                });
            return rows > 0;
        }

        public static bool Add(Computer c)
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

        public static bool Update(Computer c)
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

        private static Computer Map(System.Data.DataRow r) => new Computer
        {
            ComputerID = (int)r["ComputerID"],
            ComputerCode = r["ComputerCode"].ToString(),
            AreaName = r["AreaName"].ToString(),
            PricePerHour = (decimal)r["PricePerHour"],
            CPU = r["CPU"].ToString(),
            RAM = r["RAM"].ToString(),
            GPU = r["GPU"].ToString(),
            Status = r["Status"].ToString(),
            Note = r["Note"].ToString()
        };
    }
}