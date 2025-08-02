using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PRELIM_A2_31A2_Jose_Ranarion.Models;
using System.Collections.Generic;
using System.Linq;

namespace PRELIM_A2_31A2_Jose_Ranarion.Controllers
{
    public class LibraryController : Controller
    {
        private static Library _library = new Library();

        private static List<Author> _authors = new List<Author>
        {
            new Author { AuthorId = 1, Name = "Jane Austen", Biography = "English novelist known for Pride and Prejudice." },
            new Author { AuthorId = 2, Name = "George Orwell", Biography = "British writer famous for 1984 and Animal Farm." },
            new Author { AuthorId = 3, Name = "J.K. Rowling", Biography = "British author best known for Harry Potter series." },
            new Author { AuthorId = 4, Name = "Ernest Cline", Biography = "Author of Ready Player One." }
        };

        // Display all books
        public IActionResult ViewAllBooks()
        {
            var books = _library.ListOfBooks;

            // No need to assign Author here
            return View(books);
        }

        // GET: Add new book form
        [HttpGet]
        public IActionResult AddBook()
        {
           ViewBag.Authors = _authors;
            return View();
        }

        // POST: Add book logic
        [HttpPost]
        public IActionResult AddBook(Book newBook)
        {
            newBook.BookId = _library.ListOfBooks.Count + 1;

            // newBook.AuthorName should now have the input value from the form

            _library.ListOfBooks.Add(newBook);
            return RedirectToAction("ViewAllBooks");
        }

        // GET: Borrow a book
        public IActionResult Borrow(int id)
        {
            var book = _library.ListOfBooks.FirstOrDefault(b => b.BookId == id);
            if (book != null && !book.IsBorrowed)
            {
                ViewBag.BookId = book.BookId;
                ViewBag.Title = book.Title;
                return View();
            }
            return RedirectToAction("ViewAllBooks");
        }

        // POST: Borrow logic
        [HttpPost]
        public IActionResult Borrow(int id, string borrowerName)
        {
            var book = _library.ListOfBooks.FirstOrDefault(b => b.BookId == id);
            if (book != null && !book.IsBorrowed)
            {
                book.IsBorrowed = true;
                book.BorrowerName = borrowerName;
                book.DateBorrowed = DateTime.Now;
                book.DateReturned = null;
            }
            return RedirectToAction("ViewAllBooks");
        }

        // GET: Return a book
        public IActionResult Return(int id)
        {
            var book = _library.ListOfBooks.FirstOrDefault(b => b.BookId == id);
            if (book != null && book.IsBorrowed)
            {
                book.IsBorrowed = false;
                book.DateReturned = DateTime.Now;
            }
            return RedirectToAction("ViewBorrowedBooks");
        }

        // View only borrowed books
        public IActionResult ViewBorrowedBooks()
        {
            var borrowedBooks = _library.ListOfBooks
                .Where(b => b.DateBorrowed != null)
                .ToList();

            // ✅ FIX: Remove this block if you're using AuthorName only
            // foreach (var book in borrowedBooks)
            // {
            //     book.Author = _authors.FirstOrDefault(a => a.AuthorId == book.AuthorId);
            // }

            return View(borrowedBooks); // ✅ THIS IS CORRECT
        }
        public IActionResult ViewReturnedBooks()
        {
            var returnedBooks = _library.ListOfBooks
                .Where(b => b.IsBorrowed == false && b.DateReturned != null)
                .ToList();

            // ❌ REMOVE this
            // foreach (var book in returnedBooks)
            // {
            //     book.Author = _authors.FirstOrDefault(a => a.AuthorId == book.AuthorId);
            // }

            return View(returnedBooks);
        }
    }
}
