using Application.DTOs.Books;
using Application.Entities;
using Core.Domains.Books;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    
    [HttpPost("Create")]
    public async Task<IActionResult> CreateBook(
        [FromBody] CreateBookRequestDto request,
        [FromServices] BookDomain bookDomain,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var entity = new BookEntity
        {
            Title = request.Title,
            NumberOfPages = request.NumberOfPages,
            AuthorId = request.AuthorId
        };

        var created = await bookDomain.CreateAsync(entity, ct);

        if (!created)
            return BadRequest("El autor no existe");

        var response = new BookResponseDto
        {
            Id = entity.Id,
            Title = entity.Title,
            NumberOfPages = entity.NumberOfPages,
            AuthorId = entity.AuthorId,
            AuthorName = entity.Author?.Name ?? ""
        };

        return Ok(response);
    }

    [HttpGet("List")]
    public async Task<IActionResult> GetAll([FromServices] BookDomain bookDomain, CancellationToken ct)
    {
        var books = await bookDomain.GetAllAsync(ct);

        var response = books.Select(b => new BookResponseDto
        {
            Id = b.Id,
            Title = b.Title,
            NumberOfPages = b.NumberOfPages,
            AuthorId = b.AuthorId,
            AuthorName = b.Author?.Name ?? "",
            CoverImageUrl = b.CoverImageUrl
        });

        return Ok(response);
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        [FromServices] BookDomain bookDomain,
        CancellationToken ct)
    {
        var result = await bookDomain.GetByIdAsync(id, ct);

        if (result == null)
            return NotFound();

        var response = new BookResponseDto
        {
            Id = result.Id,
            Title = result.Title,
            NumberOfPages = result.NumberOfPages,
            AuthorId = result.AuthorId,
            AuthorName = ""
        };

        return Ok(response);
    }

    
    [HttpPut("Update")]
    public async Task<IActionResult> UpdateBook(
        [FromBody] CreateBookRequestDto request,
        [FromServices] BookDomain bookDomain,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var entity = new BookEntity
        {
            Id = request.Id, 
            Title = request.Title,
            NumberOfPages = request.NumberOfPages,
            AuthorId = request.AuthorId
        };

        var updated = await bookDomain.UpdateAsync(entity, ct);

        if (!updated)
            return NotFound();

        return Ok("Libro actualizado correctamente");
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(
        int id,
        [FromServices] BookDomain bookDomain,
        CancellationToken ct)
    {
        var deleted = await bookDomain.DeleteAsync(id, ct);

        if (!deleted)
            return NotFound();

        return Ok("Libro eliminado correctamente");
    }

    [HttpPost("{id}/upload-cover")]
    public async Task<IActionResult> UploadCover(int id, IFormFile file, [FromServices] BookDomain bookDomain, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Archivo inválido");

        var uploadsFolder = Path.Combine("wwwroot", "covers");

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream, ct);
        }

        var book = await bookDomain.GetByIdAsync(id, ct);

        if (book == null)
            return NotFound();

        book.CoverImageUrl = $"/covers/{fileName}";

        await bookDomain.UpdateAsync(book, ct);

        return Ok(new { message = "Imagen subida", url = book.CoverImageUrl });
    }
}