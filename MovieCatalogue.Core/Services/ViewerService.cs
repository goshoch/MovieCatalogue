using MovieCatalog.Data;
using MovieCatalog.Data.Entities;
using MovieCatalogue.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MovieCatalogue.Core.Services
{
    public class ViewerService : IViewerservice
    {
        private readonly ApplicationDbContext _context;

        public ViewerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Viewer>> GetAllAsync(string? search = null)
        {
            var query = _context.Viewers.Include(u => u.UserReviews).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u =>
                    u.FirstName.Contains(search) ||
                    u.LastName.Contains(search));
            }

            return await query.OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ToListAsync();
        }

        public async Task<Viewer?> GetByIdAsync(int id) =>
            await _context.Viewers
                .Include(u => u.UserReviews)
                .ThenInclude(ur => ur.Movie)
                .FirstOrDefaultAsync(u => u.Id == id);

        public async Task<List<Movie>> GetAllMoviesAsync() =>
            await _context.Movies.OrderBy(m => m.Title).ToListAsync();

        public async Task CreateAsync(Viewer user)
        {
            _context.Viewers.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Viewer user)
        {
            _context.Viewers.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.Viewers.Include(u => u.UserReviews).FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return false;
            if (user.UserReviews.Any()) return false;

            _context.Viewers.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
