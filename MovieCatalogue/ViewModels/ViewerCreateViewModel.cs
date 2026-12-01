using System.ComponentModel.DataAnnotations;

namespace MovieCatalogue.ViewModels
{
    public class ViewerCreateViewModel
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(30)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(30)]
        public string LastName { get; set; } = string.Empty;
    }
}
