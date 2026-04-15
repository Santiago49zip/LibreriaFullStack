namespace Application.DTOs.Books;
public class CreateBookRequestDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int NumberOfPages { get; set; }
    public int AuthorId { get; set; }
}