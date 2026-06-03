using Microsoft.EntityFrameworkCore;
using TamaLife.Data;
using TamaLife.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// ─── SQLite через Entity Framework Core ──────────────────────────────────────
// База даних = файл tamalife.db поряд з програмою. Нічого встановлювати не треба!
var connectionString = builder.Configuration.GetConnectionString("SqliteConnection")
    ?? "Data Source=tamalife.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString)
);

builder.Services.AddScoped<DatabaseRepository>();
builder.Services.AddScoped<GameStateService>();

var app = builder.Build();

// ─── Автоматичне створення файлу бази даних при першому запуску ──────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // створює tamalife.db якщо його ще немає
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
