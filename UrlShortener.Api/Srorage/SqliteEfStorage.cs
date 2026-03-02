using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.DataContext;
using UrlShortener.Api.Models;

namespace UrlShortener.Api.Storage;

public class SqliteEfStorage : IStorage
{
    private readonly SqliteDbContext _dbContext;

    public SqliteEfStorage(SqliteDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddLinkAsync(Link link)
    {
        _dbContext.UrlLinks.Add(link);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Link?> GetLinkAsync(string shortCode)
    {
        return await _dbContext.UrlLinks.FirstOrDefaultAsync(l => l.ShortCode == shortCode);
    }

    public async Task UpdateLinkAsync(Link link)
    {
        _dbContext.UrlLinks.Update(link);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteLinkAsync(string shortCode)
    {
        var entity = await _dbContext.UrlLinks.FirstOrDefaultAsync(l => l.ShortCode == shortCode);
        if (entity is null) return;

        _dbContext.UrlLinks.Remove(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<Link>> GetAllLinksAsync()
    {
        return await _dbContext.UrlLinks.AsNoTracking().ToListAsync();
    }
}