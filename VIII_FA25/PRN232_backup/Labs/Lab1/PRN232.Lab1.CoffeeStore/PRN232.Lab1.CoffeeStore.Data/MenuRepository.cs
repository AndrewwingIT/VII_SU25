using Microsoft.EntityFrameworkCore;
using PRN232.Lab1.CoffeeStore.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.Lab1.CoffeeStore.Data
{
    public class MenuRepository
    {
        private readonly CoffeeStoreDbContext _context;


        public MenuRepository(CoffeeStoreDbContext context)
        {
            _context = context;
        }

        public async Task<List<Menu>> GetAllMenus()
        {
            return await _context.Menus.ToListAsync();
        }

        public async Task<Menu?> GetMenuById(int id)
        {
            return await _context.Menus.Include(m => m.ProductInMenus).ThenInclude(pim => pim.Product).FirstOrDefaultAsync(m => m.MenuId == id);
        }

        public async Task<Menu?> AddMenu(Menu menu)
        {
            await _context.Menus.AddAsync(menu);
            await _context.SaveChangesAsync();
            var addedMenu = await GetMenuById(menu.MenuId);
            return addedMenu;
        }

        public async Task<Menu?> UpdateMenu(Menu menu)
        {
            _context.Menus.Update(menu);
            await _context.SaveChangesAsync();
            var updatedMenu = await GetMenuById(menu.MenuId);
            return updatedMenu;
        }

        public async Task DeleteMenu(int id)
        {
           var menu = await GetMenuById(id);
           _context.Menus.Remove(menu);
           await _context.SaveChangesAsync();
        }
    }
}
