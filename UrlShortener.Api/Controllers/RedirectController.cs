using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Storage;

namespace UrlShortener.Api.Controllers;

[ApiController]
public class RedirectController : ControllerBase
{
    // Этот контроллер предназначен для обработки перенаправлений по коротким ссылкам.
    private readonly LinkStorage storage;

    public RedirectController(LinkStorage storage)
    {
        this.storage = storage;
    }

    [HttpGet("/{code:length(8)}")]
    public IActionResult RedirectToOriginal(string code)
    {
        var link = storage.GetByCode(code);

        if (link == null)
            return NotFound("Короткая ссылка не найдена");

        storage.IncrementClicks(code);

        return Redirect(link.OriginalUrl);
    }
}