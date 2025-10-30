// Services/Interfaces/IBookService.cs
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface IBookService
    {
        IEnumerable<Book> GetAllBooks();
        Book? GetBookById(int id);
        void AddBook(Book book);
        void UpdateBook(Book book);
        void DeleteBook(int id);
        IEnumerable<Book> GetAvailableBooks();
        IEnumerable<Book> GetBorrowedBooks();
        bool IsBookAvailable(int bookId);
    }
}