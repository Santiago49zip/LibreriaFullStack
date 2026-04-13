using Application.Entities;
using Core.Domains.Authors;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs.Authors;

namespace Biblioteca.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController : ControllerBase
{
    [HttpPost("Create")]
    public async Task<IActionResult> CreateAuthor(
        [FromBody] CreateAuthorRequestDto request,
        [FromServices] CreateAuthorDomain createAuthorDomain,
        CancellationToken ct)
    {

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var entity = new AuthorEntity
        {
            Name = request.Name,
            LastName = request.LastName,
            BirthDate = request.BirthDate,
            Country = request.Country,
            Biography = request.Biography
        };

        var result = await createAuthorDomain.Create(entity, ct);

        var response = new AuthorResponseDto
        {
            Id = entity.Id,
            Name = entity.Name,
            LastName = entity.LastName,
            BirthDate = entity.BirthDate,
            Country = entity.Country,
            Biography = entity.Biography
        };

        return Ok(response);
        
    }

    [HttpGet("List")]
    public async Task<IActionResult> ListAuthors(
        [FromQuery] GetAuthorsRequestDto request,
        [FromServices] AuthorListDomain authorListDomain,
        CancellationToken ct)
    {
        var result = await authorListDomain.GetAuthorsAsync(request, ct);

        var response = result.Select(a => new AuthorResponseDto
        {
            Id = a.Id,
            Name = a.Name,
            LastName = a.LastName,
            Country = a.Country
        });

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(
        int id,
        [FromServices] AuthorListDomain authorListDomain,
        CancellationToken ct)
    {
        var author = await authorListDomain.GetByIdAsync(id, ct);

        if (author == null)
            return NotFound();

        var response = new AuthorResponseDto
        {
            Id = author.Id,
            Name = author.Name,
            LastName = author.LastName,
            BirthDate = author.BirthDate,
            Country = author.Country,
            Biography = author.Biography
        };

        return Ok(response);
    }

    [HttpPut("Update")]
    public async Task<IActionResult> UpdateAuthor(
        [FromBody] UpdateAuthorRequestDto request,
        [FromServices] AuthorListDomain authorDomain,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var entity = new AuthorEntity
        {
            Id = request.Id,
            Name = request.Name,
            LastName = request.LastName,
            BirthDate = request.BirthDate,
            Country = request.Country,
            Biography = request.Biography
        };

        var updated = await authorDomain.UpdateAsync(entity, ct);

        if (!updated)
            return NotFound();

        return Ok("Autor actualizado correctamente");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(
        int id,
        [FromServices] AuthorListDomain authorDomain,
        CancellationToken ct)
    {
        var result = await authorDomain.DeleteAsync(id, ct);

        return result switch
        {
            "NOT_FOUND" => NotFound(),
            "HAS_BOOKS" => BadRequest("No se puede eliminar un autor con libros"),
            "DELETED" => Ok("Autor eliminado correctamente"),
            _ => StatusCode(500)
        };
    }
}