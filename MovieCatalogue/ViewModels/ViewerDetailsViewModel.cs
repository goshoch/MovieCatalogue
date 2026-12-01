using System.Collections.Generic;
using MovieCatalog.Data.Entities;

namespace MovieCatalogue.ViewModels
{
    public class ViewerDetailsViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public List<ViewerReview> Reviews { get; set; } = new();
        public List<Movie> AllMovies { get; set; } = new();
    }
}
