using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Services.Interfaces;
using System.Web.Mvc;

namespace LibraryManagementSystem
{
    public class DependencyConfig
    {
        public static void RegisterDependencies()
        {
            // Register repositories
            DependencyResolver.SetResolver(new CustomDependencyResolver());
        }
    }

    // Simple Dependency Resolver
    public class CustomDependencyResolver : IDependencyResolver
    {
        private static readonly IRepository<Book> _bookRepository = new InMemoryRepository<Book>();
        private static readonly IRepository<Member> _memberRepository = new InMemoryRepository<Member>();
        private static readonly IRepository<Transaction> _transactionRepository = new InMemoryRepository<Transaction>();

        public object GetService(System.Type serviceType)
        {
            // Book Repository
            if (serviceType == typeof(IRepository<Book>))
                return _bookRepository;

            // Member Repository
            if (serviceType == typeof(IRepository<Member>))
                return _memberRepository;

            // Transaction Repository
            if (serviceType == typeof(IRepository<Transaction>))
                return _transactionRepository;

            // Book Service
            if (serviceType == typeof(IBookService))
                return new BookService(_bookRepository);

            // Member Service
            if (serviceType == typeof(IMemberService))
                return new MemberService(_memberRepository, _bookRepository);

            // Transaction Service
            if (serviceType == typeof(ITransactionService))
                return new TransactionService(_transactionRepository, _bookRepository, _memberRepository);

            // Controllers
            if (serviceType == typeof(Controllers.BooksController))
                return new Controllers.BooksController(new BookService(_bookRepository));

            if (serviceType == typeof(Controllers.MembersController))
                return new Controllers.MembersController(new MemberService(_memberRepository, _bookRepository));

            if (serviceType == typeof(Controllers.TransactionsController))
                return new Controllers.TransactionsController(
                    new TransactionService(_transactionRepository, _bookRepository, _memberRepository),
                    new BookService(_bookRepository),
                    new MemberService(_memberRepository, _bookRepository));

            if (serviceType == typeof(Controllers.ReportsController))
                return new Controllers.ReportsController(
                    new BookService(_bookRepository),
                    new MemberService(_memberRepository, _bookRepository));

            if (serviceType == typeof(Controllers.HomeController))
                return new Controllers.HomeController();

            return null;
        }

        public System.Collections.Generic.IEnumerable<object> GetServices(System.Type serviceType)
        {
            return new System.Collections.Generic.List<object>();
        }
    }
}