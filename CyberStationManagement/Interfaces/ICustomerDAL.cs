using System.Collections.Generic;
using CyberStationManagement.Models;

namespace CyberStationManagement.Interfaces
{
    public interface ICustomerDAL
    {
        List<Customer> GetAll();
        Customer GetByID(int customerID);
        Customer GetByCode(string customerCode);
        bool Add(Customer c);
        bool Update(Customer c);
        bool Delete(int customerID);
        bool TopUp(int customerID, decimal amount, decimal bonus, int staffID);
    }
}
