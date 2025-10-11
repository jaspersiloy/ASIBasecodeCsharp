using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ASI.Basecode.Services.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;
        private readonly IMapper _mapper;

        public BookService(IBookRepository repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public IEnumerable<BookViewModel> GetAllBooks()
        {
            var books = _repository.GetBooks().ToList();
            return _mapper.Map<IEnumerable<BookViewModel>>(books);
        }

        public BookViewModel GetBookById(int id)
        {
            var book = _repository.GetBookById(id);
            return _mapper.Map<BookViewModel>(book);
        }

        public void AddBook(BookViewModel model)
        {
            if (_repository.BookExists(model.BookTitle))
            {
                throw new InvalidDataException("Book with this title already exists");
            }

            var book = _mapper.Map<Book>(model);
            book.CreatedTime = DateTime.Now;
            book.UpdatedTime = DateTime.Now;
            book.CreatedBy = Environment.UserName;
            book.UpdatedBy = Environment.UserName;

            _repository.AddBook(book);
        }

        public void UpdateBook(BookViewModel model)
        {
            var existingBook = _repository.GetBookById(model.Id);
            if (existingBook == null)
            {
                throw new InvalidDataException("Book not found");
            }

            // Check if book title is being changed and if it already exists
            if (existingBook.Title != model.BookTitle &&
                _repository.BookExists(model.BookTitle))
            {
                throw new InvalidDataException("Book with this code already exists");
            }

            _mapper.Map(model, existingBook);
            existingBook.UpdatedTime = DateTime.Now;
            existingBook.UpdatedBy = Environment.UserName;

            _repository.UpdateBook(existingBook);
        }

        public void DeleteBook(int id)
        {
            var book = _repository.GetBookById(id);
            if (book == null)
            {
                throw new InvalidDataException("Book not found");
            }

            _repository.DeleteBook(book);
        }

        public bool BookExists(string BookTitle, int? excludeId = null)
        {
            var books = _repository.GetBooks()
                .Where(x => x.Title == BookTitle);

            if (excludeId.HasValue)
            {
                books = books.Where(x => x.Id != excludeId.Value);
            }

            return books.Any();
        }
    }
}
