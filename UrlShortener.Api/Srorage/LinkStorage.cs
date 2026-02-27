using UrlShortener.Api.Dto;
using UrlShortener.Api.Models;
namespace UrlShortener.Api.Storage;

public class LinkStorage
{
    private List<Link> Links { get; set; }

    public LinkStorage()
    {
        // Сначало in-memory: а позже заменим на SQLite/EF без перестройки контроллеров.
       this.Links= new List<Link>();
    }

}