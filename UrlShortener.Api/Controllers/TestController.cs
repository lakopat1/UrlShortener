using Microsoft.AspNetCore.Mvc;

namespace UrlShortener.Api.Controllers;

public class TestController : BaseController
{
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok("API is working!");
    }
}