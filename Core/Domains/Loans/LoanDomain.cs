using Application.Abstractions.Loans;
using Application.Abstractions.Books;
using Application.Entities;

namespace Core.Domains.Loans;

public class LoanDomain(
    ILoanRepository loanRepository,
    IBookRepository bookRepository)
{
    private readonly ILoanRepository _loanRepository = loanRepository;
    private readonly IBookRepository _bookRepository = bookRepository;

    public async Task<string> CreateAsync(LoanEntity loan, CancellationToken ct)
    {
        if (loan.BookId <= 0)
            return "INVALID_BOOK_ID";

        var book = await _bookRepository.GetByIdAsync(loan.BookId, ct);

        if (book == null)
            return "BOOK_NOT_FOUND";

        var isAlreadyLoaned = await _loanRepository
            .ExistsActiveLoanByBookIdAsync(loan.BookId, ct);

        if (isAlreadyLoaned)
            return "BOOK_ALREADY_LOANED";

        loan.LoanDate = DateTime.UtcNow;

        await _loanRepository.AddAsync(loan, ct);

        return "CREATED";
    }

    public async Task<string> ReturnAsync(int id, CancellationToken ct)
    {
        var loan = await _loanRepository.GetByIdAsync(id, ct);

        if (loan == null)
            return "NOT_FOUND";

        if (loan.IsReturned)
            return "ALREADY_RETURNED";

        loan.IsReturned = true;
        loan.ReturnDate = DateTime.UtcNow;

        await _loanRepository.UpdateAsync(loan, ct);

        return "RETURNED";
    }

    public async Task<List<LoanEntity>> GetAllAsync(CancellationToken ct)
    {
        return await _loanRepository.GetAllAsync(ct);
    }

    public async Task<LoanEntity?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _loanRepository.GetByIdAsync(id, ct);
    }
}