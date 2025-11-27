using Repositories;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class SongService
    {
        private readonly SongRepository _repository;

        public SongService() => _repository ??= new SongRepository();

        public async Task<List<Song>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Song> GetByIdAsync(int code)
        {
            return await _repository.GetByIdAsync(code);
        }


        public async Task<int> CreateAsync(Song entity)
        {
            return await _repository.CreateAsync(entity);
        }

        public async Task<int> UpdateAsync(Song entity)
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
