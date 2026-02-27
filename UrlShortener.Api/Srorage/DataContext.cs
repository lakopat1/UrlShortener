using UrlShortener.Api.Models;
namespace UrlShortener.Api.Storage;

//Временное локальное хранилище для данных. 
public class DataContext 
{
    public DataContext()
    {
        this.Str = String.Empty;
    }

    public string Str { get; set; }
}

