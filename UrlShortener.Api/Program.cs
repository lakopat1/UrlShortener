using UrlShortener.Api.Storage;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<LinkStorage>();
// AddSingleton - это метод расширени.
// Если нам нужно что-то, что должно быть одним и тем же для всех запросов, то мы используем AddSingleton.

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();