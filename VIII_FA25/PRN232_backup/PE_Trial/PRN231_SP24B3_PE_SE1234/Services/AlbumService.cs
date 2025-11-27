using Repositories;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AlbumService
    {
        private readonly AlbumRepository _repository;

        public AlbumService() => _repository ??= new AlbumRepository();
        public async Task<List<Album>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
