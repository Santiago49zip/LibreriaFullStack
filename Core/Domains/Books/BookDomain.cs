using Application.Abstractions.Books;
using Application.Abstractions.Authors;
using Application.Entities;

namespace Core.Domains.Books;

public class BookDomain(
    IBookRepository bookRepository,
    IAuthorRepository authorRepository)
{
    private readonly IBookRepository _bookRepository = bookRepository;
    private readonly IAuthorRepository _authorRepository = authorRepository;

    public async Task<bool> CreateAsync(BookEntity book, CancellationToken ct)
    {
        var author = await _authorRepository.GetByIdAsync(book.AuthorId, ct);

        if (author == null)
            return false;

        await _bookRepository.AddBookAsync(book, ct);
        book.Author = author;
        return true;
    }

    public async Task<BookEntity?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _bookRepository.GetByIdAsync(id, ct);
    }

    public async Task<List<BookEntity>> GetAllAsync(CancellationToken ct)
    {
        return await _bookRepository.GetAllAsync(ct);
    }

    public async Task<bool> UpdateAsync(BookEntity book, CancellationToken ct)
    {
        var existing = await _bookRepository.GetByIdAsync(book.Id, ct);

        if (existing == null)
            return false;

        existing.Title = book.Title;
        existing.NumberOfPages = book.NumberOfPages;
        existing.AuthorId = book.AuthorId;

        await _bookRepository.UpdateBookAsync(existing, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var existing = await _bookRepository.GetByIdAsync(id, ct);

        if (existing == null)
            return false;

        await _bookRepository.DeleteBookAsync(existing, ct);
        return true;
    }
}