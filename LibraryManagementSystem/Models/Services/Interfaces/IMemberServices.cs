using LibraryManagementSystem.Models;
using System.Collections.Generic;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<Member> GetAllMembers();
        Member GetMemberById(int id);
        void AddMember(Member member);
        void UpdateMember(Member member);
        IEnumerable<Book> GetMemberBorrowedBooks(int memberId);
    }
}