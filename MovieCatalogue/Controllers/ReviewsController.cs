using Microsoft.AspNetCore.Mvc;
using MovieCatalog.Data.Entities;
using MovieCatalogue.Core.Interfaces;
using MovieCatalogue.ViewModels;

namespace MovieCatalogue.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly IUserReviewService _reviewService;

        public ReviewsController(IUserReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Create(
            int viewerId, int movieId)
        {
            var userExists = await _reviewService.UserExistsAsync(viewerId);
            var movieExists = await _reviewService.MovieExistsAsync(movieId);

            if (!userExists || !movieExists)
                return NotFound();

            var exists = await _reviewService.ReviewExistsAsync(viewerId, movieId);

            if (exists)
                return Conflict();

            return View("Create", new ReviewInputViewModel
            {
                viewerId = viewerId,
                MovieId = movieId,
                Rating = 1
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ReviewInputViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Create", model);

            var userExists = await _reviewService.UserExistsAsync(model.viewerId);
            var movieExists = await _reviewService.MovieExistsAsync(model.MovieId);

            if (!userExists || !movieExists)
                return NotFound();

            var exists = await _reviewService.ReviewExistsAsync(model.viewerId, model.MovieId);

            if (exists)
                return Conflict();

            var review = new ViewerReview
            {
                ViewerId = model.viewerId,
                MovieId = model.MovieId,
                Rating = model.Rating
            };

            await _reviewService.CreateAsync(review);

            return RedirectToAction(
                "Details", "Viewers",
                new { id = model.viewerId });
        }

        public async Task<IActionResult> Edit(
            int viewerId, int movieId)
        {
            var review = await _reviewService.GetReviewAsync(viewerId, movieId);

            if (review == null)
                return NotFound();

            var model = new ReviewInputViewModel
            {
                viewerId = review.ViewerId,
                MovieId = review.MovieId,
                Rating = review.Rating
            };

            return View("Edit", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            ReviewInputViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Edit", model);

            var review = await _reviewService.GetReviewAsync(model.viewerId, model.MovieId);

            if (review == null)
                return NotFound();

            await _reviewService.UpdateRatingAsync(model.viewerId, model.MovieId, model.Rating);

            return RedirectToAction(
                "Details", "Viewers",
                new { id = review.ViewerId });
        }

        public async Task<IActionResult> Delete(
            int viewerId, int movieId)
        {
            var review = await _reviewService.GetReviewAsync(viewerId, movieId);

            if (review == null)
                return NotFound();

            return View("Delete", review);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int viewerId, int movieId)
        {
            var review = await _reviewService.GetReviewAsync(viewerId, movieId);

            if (review == null)
                return NotFound();

            await _reviewService.DeleteAsync(viewerId, movieId);

            return RedirectToAction(
                "Details", "Viewers",
                new { id = viewerId });
        }
    }
}
