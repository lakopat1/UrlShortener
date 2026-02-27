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

    public bool Add(Link link)
    {
        foreach (var item in Links)
        {
            if (link.Id == item.Id)
                return false;
        }

        if (string.IsNullOrWhiteSpace(link.ShortCode))
        {
            link.ShortCode = GenerateShortCode();
        }

        link.CreatedAtUtc = DateTime.UtcNow;
        link.Clicks = 0;

        Links.Add(link);
        return true;
    }

    public bool Remove(int id)
    {
        for (int i = 0; i < Links.Count; i++)
        {
            if (Links[i].Id == id)
            {
                var link = Links[i];
                Links.Remove(link);
                return true;
            }
        }
        return false;
    }

}
