using System;
using UrlShortener.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace UrlShortener.Api.Storage;

public interface IStorage
{
    // Интерфейс IStorage используется для абстрагирования слоя хранения данных.
    // Это позволяет контроллерам зависеть от контракта, а не от конкретной реализации,
    // и при необходимости менять способ хранения (EF, SQL, InMemory) без изменения бизнес-логики.

    // без изменения контроллеров (принцип Dependency Inversion).
    Task AddLinkAsync(Link link);
    Task<Link?> GetLinkAsync(string shortCode);
    Task UpdateLinkAsync(Link link);
    Task DeleteLinkAsync(string shortCode);
    Task<IEnumerable<Link>> GetAllLinksAsync();
}