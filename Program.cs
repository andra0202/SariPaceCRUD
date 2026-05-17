using Microsoft.EntityFrameworkCore;
using SariPaceCRUD.Models;

var builder = WebApplication.CreateBuilder(args);

// ADD THIS: Register the AppDbContext service with an In-Memory Database engine
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("SariPaceDb"));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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