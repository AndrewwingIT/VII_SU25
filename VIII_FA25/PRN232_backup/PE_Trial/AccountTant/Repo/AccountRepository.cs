using Microsoft.EntityFrameworkCore;

namespace AccountRepositoryNamespace
{
    public class AccountRepository : GenericRepository<AccountDAO>
    {
        public AccountRepository() { }
        public AccountRepository(DBContext context) => _context = context;

        public async Task<AccountDAO?> GetAccount(string email, string password)
        {
            return await _context.AccountDAOs
                .FirstOrDefaultAsync(a => a.Email == email
                                    && a.Password == password);
        }
    }
}
