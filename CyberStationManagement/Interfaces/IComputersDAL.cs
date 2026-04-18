using CyberStationManagement.Models;
using System;
using System.Collections.Generic;

namespace DAL.Interfaces
{
    public interface IComputerDAL
    {
        // 1. Lấy danh sách toàn bộ máy tính
        List<Computer> GetAll();

        // 2. Lấy thông tin chi tiết một máy theo ID
        Computer GetById(int computerId);

        // 3. Thêm máy mới
        bool Add(Computer computer);

        // 4. Cập nhật thông tin cấu hình máy (CPU, RAM, GPU...)
        bool Update(Computer computer);

        // 5. Cập nhật riêng trạng thái máy (Trống, Đang dùng, Bảo trì)
        // Hàm này rất quan trọng cho Nội dung 2
        bool UpdateStatus(int computerId, string status);

        // 6. Xóa máy
        bool Delete(int computerId);

        // 7. Tìm kiếm máy theo khu vực (VIP, Thường...)
        List<Computer> GetByArea(string areaName);
    }
}