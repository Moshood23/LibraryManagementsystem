// Controllers/ReportsController.cs
using LibraryManagementSystem.Services.Interfaces;
using LibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;

        public ReportsController(IBookService bookService, IMemberService memberService)
        {
            _bookService = bookService;
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            var viewModel = new ReportsViewModel
            {
                BorrowedBooks = _bookService.GetBorrowedBooks()
                    .Where(b => b.BorrowedByMemberId.HasValue)
                    .Select(b => new BorrowedBookReport
                    {
                        BookTitle = b.Title,
                        BookAuthor = b.Author,
                        BorrowedBy = _memberService.GetMemberById(b.BorrowedByMemberId!.Value)?.Name ?? "Unknown",
                        BorrowedDate = b.BorrowedDate?.ToString("MM/dd/yyyy") ?? ""
                    }).ToList(),

                AvailableBooks = _bookService.GetAvailableBooks()
                    .Select(b => new BookViewModel
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Author = b.Author,
                        Status = b.Status.ToString()
                    }).ToList(),

                MemberReports = _memberService.GetAllMembers()
                    .Select(m => new MemberBorrowingReport
                    {
                        MemberName = m.Name,
                        Email = m.Email,
                        BorrowedBooksCount = m.BorrowedBookIds.Count,
                        BorrowedBookTitles = _memberService.GetMemberBorrowedBooks(m.Id)
                            .Select(b => b.Title)
                            .ToList()
                    }).ToList()
            };

            return View(viewModel);
        }
    }
}