using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubServiceNamespace
{
    public class SubService
    {
        private readonly SubRepository _repository;

        public SubService() => _repository ??= new SubRepository();
        public async Task<List<SubDAO>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
