namespace Application.DTOs.Loans;

public class CreateLoanRequestDto
{
    public int BookId { get; set; }
    public string UserName { get; set; } = default!;
}