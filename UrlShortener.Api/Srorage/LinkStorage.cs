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

    public bool UpdateLink(LinkDto linkDto, int id)
    {
        for (int i = 0; i < Links.Count; i++)
        {
            if (Links[i].Id == id)
            {
                var link = Links[i];

                if (!string.IsNullOrEmpty(linkDto.OriginalUrl))
                {
                    link.OriginalUrl = linkDto.OriginalUrl;
                }

                return true;
            }
        }
        return false;
    }

    public Link? GetByCode(string code)
    {
        foreach (var link in Links)
        {
            if (link.ShortCode == code)
                return link;
        }
        return null;
    }

    public bool IncrementClicks(string code)
    {
        var link = GetByCode(code);
        if (link == null) return false;

        link.Clicks++;
        return true;
    }

    private static string GenerateShortCode()
    {
        return Guid.NewGuid().ToString("N").Substring(0, 8);
    }
}
