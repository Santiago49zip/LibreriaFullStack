namespace Application.DTOs.Authors;

public class AuthorResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Country { get; set; }
    public string? Biography { get; set; }
}