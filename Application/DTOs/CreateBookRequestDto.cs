namespace Application.DTOs.Books;
public class CreateBookRequestDto
{
    public string Title { get; set; }
    public int NumberOfPages { get; set; }
    public int AuthorId { get; set; }
}