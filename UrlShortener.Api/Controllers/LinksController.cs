using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Dto;
using UrlShortener.Api.Models;
using UrlShortener.Api.Storage;

namespace UrlShortener.Api.Controllers;

public class LinksController : BaseController
{
    private readonly LinkStorage storage;

    public LinksController(LinkStorage storage)
    {
        this.storage = storage;
    }

    // GET /api/links
    [HttpGet]
    public IActionResult GetLinks()
    {
        var links = storage.GetLinks();
        return Ok(links);
    }


}