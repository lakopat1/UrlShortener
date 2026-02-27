using UrlShortener.Api.Dto;
using UrlShortener.Api.Models;

namespace UrlShortener.Api.Storage;

public class LinkStorage
{
    private List<Link> Links { get; set; } = new List<Link>();

    public LinkStorage()
    {
        // Сначало in-memory: а позже заменим на SQLite/EF без перестройки контроллеров.
       this.Links= new List<Link>();
    }

    public List<Link> GetLinks()
    {
        return Links;
    }


}
