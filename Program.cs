var builder = WebApplication.CreateBuilder(args);

// Register services (Dependency Injection)
DependencyConfig.RegisterDependencies(builder.Services);

builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline (routing, etc.)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// Seed initial data
DataSeeder.SeedData(app.Services);

app.Run();