using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.DataContext;
using UrlShortener.Api.Storage;
using UrlShortener.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core + SQLite
builder.Services.AddDbContext<SqliteDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Storage через интерфейс
builder.Services.AddScoped<IStorage, SqliteEfStorage>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

//Настройка middleware компонентов 
app.UseCors();

// Swagger доступен только в режиме разработки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ConfigMiddleware>();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

// SPA fallback (вместо контроллера)
app.MapFallbackToFile("index.html");

app.Run();