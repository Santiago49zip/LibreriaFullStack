using Application.Abstractions.Authors;
using Application.Entities;
using Application.DTOs.Authors;

namespace Core.Domains.Authors;

public class AuthorListDomain(IAuthorRepository authorRepository, IAuthorQueries authorQueries)
{
    private readonly IAuthorRepository _authorRepository = authorRepository;
    private readonly IAuthorQueries _authorQueries = authorQueries;
    public async Task<List<AuthorEntity>> GetAuthorsAsync(GetAuthorsRequestDto request, CancellationToken ct)
    {
        return await _authorQueries.GetAuthorsAsync(request, ct);
    }

    public async Task<AuthorEntity?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _authorRepository.GetByIdAsync(id, ct);
    }

    public async Task<bool> UpdateAsync(AuthorEntity entity, CancellationToken ct)
    {
        var existing = await _authorRepository.GetByIdAsync(entity.Id, ct);

        if (existing == null)
            return false;

        existing.Name = entity.Name;
        existing.LastName = entity.LastName;
        existing.BirthDate = entity.BirthDate;
        existing.Country = entity.Country;
        existing.Biography = entity.Biography;

        await _authorRepository.UpdateAuthorAsync(existing, ct);

        return true;
    }

    public async Task<string> DeleteAsync(int id, CancellationToken ct)
    {
        var author = await _authorRepository.GetByIdAsync(id, ct);

        if (author == null)
            return "NOT_FOUND";

        // 🔥 VALIDACIÓN CLAVE
        if (author.Books != null && author.Books.Any())
            return "HAS_BOOKS";

        author.IsDeleted = true;

        await _authorRepository.DeleteAuthorAsync(author, ct);

        return "DELETED";
    }
}