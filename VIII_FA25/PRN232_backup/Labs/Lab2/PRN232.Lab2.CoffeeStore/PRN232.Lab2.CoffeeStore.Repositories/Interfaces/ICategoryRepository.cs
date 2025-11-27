using PRN232.Lab2.CoffeeStore.Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.Lab2.CoffeeStore.Repositories.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<List<Category>> GetCategoriesWithProductAsync();
        Task<Category?> GetCategoryByNameAsync(string name);
        Task<List<Category>> SearchCategoriesAsync(string searchTerm);
        Task<bool> CategoryExistAsync(string name, int? excludeId = null);
    }
}
