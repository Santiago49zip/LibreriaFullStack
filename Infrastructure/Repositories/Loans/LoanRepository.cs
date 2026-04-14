using Application.Abstractions.Loans;
using Application.Entities;
using Infrastructure.Persistences;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Loans;

public class LoanRepository(AppDbContext dbContext) : ILoanRepository
{
    public async Task AddAsync(LoanEntity loan, CancellationToken ct)
    {
        await dbContext.Loans.AddAsync(loan, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task<LoanEntity?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await dbContext.Loans
            .Include(x => x.Book)
            .ThenInclude(b => b.Author)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<List<LoanEntity>> GetAllAsync(CancellationToken ct)
    {
        return await dbContext.Loans
            .Include(x => x.Book)
            .ThenInclude(b => b.Author)
            .ToListAsync(ct);
    }

    public async Task UpdateAsync(LoanEntity loan, CancellationToken ct)
    {
        dbContext.Loans.Update(loan);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task<bool> ExistsActiveLoanByBookIdAsync(int bookId, CancellationToken ct)
    {
        return await dbContext.Loans
            .AnyAsync(x => x.BookId == bookId && !x.IsReturned, ct);
    }
}