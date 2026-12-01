using MovieCatalog.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MovieCatalogue.Core.Interfaces
{
    public interface IViewerservice
    {
        Task<List<Viewer>> GetAllAsync(string? search = null);
        Task<Viewer?> GetByIdAsync(int id);
        Task<List<Movie>> GetAllMoviesAsync();
        Task CreateAsync(Viewer user);
        Task UpdateAsync(Viewer user);
        Task<bool> DeleteAsync(int id);
    }
}
