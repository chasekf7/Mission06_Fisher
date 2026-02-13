using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission06_Fisher.Data;
using Mission06_Fisher.Models;

namespace Mission06_Fisher.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieContext _context;

        public MoviesController(MovieContext context)
        {
            _context = context;
        }

        // GET: Movies/Add
        [HttpGet]
        public IActionResult Add()
        {
            var viewModel = new MovieViewModel
            {
                Categories = _context.Categories
                    .OrderBy(c => c.CategoryName)
                    .Select(c => new SelectListItem
                    {
                        Value = c.CategoryId.ToString(),
                        Text = c.CategoryName
                    })
                    .ToList()
            };

            return View(viewModel);
        }

        // POST: Movies/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(MovieViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(viewModel.Movie);
                _context.SaveChanges();

                return RedirectToAction("Confirmation", new { id = viewModel.Movie.MovieId });
            }

            // Re-populate categories on validation failure
            viewModel.Categories = _context.Categories
                .OrderBy(c => c.CategoryName)
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName
                })
                .ToList();

            return View(viewModel);
        }

        // GET: Movies/Confirmation/{id}
        public IActionResult Confirmation(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Category)
                .FirstOrDefault(m => m.MovieId == id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }
    }
}
