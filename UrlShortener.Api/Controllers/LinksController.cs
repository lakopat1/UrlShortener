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

    // Этот контроллер предназначен для управления ссылками: создание, обновление, удаление и получение списка всех ссылок.


    // GET /api/links
    [HttpGet]
    public IActionResult GetLinks()
    {
        var links = storage.GetLinks();
        return Ok(links);
    }

    // POST /api/links
    [HttpPost]
    public IActionResult Create([FromBody] Link link)
    {
        if (string.IsNullOrWhiteSpace(link.OriginalUrl))
            return BadRequest("OriginalUrl не должен быть пустым");

        var created = storage.Add(link);

        if (!created)
            return Conflict("Запись с таким ID уже существует");

        return Ok(link);
    }

    // PUT /api/links/{id}
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] LinkDto dto)
    {
        // Учебная версия: если поле не прислали — ошибка
        if (string.IsNullOrWhiteSpace(dto.OriginalUrl))
            return BadRequest("OriginalUrl обязателен для обновления");

        var updated = storage.UpdateLink(dto, id);

        if (!updated)
            return NotFound("Запись с таким ID не найдена");

        return Ok();
    }

    // DELETE /api/links/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var removed = storage.Remove(id);

        if (!removed)
            return NotFound("Запись с таким ID не найдена");

        return NoContent();
    }
}