using PRN232.Lab2.CoffeeStore.Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.Lab2.CoffeeStore.Repositories.Interfaces
{
    public interface IOrderDetailRepository : IGenericRepository<OrderDetail>
    {
        Task<List<OrderDetail>> GetOrderDetailsByOrderIdAsync(int orderId);
        Task<List<OrderDetail>> GetOrderDetailsWithProductAsync(int orderId);
        Task<OrderDetail> GetOrderDetailWithProductAsync(int orderDetailId);
        Task<bool> OrderDetailExistsAsync(int orderId, int productId);
    }
}
