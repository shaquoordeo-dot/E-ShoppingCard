using auto.ecom.api.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace auto.ecom.api.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AutoDbContext _context;
        public CategoryService(AutoDbContext context)
        {
            _context = context;
        }

        public Task<List<Category>> GetAllCategoryAsync(CancellationToken cancellationToken = default)
        {
            return _context.Categories
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        public Task<Category?> GetCategoryByIdAsync(int id, CancellationToken cancellationToken)
        {
            return _context.Categories
                .AsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync(cancellationToken);

        }

        public async Task<Category> CreateCategoryAsync(Category category, CancellationToken cancellationToken)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync(cancellationToken);
            return category;
        }
        public async Task<Category?> UpdateCategoryAsync(int id, Category category, CancellationToken cancellationToken)
        {
            var existingCategory = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (existingCategory is null)
            {
                return null;
            }
            _context.Entry(existingCategory)
                    .CurrentValues
                    .SetValues(category);
            await _context.SaveChangesAsync(cancellationToken);
            return existingCategory;
        }

        public async Task<bool> DeleteCategoryAsync(int id, CancellationToken cancellationToken)
        {
            var category = await _context.Categories
                                         .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (category is null)
            {
                return false;
            }
            _context.Remove(category);        
            await _context.SaveChangesAsync(cancellationToken) ;
            return true;
        }
    }
}
