using LibraryManagementSystem.Models;
using System.Collections.Generic;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface ITransactionService
    {
        bool BorrowBook(int bookId, int memberId);
        bool ReturnBook(int bookId, int memberId);
        IEnumerable<Transaction> GetAllTransactions();
        IEnumerable<Transaction> GetActiveTransactions();
        IEnumerable<Transaction> GetMemberTransactions(int memberId);
    }
}