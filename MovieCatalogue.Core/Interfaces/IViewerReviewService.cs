using MovieCatalog.Data.Entities;
using System.Threading.Tasks;

namespace MovieCatalogue.Core.Interfaces
{
    public interface IUserReviewService
    {
        Task<bool> UserExistsAsync(int viewerId);
        Task<bool> MovieExistsAsync(int movieId);
        Task<bool> ReviewExistsAsync(int viewerId, int movieId);
        Task<ViewerReview?> GetReviewAsync(int viewerId, int movieId);
        Task CreateAsync(ViewerReview review);
        Task UpdateRatingAsync(int viewerId, int movieId, double rating);
        Task DeleteAsync(int viewerId, int movieId);
    }
}
