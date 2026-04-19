using CyberStationManagement.DAL;
using CyberStationManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace CyberStationManagement.BLL
{
    public class MaintenanceBLL
    {
        private readonly MaintenanceDAL _dal;
        private readonly ComputerDAL _computerDAL;

        public MaintenanceBLL()
        {
            _dal = new MaintenanceDAL();
            _computerDAL = new ComputerDAL();
        }
        public MaintenanceBLL(MaintenanceDAL dal, ComputerDAL computerDAL)
        {
            _dal = dal;
            _computerDAL = computerDAL;
        }

        public List<MaintenanceModel> GetAll(string statusFilter = null)
            => _dal.GetAll(statusFilter);

        public List<MaintenanceModel> GetByComputer(int computerID)
            => _dal.GetByComputer(computerID);

        public DataTable GetCostReport(int month, int year)
            => _dal.GetCostReport(month, year);

        // ----------------------------------------------------------------
        // TẠO YÊU CẦU BẢO TRÌ MỚI
        // ----------------------------------------------------------------
        public (bool ok, string msg) CreateMaintenance(MaintenanceModel m)
        {
            if (m.ComputerID <= 0)
                return (false, "Chua chon may tinh.");
            if (string.IsNullOrWhiteSpace(m.MaintenanceType))
                return (false, "Loai bao tri khong duoc de trong.");
            if (m.Cost < 0)
                return (false, "Chi phi khong duoc am.");

            try
            {
                m.StartTime = DateTime.Now;
                m.Status = "Pending";
                _dal.Add(m);

                // Chuyển máy sang trạng thái Maintenance
                _computerDAL.UpdateStatus(m.ComputerID, "Maintenance");
                return (true, "Tao yeu cau bao tri thanh cong!");
            }
            catch (Exception ex) { return (false, "Loi: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // CẬP NHẬT TRẠNG THÁI (InProgress / Done)
        // ----------------------------------------------------------------
        public (bool ok, string msg) UpdateStatus(int maintenanceID, int computerID,
                                                   string newStatus, decimal cost, string solution)
        {
            try
            {
                DateTime? endTime = newStatus == "Done" ? DateTime.Now : (DateTime?)null;
                _dal.UpdateStatus(maintenanceID, newStatus, endTime, cost, solution);

                // Khi Done → trả máy về Available
                if (newStatus == "Done")
                    _computerDAL.UpdateStatus(computerID, "Available");

                return (true, newStatus == "Done"
                    ? "Hoan thanh bao tri! May da tra ve trang thai San sang."
                    : "Cap nhat trang thai thanh cong.");
            }
            catch (Exception ex) { return (false, "Loi: " + ex.Message); }
        }

        // ----------------------------------------------------------------
        // XOÁ
        // ----------------------------------------------------------------
        public (bool ok, string msg) Delete(int maintenanceID)
        {
            try
            {
                _dal.Delete(maintenanceID);
                return (true, "Da xoa ban ghi bao tri.");
            }
            catch (Exception ex) { return (false, "Khong the xoa: " + ex.Message); }
        }
    }
}