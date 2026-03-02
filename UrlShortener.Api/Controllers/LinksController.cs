using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Dto;
using UrlShortener.Api.Models;
using UrlShortener.Api.Storage;
using System.Security.Cryptography;

namespace UrlShortener.Api.Controllers;

public class LinksController : BaseController
{
    private readonly IStorage _storage;

    public LinksController(IStorage storage)
    {
        _storage = storage;
    }

    // GET /api/links
    [HttpGet]
    public async Task<IActionResult> GetLinks()
    {
        var links = await _storage.GetAllLinksAsync();
        return Ok(links);
    }

    // POST /api/links
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Link link)
    {
        if (string.IsNullOrWhiteSpace(link.OriginalUrl))
            return BadRequest("OriginalUrl не должен быть пустым");

        link.CreatedAtUtc = DateTime.UtcNow;
        link.Clicks = 0;

        if (string.IsNullOrWhiteSpace(link.ShortCode))
            link.ShortCode = GenerateShortCode(8);

        await _storage.AddLinkAsync(link);
        return Ok(link);
    }

    // PUT /api/links/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] LinkDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.OriginalUrl))
            return BadRequest("OriginalUrl обязателен для обновления");

        // Достаём сущность, обновляем, сохраняем
        // (если у тебя в IStorage нет GetById — проще добавить, но можно и через GetAll, хуже)
        var all = await _storage.GetAllLinksAsync();
        var link = all.FirstOrDefault(x => x.Id == id);

        if (link is null)
            return NotFound("Запись с таким ID не найдена");

        link.OriginalUrl = dto.OriginalUrl;

        await _storage.UpdateLinkAsync(link);
        return Ok();
    }

    // DELETE /api/links/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        // лучше иметь DeleteByIdAsync, но сделаем через поиск как выше
        var all = await _storage.GetAllLinksAsync();
        var link = all.FirstOrDefault(x => x.Id == id);

        if (link is null)
            return NotFound("Запись с таким ID не найдена");

        // если у тебя Delete по shortCode:
        await _storage.DeleteLinkAsync(link.ShortCode);

        return NoContent();
    }

    private static string GenerateShortCode(int length = 8)
    {
        const string alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var bytes = RandomNumberGenerator.GetBytes(length);
        var chars = new char[length];

        for (int i = 0; i < length; i++)
            chars[i] = alphabet[bytes[i] % alphabet.Length];

        return new string(chars);
    }



}