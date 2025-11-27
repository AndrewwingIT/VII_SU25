using Microsoft.EntityFrameworkCore;
using Repositories.Basic;
using Repositories.ModelExtensions;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class BearProfileRepository : GenericRepository<BearProfile>
    {
        public BearProfileRepository(FA25BearDBContext context) : base(context)
        {
        }

        public async Task<List<BearProfile>> GetAllAsync()
        {
            var query = GetQueryable();

            query = query.OrderByDescending(i => i.BearProfileId).AsNoTracking();
            return await query.ToListAsync();
        }


        public IQueryable<BearProfile> GetQueryable()
            => _dbSet
            .Include(i => i.BearType)
            .AsQueryable();


        public override async Task<BearProfile?> GetByIdAsync(int id)
            => await GetQueryable().FirstAsync(h => h.BearProfileId == id);

        public async Task<int> CreateAsync(BearProfile entity)
        {
            entity.BearProfileId = _dbSet.Max(x => x.BearProfileId) + 1;

            return await base.CreateAsync(entity);
        }

        public async Task<int> UpdateAsync(BearProfile entity)
        {
            entity.BearType = null;
            return await base.UpdateAsync(entity);
        }


        public async Task<List<BearProfile>> SearchAsync(string? bearName, int? bearWeight)
        {
            var query = GetQueryable();

            if (!string.IsNullOrWhiteSpace(bearName))
            {
                query = query.Where(h => h.BearName.Contains(bearName));
            }

            if (bearWeight.HasValue)
            {
                query = query.Where(h => h.BearWeight == bearWeight);
            }

            query.OrderByDescending(h => h.BearProfileId);

            query.AsNoTracking();

            return await query.ToListAsync();
        }



        //public async Task<PaginationResult<List<BearProfile>>> SearchWithPaginationAsync(SearchRequestDto request)
        //{
        //    var items = await SearchAsync(request.BearName, request.BearWeight);
        //    var totalItems = items.Count();
        //    var totalPages = (int)Math.Ceiling((double)totalItems / request.PageSize.Value);

        //    items = items.Skip((request.CurrentPage.Value - 1) * request.PageSize.Value).Take(request.PageSize.Value).ToList();

        //    var result = new PaginationResult<List<BearProfile>>
        //    {
        //        TotalItems = totalItems,
        //        TotalPages = totalPages,
        //        CurrentPages = request.CurrentPage.Value,
        //        PageSizes = request.PageSize.Value,
        //        Items = items
        //    };
        //    return result;
        //}
    }
}
