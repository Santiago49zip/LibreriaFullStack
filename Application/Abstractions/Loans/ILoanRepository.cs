using Application.Entities;

namespace Application.Abstractions.Loans;

public interface ILoanRepository
{
    Task AddAsync(LoanEntity loan, CancellationToken ct);
    Task<LoanEntity?> GetByIdAsync(int id, CancellationToken ct);
    Task<List<LoanEntity>> GetAllAsync(CancellationToken ct);
    Task UpdateAsync(LoanEntity loan, CancellationToken ct);
    Task<bool> ExistsActiveLoanByBookIdAsync(int bookId, CancellationToken ct);
}