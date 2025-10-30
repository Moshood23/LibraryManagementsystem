// Program.cs
using LibraryManagementSystem;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Register repositories as Singletons (in-memory storage)
builder.Services.AddSingleton<IRepository<Book>, InMemoryRepository<Book>>();
builder.Services.AddSingleton<IRepository<Member>, InMemoryRepository<Member>>();
builder.Services.AddSingleton<IRepository<Transaction>, InMemoryRepository<Transaction>>();

// Register services as Scoped
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

var app = builder.Build();

// Seed initial data
DataSeeder.SeedData(
    app.Services.GetRequiredService<IRepository<Book>>(),
    app.Services.GetRequiredService<IRepository<Member>>()
);

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();