using PRN232.Lab1.CoffeeStore.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.Lab1.CoffeeStore.Data
{
    public class ProductInMenuRepository
    {
        private readonly CoffeeStoreDbContext _context;

        public ProductInMenuRepository(CoffeeStoreDbContext context)
        {
            _context = context;
        }

        public async Task AddProductInMenu(int menuId, int productId, int quantity)
        {
            var productInMenu = new ProductInMenu
            {
                MenuId = menuId,
                ProductId = productId,
                Quantity = quantity
            };
            await _context.ProductInMenus.AddAsync(productInMenu);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProductInMenu(int menuId, int productId, int quantity)
        {
            var productInMenu = await _context.ProductInMenus.FindAsync(menuId, productId);
            if (productInMenu != null)
            {
                productInMenu.Quantity = quantity;
                _context.ProductInMenus.Update(productInMenu);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteProductInMenu(int menuId, int productId)
        {
            var productInMenu = await _context.ProductInMenus.FindAsync(menuId, productId);
            if (productInMenu != null)
            {
                _context.ProductInMenus.Remove(productInMenu);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteProductInMenuByMenuId(int id)
        {
            var productInMenus = _context.ProductInMenus.Where(p => p.MenuId == id);
            _context.ProductInMenus.RemoveRange(productInMenus);
            await _context.SaveChangesAsync();
        }
    }
}
