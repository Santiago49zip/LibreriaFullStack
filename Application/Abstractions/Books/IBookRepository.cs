using Application.Entities;

namespace Application.Abstractions.Books;

public interface IBookRepository
{
    Task AddBookAsync(BookEntity book, CancellationToken ct);
    Task<BookEntity?> GetByIdAsync(int id, CancellationToken ct);
    Task UpdateBookAsync(BookEntity book, CancellationToken ct);
    Task DeleteBookAsync(BookEntity book, CancellationToken ct);
    Task<List<BookEntity>> GetAllAsync(CancellationToken ct);
}