using System.Collections.Generic;
using CyberStationManagement.Models;

namespace CyberStationManagement.Interfaces
{
    public interface IProductDAL
    {
        List<Product> GetAll();
        List<Product> GetAvailable();
        Product GetByID(int productID);
        bool Add(Product p);
        bool Update(Product p);
        bool Delete(int productID);
        bool UpdateStock(int productID, int quantity); // trừ tồn kho khi bán
    }
}