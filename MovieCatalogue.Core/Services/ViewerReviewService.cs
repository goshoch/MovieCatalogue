using MovieCatalog.Data;
using MovieCatalog.Data.Entities;
using MovieCatalogue.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MovieCatalogue.Core.Services
{
    public class ViewerReviewService : IUserReviewService
    {
        private readonly ApplicationDbContext _context;

        public ViewerReviewService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UserExistsAsync(int viewerId) =>
            await _context.Viewers.AnyAsync(u => u.Id == viewerId);

        public async Task<bool> MovieExistsAsync(int movieId) =>
            await _context.Movies.AnyAsync(m => m.Id == movieId);

        public async Task<bool> ReviewExistsAsync(int viewerId, int movieId) =>
            await _context.ViewerReviews.AnyAsync(r => r.ViewerId == viewerId && r.MovieId == movieId);

        public async Task<ViewerReview?> GetReviewAsync(int viewerId, int movieId) =>
            await _context.ViewerReviews
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(r => r.ViewerId == viewerId && r.MovieId == movieId);

        public async Task CreateAsync(ViewerReview review)
        {
            _context.ViewerReviews.Add(review);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRatingAsync(int viewerId, int movieId, double rating)
        {
            var review = await _context.ViewerReviews
                .FirstOrDefaultAsync(r => r.ViewerId == viewerId && r.MovieId == movieId);
            if (review != null)
            {
                review.Rating = rating;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int viewerId, int movieId)
        {
            var review = await _context.ViewerReviews
                .FirstOrDefaultAsync(r => r.ViewerId == viewerId && r.MovieId == movieId);
            if (review != null)
            {
                _context.ViewerReviews.Remove(review);
                await _context.SaveChangesAsync();
            }
        }
    }
}
