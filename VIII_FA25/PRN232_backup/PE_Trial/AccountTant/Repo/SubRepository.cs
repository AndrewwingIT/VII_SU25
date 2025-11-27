using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryNamespace
{
    public class SubRepository : GenericRepository<SubDAO>
    {
        public SubRepository() { }

        public SubRepository(DBContext context) => _context = context;
        public async Task<List<SubDAO>> GetAllAsync()
        {
            var item = await _context.SubDAOs.ToListAsync();
            return item ?? new List<SubDAO>();
        }
    }
}
