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
        public IActionResult Index() //Home View
        {
            return View();
        }

        public IActionResult AboutMe() //About View
        {
            return View();
        }

        [HttpGet]
        public IActionResult Movies() //Get request for the movies page
        {
            return View();
        }

        [HttpPost]
        public IActionResult Movies(Movie response)
        {
            _context.Movies.Add(response); //Add the record to the database
            _context.SaveChanges();

            return View("Confirmation", response); //Send them to the Confirmation and tell them their movie was submitted
        }
    }
}
