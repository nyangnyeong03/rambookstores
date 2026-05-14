using Microsoft.AspNetCore.Mvc;
using rambookstore.Models;

namespace rambookstore.Controllers
{
    public class BooksController : Controller
    {
        public IActionResult Index()
        {
            List<Book> books = new List<Book>()
            {
                new Book
                {
                    Id = 1,
                    Title = "Francine Almonte",
                    Author = "Ram Dass",
                    Price = 19.99M,
                    ImageUrl = "/images/francine.jpg"
                },

                new Book
                {
                    Id = 2,
                    Title = "Janry Mujar",
                    Author = "Ram Dass",
                    Price = 18.99M,
                    ImageUrl = "/images/janry.jpg"
                },

                new Book
                {
                    Id = 3,
                    Title = "Mark Anthony Naguit",
                    Author = "Ram Dass",
                    Price = 23.99M,
                    ImageUrl = "/images/naguit.jpg"
                }
            };

            return View(books);
        }
    }
}