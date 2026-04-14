using Dapper;
using Infrastructure.Persistences;
using Application.DTOs.Reports;

namespace Infrastructure.Queries.Reports;

public class ReportQueries(UnitOfWork unitOfWork)
{
    public async Task<ReportsSummaryDto> GetSummaryAsync()
    {
        //TOP AUTORES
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

        //AUTORES SIN LIBROS
        var authorsWithoutBooks = await unitOfWork.Connection
            .QueryAsync<AuthorWithoutBooksDto>(@"
            SELECT 
                (a.Name + ' ' + a.LastName) AS AuthorName
            FROM Author a
            LEFT JOIN Books b ON a.Id = b.AuthorId
            WHERE b.Id IS NULL AND a.IsDeleted = 0
        ");

        //PROMEDIO PÁGINAS
        var avgPages = await unitOfWork.Connection.ExecuteScalarAsync<double>(@"
            SELECT AVG(CAST(NumberOfPages AS FLOAT)) 
            FROM Books
        ");

        //LIBROS POR AUTOR
        var booksPerAuthor = await unitOfWork.Connection.QueryAsync<BooksPerAuthorDto>(@"
            SELECT 
                (a.Name + ' ' + a.LastName) AS AuthorName,
                COUNT(b.Id) AS TotalBooks
            FROM Author a
            LEFT JOIN Books b ON a.Id = b.AuthorId
            WHERE a.IsDeleted = 0
            GROUP BY a.Name, a.LastName
            ORDER BY TotalBooks DESC
        ");

        return new ReportsSummaryDto
        {
            TopAuthors = topAuthors.ToList(),
            AuthorsWithoutBooks = authorsWithoutBooks.ToList(),
            AveragePagesPerBook = avgPages,
            BooksPerAuthor = booksPerAuthor.ToList()
        };
    }
}