using Microsoft.EntityFrameworkCore;
using Backend.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı (SQLite) Bağlantısı (Notlarını kaydetmek için şart)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=notes.db"));

// 2. CORS (Tarayıcı İzinleri - Bağlantı hatasını çözen kısım)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();

var app = builder.Build();

// CORS'u Aktif Et
app.UseCors("AllowAll");

app.MapControllers();

app.Run();