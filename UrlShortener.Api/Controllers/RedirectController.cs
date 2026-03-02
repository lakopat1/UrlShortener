using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Storage;

namespace UrlShortener.Api.Controllers;

[ApiController]
public class RedirectController : ControllerBase
{
    private readonly IStorage _storage;

    public RedirectController(IStorage storage)
    {
        _storage = storage;
    }

    [HttpGet("/{code:length(8)}")]
    public async Task<IActionResult> RedirectToOriginal(string code)
    {
        var link = await _storage.GetLinkAsync(code);

        if (link is null)
            return NotFound("Короткая ссылка не найдена");

        link.Clicks++;
        await _storage.UpdateLinkAsync(link);

        return Redirect(link.OriginalUrl);
    }
}