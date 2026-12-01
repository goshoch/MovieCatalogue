using Microsoft.AspNetCore.Mvc;
using MovieCatalog.Data.Entities;
using MovieCatalogue.Core.Interfaces;
using MovieCatalogue.ViewModels;

namespace MovieCatalogue.Controllers
{
    public class ViewersController : Controller
    {
        private readonly IViewerservice _Viewerservice;

        public ViewersController(IViewerservice Viewerservice)
        {
            _Viewerservice = Viewerservice;
        }

        public async Task<IActionResult> Index(string search)
        {
            var Viewers = await _Viewerservice.GetAllAsync(search);

            var userList = Viewers.Select(u => new UserListViewModel
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                ReviewsCount = u.UserReviews?.Count ?? 0
            }).ToList();

            ViewBag.Search = search;

            return View(userList);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var user = await _Viewerservice.GetByIdAsync(id.Value);

            if (user == null)
                return NotFound();

            var allMovies = await _Viewerservice.GetAllMoviesAsync();

            var model = new UserDetailsViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Reviews = user.UserReviews?.Select(r => new ViewerReview
                {
                    ViewerId = r.ViewerId,
                    MovieId = r.MovieId,
                    Rating = r.Rating,
                    Movie = r.Movie
                }).ToList() ?? new List<ViewerReview>(),
                AllMovies = allMovies
            };

            return View(model);
        }

        public IActionResult Create()
        {
            return View(new ViewerCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ViewerCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new Viewer
            {
                FirstName = model.FirstName,
                LastName = model.LastName
            };

            await _Viewerservice.CreateAsync(user);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var user = await _Viewerservice.GetByIdAsync(id.Value);

            if (user == null)
                return NotFound();

            var model = new UserEditViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, UserEditViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var user = await _Viewerservice.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;

            await _Viewerservice.UpdateAsync(user);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var user = await _Viewerservice.GetByIdAsync(id.Value);

            if (user == null)
                return NotFound();

            var model = new UserDeleteViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                ReviewsCount = user.UserReviews?.Count ?? 0
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var canDelete = await _Viewerservice.DeleteAsync(id);

            if (!canDelete)
            {
                TempData["Error"] =
                    "Cannot delete a user with existing reviews. " +
                    "Delete their reviews first.";

                return RedirectToAction(nameof(Delete), new { id });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
