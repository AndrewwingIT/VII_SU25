using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainServiceNamespace
{
    public class MainService
    {
        private readonly MainRepository _repository;

        public MainService() => _repository ??= new MainRepository();

        public async Task<List<MainDAO>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<MainDAO> GetByIdAsync(int code)
        {
            return await _repository.GetByIdAsync(code);
        }

        public async Task<List<MainDAO>> SearchAsync(int code, string name)
        {
            return await _repository.SearchAsync(code, name);
        }

        public async Task<PaginationResult<List<MainDAO>>> SearchWithPaginationAsync(MainSearchRequest request)
        {
            return await _repository.SearchWithPaginationAsync(request);
        }

        public async Task<int> CreateAsync(MainDAO entity)
        {
            return await _repository.CreateAsync(entity);
        }

        public async Task<int> UpdateAsync(MainDAO entity)
        {
            return await _repository.UpdateAsync(entity);
        }

        public async Task<bool> DeleteAsync(int code)
        {
            var item = await _repository.GetByIdAsync(code);

            if (item != null)
            {
                return await _repository.RemoveAsync(item);
            }

            return false;
        }
    }
}
