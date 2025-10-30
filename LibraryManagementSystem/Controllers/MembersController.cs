// Controllers/MembersController.cs
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            var members = _memberService.GetAllMembers();
            return View(members);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Member member)
        {
            if (ModelState.IsValid)
            {
                _memberService.AddMember(member);
                TempData["Success"] = "Member added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        public IActionResult Details(int id)
        {
            var member = _memberService.GetMemberById(id);
            if (member == null)
            {
                return NotFound();
            }

            var borrowedBooks = _memberService.GetMemberBorrowedBooks(id);
            ViewBag.BorrowedBooks = borrowedBooks;
            return View(member);
        }
    }
}