using Application.DTOs.Loans;
using Application.Entities;
using Core.Domains.Loans;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController(LoanDomain loanDomain) : ControllerBase
{
    private readonly LoanDomain _loanDomain = loanDomain;

    /// <summary>
    /// Crear un préstamo
    /// </summary>
    [HttpPost("Create")]
    public async Task<IActionResult> Create(
        [FromBody] CreateLoanRequestDto request,
        CancellationToken ct)
    {
        var entity = new LoanEntity
        {
            BookId = request.BookId,
            UserName = request.UserName
        };

        var result = await _loanDomain.CreateAsync(entity, ct);

        return result switch
        {
            "CREATED" => StatusCode(201),
            "BOOK_NOT_FOUND" => NotFound(new { message = "Book not found" }),
            "BOOK_ALREADY_LOANED" => Conflict(new { message = "Book already loaned" }),
            "INVALID_BOOK_ID" => BadRequest(new { message = "Invalid BookId" }),
            _ => StatusCode(500, new { message = "Unexpected error" })
        };
    }

    /// <summary>
    /// Listar préstamos
    /// </summary>
    [HttpGet("List")]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var loans = await _loanDomain.GetAllAsync(ct);

        var response = loans.Select(x => new LoanResponseDto
        {
            Id = x.Id,
            BookId = x.BookId,
            BookTitle = x.Book?.Title ?? "",
            AuthorName = x.Book?.Author != null
                ? $"{x.Book.Author.Name} {x.Book.Author.LastName}"
                : "",
            UserName = x.UserName,
            LoanDate = x.LoanDate,
            ReturnDate = x.ReturnDate,
            IsReturned = x.IsReturned
        });

        return Ok(response);
    }

    /// <summary>
    /// Obtener préstamo por Id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var entity = await _loanDomain.GetByIdAsync(id, ct);

        if (entity == null)
            return NotFound(new { message = "Loan not found" });

        var response = new LoanResponseDto
        {
            Id = entity.Id,
            BookId = entity.BookId,
            BookTitle = entity.Book?.Title ?? "",
            AuthorName = entity.Book?.Author != null
                ? $"{entity.Book.Author.Name} {entity.Book.Author.LastName}"
                : "",
            UserName = entity.UserName,
            LoanDate = entity.LoanDate,
            ReturnDate = entity.ReturnDate,
            IsReturned = entity.IsReturned
        };

        return Ok(response);
    }

    /// <summary>
    /// Devolver libro (marcar préstamo como retornado)
    /// </summary>
    [HttpPost("{id}/return")]
    public async Task<IActionResult> Return(int id, CancellationToken ct)
    {
        var result = await _loanDomain.ReturnAsync(id, ct);

        return result switch
        {
            "RETURNED" => Ok(new { message = "Book returned successfully" }),
            "NOT_FOUND" => NotFound(new { message = "Loan not found" }),
            "ALREADY_RETURNED" => BadRequest(new { message = "Loan already returned" }),
            _ => StatusCode(500, new { message = "Unexpected error" })
        };
    }
}