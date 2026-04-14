namespace Application.Entities;

public class LoanEntity
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public BookEntity? Book { get; set; }

    public string UserName { get; set; } = default!;

    public DateTime LoanDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public bool IsReturned { get; set; } = false;
}