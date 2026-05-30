using Microsoft.AspNetCore.Mvc;
using BookValidationApp.Models;

namespace BookValidationApp.Controllers
{
    public class BookController : Controller
    {
        private static List<Book> _books = new List<Book>();

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Book newBook)
        {
            if (ModelState.IsValid)
            {
                newBook.Id = _books.Count + 1;
                _books.Add(newBook);
                ViewBag.Success = "Thêm thành công thành công!";
                return View();
            }

            return View(newBook);
        }
    }
}