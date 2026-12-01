using eCommerce.Application.Features.Categories.DTOs;
using eCommerce.Application.Shared;
using eCommerce.Domain.Categories;

namespace eCommerce.Application.Interfaces.Queries
{
    public interface ICategoryQueries
    {
        Task<PagedResult<CategoryResponse>> GetPagedAsync(PaginationParams pageParams, CancellationToken ct);
        Task<CategoryResponse?> GetByIdAsync(int id, CancellationToken ct);
        Task<IReadOnlyCollection<Category>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct);
        Task<bool> NameIsDuplicateAsync(string name, int? excludeCategoryId = null);
    }
}
