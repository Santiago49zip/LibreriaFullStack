using Application.Abstractions.Authors;
using Application.Entities;
using Dapper;
using Infrastructure.Persistences;
using Application.DTOs.Authors;

namespace Infrastructure.Queries.Authors;

public class AuthorQueries(UnitOfWork unitOfWork) : IAuthorQueries
{
    public async Task<List<AuthorEntity>> GetAuthorsAsync(GetAuthorsRequestDto request, CancellationToken ct)
    {
        var sql = @"SELECT * FROM Author WHERE IsDeleted = 0";

        var parameters = new DynamicParameters();

        // 🔍 FILTROS
        if (!string.IsNullOrEmpty(request.Name))
        {
            sql += " AND Name LIKE @Name";
            parameters.Add("Name", $"%{request.Name}%");
        }

        if (!string.IsNullOrEmpty(request.Country))
        {
            sql += " AND Country LIKE @Country";
            parameters.Add("Country", $"%{request.Country}%");
        }

        // 🔄 SORTING
        var sortBy = request.SortBy ?? "Name";
        var sortDirection = request.SortDirection?.ToLower() == "desc" ? "DESC" : "ASC";

        sql += $" ORDER BY {sortBy} {sortDirection}";

        // 📄 PAGINACIÓN
        sql += " OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        parameters.Add("Offset", (request.Page - 1) * request.PageSize);
        parameters.Add("PageSize", request.PageSize);

        var result = await unitOfWork.Connection.QueryAsync<AuthorEntity>(sql, parameters);

        return result.ToList();
    }
}