using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Categories.DTOs;
using eCommerce.Application.Interfaces.Queries;
using MediatR;

namespace eCommerce.Application.Features.Categories.Queries.GetCategoryById
{
    public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, CategoryResponse>
    {
        private readonly ICategoryQueries _categories;
        public GetCategoryByIdHandler(ICategoryQueries categories)
        {
            _categories = categories;
        }

        public async Task<CategoryResponse> Handle(GetCategoryByIdQuery request, CancellationToken ct)
        {
            var category = await _categories.GetByIdAsync(request.Id, ct);
            if (category == null) throw new NotFoundException("Category not found from provided ID");

            return category;
        }
    }
}
