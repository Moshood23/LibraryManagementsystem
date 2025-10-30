using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IRepository<Member> _memberRepository;
        private readonly IRepository<Book> _bookRepository;

        public MemberService(IRepository<Member> memberRepository, IRepository<Book> bookRepository)
        {
            _memberRepository = memberRepository;
            _bookRepository = bookRepository;
        }

        public IEnumerable<Member> GetAllMembers()
        {
            return _memberRepository.GetAll();
        }

        public Member GetMemberById(int id)
        {
            return _memberRepository.GetById(id);
        }

        public void AddMember(Member member)
        {
            _memberRepository.Add(member);
        }

        public void UpdateMember(Member member)
        {
            _memberRepository.Update(member);
        }

        public IEnumerable<Book> GetMemberBorrowedBooks(int memberId)
        {
            var member = _memberRepository.GetById(memberId);
            if (member == null) return new List<Book>();

            return _bookRepository.Find(b => member.BorrowedBookIds.Contains(b.Id));
        }
    }
}