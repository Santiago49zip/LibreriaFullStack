namespace Application.DTOs.Authors;

public class GetAuthorsRequestDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public string? Name { get; set; }
    public string? Country { get; set; }

    public string? SortBy { get; set; } = "Name"; // Name, LastName
    public string? SortDirection { get; set; } = "asc"; // asc / desc
}