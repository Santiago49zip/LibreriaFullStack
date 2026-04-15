using Application.Abstractions.Books;
using Application.Entities;
using Infrastructure.Persistences;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Books;

public class BookRepository(AppDbContext dbContext) : IBookRepository
{
    public async Task AddBookAsync(BookEntity book, CancellationToken ct)
    {
        await dbContext.Books.AddAsync(book, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task<BookEntity?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await dbContext.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id, ct);
    }

    public async Task UpdateBookAsync(BookEntity book, CancellationToken ct)
    {
        dbContext.Books.Update(book);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task DeleteBookAsync(BookEntity book, CancellationToken ct)
    {
        dbContext.Books.Remove(book);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task<List<BookEntity>> GetAllAsync(CancellationToken ct)
    {
        return await dbContext.Books
            .Include(b => b.Author) 
            .ToListAsync(ct);
    }
}