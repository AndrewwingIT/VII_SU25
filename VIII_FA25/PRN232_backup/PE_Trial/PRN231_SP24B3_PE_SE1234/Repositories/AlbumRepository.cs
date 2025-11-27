using Microsoft.EntityFrameworkCore;
using Repositories.Basic;
using Repositories.DBContext;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class AlbumRepository : GenericRepository<Album>
    {
        public AlbumRepository() { }

        public AlbumRepository(PRN231_SP24_AlbumDBContext context) => _context = context;
        public async Task<List<Album>> GetAllAsync()
        {
            var item = await _context.Albums.ToListAsync();
            return item ?? new List<Album>();
        }
    }
}
