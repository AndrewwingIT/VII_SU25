using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountServiceNamespace
{
    public class AccountService
    {
        private readonly AccountRepository _repository;
        public AccountService() => _repository = new AccountRepository();

        public async Task<AccountDAO> Authenticate(string email, string password)
        {
            return await _repository.GetAccount(email, password);
        }
    }
}
