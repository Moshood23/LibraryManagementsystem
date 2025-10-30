// Controllers/TransactionsController.cs
using LibraryManagementSystem.Services.Interfaces;
using LibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly ITransactionService _transactionService;
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;

        public TransactionsController(
            ITransactionService transactionService,
            IBookService bookService,
            IMemberService memberService)
        {
            _transactionService = transactionService;
            _bookService = bookService;
            _memberService = memberService;
        }

        public IActionResult Borrow()
        {
            var viewModel = new BorrowBookViewModel
            {
                AvailableBooks = _bookService.GetAvailableBooks()
                    .Select(b => new BookViewModel
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Author = b.Author,
                        Status = b.Status.ToString()
                    }).ToList(),
                Members = _memberService.GetAllMembers()
                    .Select(m => new MemberViewModel
                    {
                        Id = m.Id,
                        Name = m.Name,
                        Email = m.Email
                    }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Borrow(BorrowBookViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = _transactionService.BorrowBook(model.BookId, model.MemberId);
                if (success)
                {
                    TempData["Success"] = "Book borrowed successfully!";
                    return RedirectToAction("Index", "Reports");
                }
                else
                {
                    TempData["Error"] = "Unable to borrow book. Please try again.";
                }
            }

            // Reload dropdown data
            model.AvailableBooks = _bookService.GetAvailableBooks()
                .Select(b => new BookViewModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Status = b.Status.ToString()
                }).ToList();
            model.Members = _memberService.GetAllMembers()
                .Select(m => new MemberViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Email = m.Email
                }).ToList();

            return View(model);
        }

        public IActionResult Return()
        {
            var borrowedBooks = _bookService.GetBorrowedBooks()
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.Author,
                    b.BorrowedByMemberId,
                    MemberName = b.BorrowedByMemberId.HasValue
                        ? _memberService.GetMemberById(b.BorrowedByMemberId.Value)?.Name
                        : null
                }).ToList();

            return View(borrowedBooks);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Return(int bookId, int memberId)
        {
            var success = _transactionService.ReturnBook(bookId, memberId);
            if (success)
            {
                TempData["Success"] = "Book returned successfully!";
            }
            else
            {
                TempData["Error"] = "Unable to return book. Please try again.";
            }
            return RedirectToAction(nameof(Return));
        }

        public IActionResult Index()
        {
            var transactions = _transactionService.GetAllTransactions();
            return View(transactions);
        }
    }
}