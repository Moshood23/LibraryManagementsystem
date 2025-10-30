using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IRepository<Transaction> _transactionRepository;
        private readonly IRepository<Book> _bookRepository;
        private readonly IRepository<Member> _memberRepository;

        public TransactionService(
            IRepository<Transaction> transactionRepository,
            IRepository<Book> bookRepository,
            IRepository<Member> memberRepository)
        {
            _transactionRepository = transactionRepository;
            _bookRepository = bookRepository;
            _memberRepository = memberRepository;
        }

        public bool BorrowBook(int bookId, int memberId)
        {
            var book = _bookRepository.GetById(bookId);
            var member = _memberRepository.GetById(memberId);

            if (book == null || member == null || book.Status != BookStatus.Available)
                return false;

            // Update book status
            book.Status = BookStatus.Borrowed;
            book.BorrowedByMemberId = memberId;
            book.BorrowedDate = DateTime.Now;
            _bookRepository.Update(book);

            // Update member's borrowed books
            member.BorrowedBookIds.Add(bookId);
            _memberRepository.Update(member);

            // Create transaction
            var transaction = new Transaction
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowDate = DateTime.Now,
                Status = TransactionStatus.Active
            };
            _transactionRepository.Add(transaction);

            return true;
        }

        public bool ReturnBook(int bookId, int memberId)
        {
            var book = _bookRepository.GetById(bookId);
            var member = _memberRepository.GetById(memberId);

            if (book == null || member == null || book.Status != BookStatus.Borrowed)
                return false;

            // Update book status
            book.Status = BookStatus.Available;
            book.BorrowedByMemberId = null;
            book.BorrowedDate = null;
            _bookRepository.Update(book);

            // Update member's borrowed books
            member.BorrowedBookIds.Remove(bookId);
            _memberRepository.Update(member);

            // Update transaction
            var transaction = _transactionRepository
                .Find(t => t.BookId == bookId && t.MemberId == memberId && t.Status == TransactionStatus.Active)
                .FirstOrDefault();

            if (transaction != null)
            {
                transaction.ReturnDate = DateTime.Now;
                transaction.Status = TransactionStatus.Returned;
                _transactionRepository.Update(transaction);
            }

            return true;
        }

        public IEnumerable<Transaction> GetAllTransactions()
        {
            return _transactionRepository.GetAll();
        }

        public IEnumerable<Transaction> GetActiveTransactions()
        {
            return _transactionRepository.Find(t => t.Status == TransactionStatus.Active);
        }

        public IEnumerable<Transaction> GetMemberTransactions(int memberId)
        {
            return _transactionRepository.Find(t => t.MemberId == memberId);
        }
    }
}