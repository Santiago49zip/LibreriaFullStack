using Application.Abstractions.Reports;
using Application.DTOs.Reports;
using Dapper;
using System.Data;

namespace Infrastructure.Repositories.Reports;

public class ReportsRepository(IDbConnection dbConnection) : IReportsRepository
{
    public async Task<ReportsSummaryDto> GetSummaryAsync()
    {
        var result = new ReportsSummaryDto();

        //Top 5 autores por páginas
        var topAuthorsQuery = @"
            SELECT TOP 5 
                CONCAT(a.Name, ' ', a.LastName) AS AuthorName,
                SUM(b.NumberOfPages) AS TotalPages
            FROM Author a
            INNER JOIN Books b ON b.AuthorId = a.Id
            WHERE a.IsDeleted = 0
            GROUP BY a.Name, a.LastName
            ORDER BY TotalPages DESC
        ";

        var topAuthors = await dbConnection.QueryAsync<TopAuthorDto>(topAuthorsQuery);

        //Autores sin libros
        var authorsWithoutBooksQuery = @"
            SELECT 
                CONCAT(a.Name, ' ', a.LastName) AS AuthorName
            FROM Author a
            LEFT JOIN Books b ON b.AuthorId = a.Id
            WHERE b.Id IS NULL AND a.IsDeleted = 0
        ";

        var authorsWithoutBooks = await dbConnection.QueryAsync<AuthorWithoutBooksDto>(authorsWithoutBooksQuery);

        // Promedio páginas
        var avgPagesQuery = @"
            SELECT AVG(CAST(NumberOfPages AS FLOAT))
            FROM Books
        ";

        var avgPages = await dbConnection.ExecuteScalarAsync<double>(avgPagesQuery);

        //Total libros por autor
        var booksPerAuthorQuery = @"
            SELECT 
                CONCAT(a.Name, ' ', a.LastName) AS AuthorName,
                COUNT(b.Id) AS TotalBooks
            FROM Author a
            LEFT JOIN Books b ON b.AuthorId = a.Id
            WHERE a.IsDeleted = 0
            GROUP BY a.Name, a.LastName
            ORDER BY TotalBooks DESC
        ";

        var booksPerAuthor = await dbConnection.QueryAsync<BooksPerAuthorDto>(booksPerAuthorQuery);

        result.TopAuthors = topAuthors.ToList();
        result.AuthorsWithoutBooks = authorsWithoutBooks.ToList();
        result.AveragePagesPerBook = avgPages;
        result.BooksPerAuthor = booksPerAuthor.ToList();

        return result;
    }
}