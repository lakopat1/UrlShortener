using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Models;

namespace UrlShortener.Api.DataContext;

public class SqliteDbContext : DbContext
{
    public DbSet<Link> UrlLinks { get; set; }

    public SqliteDbContext(DbContextOptions<SqliteDbContext> options) : base(options)
    {
        //Описание свзей между сущностями, если необходимо
    }

}