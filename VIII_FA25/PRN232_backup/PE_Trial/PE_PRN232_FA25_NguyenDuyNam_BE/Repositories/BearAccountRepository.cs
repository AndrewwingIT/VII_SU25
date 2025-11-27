using Microsoft.EntityFrameworkCore;
using Repositories.Basic;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class BearAccountRepository :GenericRepository<BearAccount>
    {
        public BearAccountRepository(FA25BearDBContext context) : base(context)
        {
        }

        public async Task<BearAccount?> GetUserAccount(string email, string password)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

        }
    }
}
