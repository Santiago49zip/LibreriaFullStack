namespace Application.DTOs.Reports;

public class ReportsSummaryDto
{
    public List<TopAuthorDto> TopAuthors { get; set; } = new();
    public List<AuthorWithoutBooksDto> AuthorsWithoutBooks { get; set; } = new();
    public double AveragePagesPerBook { get; set; }
    public List<BooksPerAuthorDto> BooksPerAuthor { get; set; } = new();
}

public class TopAuthorDto
{
    public string AuthorName { get; set; } = "";
    public int TotalPages { get; set; }
}

public class AuthorWithoutBooksDto
{
    public string AuthorName { get; set; } = "";
}

public class BooksPerAuthorDto
{
    public string AuthorName { get; set; } = "";
    public int TotalBooks { get; set; }
}