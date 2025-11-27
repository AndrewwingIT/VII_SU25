using PRN232.Lab2.CoffeeStore.Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.Lab2.CoffeeStore.Repositories.Interfaces
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<List<Payment>> GetPaymentsByMethodAsync(string paymentMethod);
        Task<List<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<Payment> GetPaymentByOrderAsync(int orderId);
        Task<decimal> GetTotalPaymentAmountAsync(DateTime? startDate = null, DateTime? endDate = null);
    }
}
