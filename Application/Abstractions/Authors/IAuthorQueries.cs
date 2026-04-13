using Application.Entities;
using Application.DTOs.Authors;

namespace Application.Abstractions.Authors;

public interface IAuthorQueries
{
    Task<List<AuthorEntity>> GetAuthorsAsync(GetAuthorsRequestDto request, CancellationToken ct);
}