using System.Collections.Generic;

namespace LibraryManagementSystem.ViewModels
{
    public class ReportsViewModel
    {
        public List<BorrowedBookReport> BorrowedBooks { get; set; }
        public List<BookViewModel> AvailableBooks { get; set; }
        public List<MemberBorrowingReport> MemberReports { get; set; }
    }

    public class BorrowedBookReport
    {
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public string BorrowedBy { get; set; }
        public string BorrowedDate { get; set; }
    }

    public class MemberBorrowingReport
    {
        public string MemberName { get; set; }
        public string Email { get; set; }
        public int BorrowedBooksCount { get; set; }
        public List<string> BorrowedBookTitles { get; set; }
    }
}