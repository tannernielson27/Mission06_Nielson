using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission06_Nielson.Models;

namespace Mission06_Nielson.Controllers
{

    /// Controller for the Joel Hilton Movie Collection app.
    /// Handles listing, adding, editing, and deleting movies.

    public class HomeController : Controller
    {
        private readonly MovieContext _context;

        public HomeController(MovieContext context)
        {
            _context = context;
        }

        /// Home page view.
        public IActionResult Index()
        {
            return View();
        }

        /// About Joel page.
        public IActionResult AboutMe()
        {
            return View();
        }

        /// Display form to add a new movie. Category is pre-populated from dropdown.
        [HttpGet]
        public IActionResult Movies()
        {
            ViewBag.Categories = new SelectList(_context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList(), "CategoryId", "CategoryName");


            return View("Movies", new Movie());
        }

        /// POST: Add new movie to database. Required: Title, Year, Edited, CopiedToPlex. Year must be >= 1888.
        [HttpPost]
        public IActionResult Movies(Movie response)
        {
            if (ModelState.IsValid)
            {
                _context.MovieCollection.Add(response);
                _context.SaveChanges();
                return View("Confirmation", response);
            }

            // Validation failed - redisplay form with categories
            ViewBag.Categories = new SelectList(_context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList(), "CategoryId", "CategoryName");

            return View(response);
        }

        /// Lists all movies from the database.
        public IActionResult MovieList()
        {
            var movies = _context.MovieCollection
                .Include(x => x.Category)
                .ToList();
            return View(movies);
        }

        /// GET: Display form to edit existing movie. Category selected from pre-populated dropdown.
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var recordToEdit = _context.MovieCollection
                .Single(x => x.MovieId == id);

            ViewBag.Categories = new SelectList(_context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList(), "CategoryId", "CategoryName");

            return View("Movies", recordToEdit);
        }

        /// POST: Save changes to movie in database.
        [HttpPost]
        public IActionResult Edit(Movie updatedInfo)
        {
            if (ModelState.IsValid)
            {
                _context.Update(updatedInfo);
                _context.SaveChanges();
                return RedirectToAction("MovieList");
            }

            ViewBag.Categories = new SelectList(_context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList(), "CategoryId", "CategoryName");

            return View("Movies", updatedInfo);
        }

        /// GET: Display confirmation before deleting a movie.
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var recordToDelete = _context.MovieCollection
                .Single(x => x.MovieId == id);

            return View(recordToDelete);
        }

        /// Remove movie from database
        [HttpPost]
        public IActionResult Delete(Movie movie)
        {
            var movieToDelete = _context.MovieCollection.Find(movie.MovieId);
            if (movieToDelete != null)
            {
                _context.MovieCollection.Remove(movieToDelete);
                _context.SaveChanges();
            }

            return RedirectToAction("MovieList");
        }

    }
}
