// DataSeeder.cs (Create this as a separate file in the root)
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;

namespace LibraryManagementSystem
{
    public static class DataSeeder
    {
        private static bool _isSeeded = false;

        public static void SeedData(IRepository<Book> bookRepository, IRepository<Member> memberRepository)
        {
            // Ensure we only seed once
            if (_isSeeded) return;
            _isSeeded = true;

            // Seed Books - Empty (no pre-loaded books)
            // Users will add their own books through the application

            // Seed Members - Empty (no pre-loaded members)
            // Users will add their own members through the application
        }
    }
}