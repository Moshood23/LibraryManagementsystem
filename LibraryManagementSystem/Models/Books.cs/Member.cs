using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

        public DateTime MemberSince { get; set; }

        public List<int> BorrowedBookIds { get; set; }

        public Member()
        {
            BorrowedBookIds = new List<int>();
            MemberSince = DateTime.Now;
        }
    }
}