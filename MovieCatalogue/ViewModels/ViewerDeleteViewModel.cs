namespace MovieCatalogue.ViewModels
{
    public class ViewerDeleteViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int ReviewsCount { get; set; }
    }
}
