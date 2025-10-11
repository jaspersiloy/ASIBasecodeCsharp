using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Mvc;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace ASI.Basecode.WebApp.Controllers
{
    public class BookController : ControllerBase<BookController>
    {
        private readonly IBookService _bookService;

        public BookController(
            IBookService bookService,
            IHttpContextAccessor httpContextAccessor,
            ILoggerFactory loggerFactory,
            IConfiguration configuration,
            IMapper mapper = null) : base(httpContextAccessor, loggerFactory, configuration, mapper)
        {
            _bookService = bookService;
        }

        /// <summary>
        /// Returns Book List View
        /// </summary>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Get all books (AJAX)
        /// </summary>
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            try
            {
                var books = _bookService.GetAllBooks();
                return Json(new { success = true, data = books });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get book by ID (AJAX)
        /// </summary>
        [HttpGet]
        public IActionResult GetBook(int id)
        {
            try
            {
                var book = _bookService.GetBookById(id);
                if (book == null)
                {
                    return Json(new { success = false, message = "Book not found" });
                }
                return Json(new { success = true, data = book });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Create a new book (AJAX)
        /// </summary>
        [HttpPost]
        public IActionResult CreateBook([FromBody] BookViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }

                _bookService.AddBook(model);
                return Json(new { success = true, message = "Book created successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing book (AJAX)
        /// </summary>
        [HttpPost]
        public IActionResult UpdateBook([FromBody] BookViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }

                _bookService.UpdateBook(model);
                return Json(new { success = true, message = "Book updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Delete a book (AJAX)
        /// </summary>
        [HttpPost]
        public IActionResult DeleteBook(int id)
        {
            try
            {
                _bookService.DeleteBook(id);
                return Json(new { success = true, message = "Book deleted successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Check if book code exists (AJAX)
        /// </summary>
        [HttpGet]
        public IActionResult CheckBookTitle(string bookTitle, int? excludeId = null)
        {
            try
            {
                var exists = _bookService.BookExists(bookTitle, excludeId);
                return Json(new { exists = exists });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
