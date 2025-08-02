using Microsoft.AspNetCore.Mvc;
using PRELIM_A2_BSIT31A1_IAN_CORPUZ.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PRELIM_A2_BSIT31A1_IAN_CORPUZ.Controllers
{
    public class LibraryController : Controller
    {
       
        private static List<Author> authors = new List<Author>
{
    new Author { Id = 1, Name = "Lewis Carroll", AsIs = "Filipino Author" },
    new Author { Id = 2, Name = "George Orwell", AsIs = "Filipino Author" },
    new Author { Id = 3, Name = "Jane Austen", AsIs = "Filipino Author" },
    new Author { Id = 4, Name = "Jules Verne", AsIs = "Filipino Author" },
    new Author { Id = 5, Name = "Charles Dickens", AsIs = "Filipino Author" }
};

        private static List<Book> books = new List<Book>
{
    new Book { Id = 1, Title = "Alice in Wonderland", Author = authors[0], DateLastReturned = DateTime.Now.AddDays(-1), IsAvailable = true },
    new Book { Id = 2, Title = "Animal Farm", Author = authors[0], DateLastReturned = DateTime.Now.AddDays(-5), IsAvailable = false },
    new Book { Id = 3, Title = "Pride and Prejudice", Author = authors[0], DateLastReturned = DateTime.Now.AddDays(-10), IsAvailable = true },
    new Book { Id = 4, Title = "Around the World in Eighty Days", Author = authors[0], DateLastReturned = DateTime.Now.AddDays(-2), IsAvailable = true },
    new Book { Id = 5, Title = "A Tale of Two Cities", Author = authors[0], DateLastReturned = DateTime.Now.AddDays(-7), IsAvailable = false }
};

        private static List<User> users = new List<User>
        {
            new User
            {
                Id = 1,
                Name = "Student 1",
                BorrowedBooks = new List<Book>()
            }
        };

        public IActionResult Index()
        {
            var library = new Library
            {
                Books = books,
                Users = users
            };

            return View(library);
        }

        public IActionResult Details(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }

        public IActionResult CreateBook()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBook(Book book)
        {
            book.Id = books.Count + 1;
            book.Author = authors.First(); 
            book.DateLastReturned = DateTime.Now;
            books.Add(book);
            return RedirectToAction("Index");
        }

        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateUser(User user)
        {
            user.Id = users.Count + 1;
            users.Add(user);
            return RedirectToAction("Index");
        }
    }
}
