namespace Application.DTOs.Reports;

public class ReportSummaryDto
{
    public List<TopAuthorDto> TopAuthors { get; set; }
    public List<string> AuthorsWithoutBooks { get; set; }
    public double AveragePagesPerBook { get; set; }
    public List<AuthorBookCountDto> BooksPerAuthor { get; set; }
}

public class TopAuthorDto
{
    public string AuthorName { get; set; }
    public int TotalPages { get; set; }
}

public class AuthorBookCountDto
{
    public string AuthorName { get; set; }
    public int BookCount { get; set; }
}