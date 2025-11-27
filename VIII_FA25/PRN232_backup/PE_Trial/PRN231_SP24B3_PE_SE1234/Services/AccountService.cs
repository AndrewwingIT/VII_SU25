using Repositories;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AccountService
    {
        private readonly AccountRepository _repository;
        public AccountService() => _repository = new AccountRepository();

        public async Task<UserRole> Authenticate(string userName, string passphrase)
        {
            return await _repository.GetAccount(userName, passphrase);
        }
    }
}
