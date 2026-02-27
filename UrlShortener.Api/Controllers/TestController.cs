using Microsoft.AspNetCore.Mvc;

namespace UrlShortener.Api.Controllers;

public class TestController : BaseController
{
    // Этот контроллер предназначен для тестирования работоспособности API.
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok("API is working!");
    }
}