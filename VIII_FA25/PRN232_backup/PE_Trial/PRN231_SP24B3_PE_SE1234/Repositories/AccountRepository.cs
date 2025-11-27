using Microsoft.EntityFrameworkCore;
using Repositories.Basic;
using Repositories.DBContext;
using Repositories.Models;

namespace Repositories
{
    public class AccountRepository : GenericRepository<UserRole>
    {
        public AccountRepository() { }
        public AccountRepository(PRN231_SP24_AlbumDBContext context) => _context = context;

        public async Task<UserRole?> GetAccount(string username, string passphrase)
        {
            return await _context.UserRoles
                .FirstOrDefaultAsync(a => a.Username == username
                                    && a.Passphrase == passphrase);
        }
    }
}
