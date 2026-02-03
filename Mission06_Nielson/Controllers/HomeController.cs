using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Nielson.Models;

namespace Mission06_Nielson.Controllers
{
    public class HomeController : Controller
    {

        private MovieContext _context;

        public HomeController(MovieContext temp)
        {
            _context = temp;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AboutMe()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Movies()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Movies(Movie response)
        {
            _context.Movies.Add(response); //Add the record to the database
            _context.SaveChanges();

            return View("Confirmation", response);
        }
    }
}
