using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        [StringLength(100)]
        public string Author { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        [StringLength(13, MinimumLength = 10)]
        public string ISBN { get; set; }

        [Range(1000, 9999)]
        public int PublicationYear { get; set; }

        public BookStatus Status { get; set; }

        public int? BorrowedByMemberId { get; set; }

        public DateTime? BorrowedDate { get; set; }
    }

    public enum BookStatus
    {
        Available,
        Borrowed
    }
}