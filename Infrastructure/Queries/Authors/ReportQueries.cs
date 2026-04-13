using Dapper;
using Infrastructure.Persistences;
using Application.DTOs.Reports;

public class ReportQueries(UnitOfWork unitOfWork)
{
    public async Task<ReportSummaryDto> GetSummaryAsync()
    {
        // 🔥 1. TOP AUTORES
        var topAuthors = await unitOfWork.Connection.QueryAsync<TopAuthorDto>(@"
            SELECT TOP 5 
                (a.Name + ' ' + a.LastName) AS AuthorName,
                SUM(b.NumberOfPages) AS TotalPages
            FROM Author a
            INNER JOIN Books b ON a.Id = b.AuthorId
            WHERE a.IsDeleted = 0
            GROUP BY a.Name, a.LastName
            ORDER BY TotalPages DESC
        ");

        // 🔥 2. AUTORES SIN LIBROS
        var authorsWithoutBooks = await unitOfWork.Connection.QueryAsync<string>(@"
            SELECT (a.Name + ' ' + a.LastName)
            FROM Author a
            LEFT JOIN Books b ON a.Id = b.AuthorId
            WHERE b.Id IS NULL AND a.IsDeleted = 0
        ");

        // 🔥 3. PROMEDIO PÁGINAS
        var avgPages = await unitOfWork.Connection.ExecuteScalarAsync<double>(@"
            SELECT AVG(CAST(NumberOfPages AS FLOAT)) FROM Books
        ");

        // 🔥 4. LIBROS POR AUTOR
        var booksPerAuthor = await unitOfWork.Connection.QueryAsync<AuthorBookCountDto>(@"
            SELECT 
                (a.Name + ' ' + a.LastName) AS AuthorName,
                COUNT(b.Id) AS BookCount
            FROM Author a
            LEFT JOIN Books b ON a.Id = b.AuthorId
            WHERE a.IsDeleted = 0
            GROUP BY a.Name, a.LastName
            ORDER BY BookCount DESC
        ");

        return new ReportSummaryDto
        {
            TopAuthors = topAuthors.ToList(),
            AuthorsWithoutBooks = authorsWithoutBooks.ToList(),
            AveragePagesPerBook = avgPages,
            BooksPerAuthor = booksPerAuthor.ToList()
        };
    }
}