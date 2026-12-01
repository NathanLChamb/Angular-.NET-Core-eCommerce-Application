using eCommerce.Application.Features.Options.DTOs;
using eCommerce.Application.Shared;
using eCommerce.Domain.Options;

namespace eCommerce.Application.Interfaces.Queries
{
    public interface IOptionQueries
    {
        Task<PagedResult<OptionResponse>> GetPagedAsync(PaginationParams pageParams, CancellationToken ct);
        Task<OptionResponse?> GetByIdAsync(int id, CancellationToken ct);
        Task<IReadOnlyCollection<Option>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct);
        Task<bool> NameIsDuplicateAsync(string name, int? excludeOptionId = null);
    }
}
