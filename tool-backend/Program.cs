using Microsoft.EntityFrameworkCore;
using tool_backend.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ToolDbContext>(options =>
    options.UseSqlite("Data Source= songs.db"));

var app = builder.Build();

app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();