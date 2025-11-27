using Microsoft.EntityFrameworkCore;
using Repositories.Basic;
using Repositories.DBContext;
using Repositories.Models;

namespace Repositories
{
    public class SongRepository : GenericRepository<Song>
    {
        public SongRepository() { }

        public SongRepository(PRN231_SP24_AlbumDBContext context) => _context = context;

        public async Task<List<Song>> GetAllAsync()
        {
            return await _context.Songs.Include(c => c.Album).OrderByDescending(x => x.AlbumID).ToListAsync();
        }

        public async Task<Song> GetByIdAsync(int code)
        {
            return await _context.Songs
                .Include(d => d.Album)
                .FirstOrDefaultAsync(d => d.SongID == code);
        }
    }
}
