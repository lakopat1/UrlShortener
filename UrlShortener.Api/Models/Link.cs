using System;
namespace UrlShortener.Api.Models;

public class Link
{
    public int Id { get; set; }                  // идентификатор записи
    public string OriginalUrl { get; set; } = ""; // Длинный URL
    public string ShortCode { get; set; } = "";   // Сокращенный URL
    public DateTime CreatedAtUtc { get; set; }   // Дата создания
    public int Clicks { get; set; }              // Количество кликов по сокращенному URL
}
