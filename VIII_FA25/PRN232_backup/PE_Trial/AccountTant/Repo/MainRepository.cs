using Microsoft.EntityFrameworkCore;

namespace MainRepositoryNamespace
{
    public class MainRepository : GenericRepository<MainDAO>
    {
        public MainRepository() { }

        public MainRepository(DBContext context) => _context = context;

        public async Task<List<MainDAO>> GetAllAsync()
        {
            return await _context.MainDAOs.Include(c => c.SubDAO).OrderByDescending(x => x.SubDAOId).ToListAsync();
        }

        public async Task<MainDAO> GetByIdAsync(int code)
        {
            return await _context.MainDAOs
                .Include(d => d.SubDAO)
                .FirstOrDefaultAsync(d => d.MainDAOId == code);
        }

        public async Task<List<MainDAO>> SearchAsync(int? number, string name)
        {
            var item = await _context.MainDAOs.Include(d => d.SubDAO)
                .Where(d =>
                    (number == 0 || d.number == number || number == null) &&
                    (string.IsNullOrEmpty(name) || d.SubDAO.SubDAOName.Contains(name))
                ).OrderByDescending(d => d.MainDAOId).ToListAsync();

            return item ?? new List<MainDAO>();
        }

        public async Task<PaginationResult<List<MainDAO>>> SearchWithPaginationAsync(MainSearchRequest request)
        {
            var items = await SearchAsync(request.Name, request.Id);
            var totalItems = items.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / request.PageSize.Value);

            items = items.Skip((request.CurrentPage.Value - 1) * request.PageSize.Value).Take(request.PageSize.Value).ToList();

            var result = new PaginationResult<List<MainDAO>>
            {
                TotalItems = totalItems,
                TotalPages = totalPages,
                CurrentPages = request.CurrentPage.Value,
                PageSizes = request.PageSize.Value,
                Items = items
            };
            return result;
        }

    }
}
