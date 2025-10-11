using ASI.Basecode.Services.ServiceModels;
using System.Collections.Generic;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IBookService
    {
        IEnumerable<BookViewModel> GetAllBooks();
        BookViewModel GetBookById(int id);
        void AddBook(BookViewModel model);
        void UpdateBook(BookViewModel model);
        void DeleteBook(int id);
        bool BookExists(string bookTitle, int? excludeId = null);
    }
}
