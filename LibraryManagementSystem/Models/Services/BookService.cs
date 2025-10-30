using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem.Services
{
    public class BookService : IBookService
    {
        private readonly IRepository<Book> _bookRepository;

        public BookService(IRepository<Book> bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public IEnumerable<Book> GetAllBooks()
        {
            return _bookRepository.GetAll();
        }

        public Book GetBookById(int id)
        {
            return _bookRepository.GetById(id);
        }

        public void AddBook(Book book)
        {
            book.Status = BookStatus.Available;
            _bookRepository.Add(book);
        }

        public void UpdateBook(Book book)
        {
            _bookRepository.Update(book);
        }

        public void DeleteBook(int id)
        {
            _bookRepository.Delete(id);
        }

        public IEnumerable<Book> GetAvailableBooks()
        {
            return _bookRepository.Find(b => b.Status == BookStatus.Available);
        }

        public IEnumerable<Book> GetBorrowedBooks()
        {
            return _bookRepository.Find(b => b.Status == BookStatus.Borrowed);
        }

        public bool IsBookAvailable(int bookId)
        {
            var book = _bookRepository.GetById(bookId);
            return book != null && book.Status == BookStatus.Available;
        }
    }
}