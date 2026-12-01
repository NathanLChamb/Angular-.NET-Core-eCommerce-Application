using eCommerce.Application.Features.Categories.DTOs;
using eCommerce.Application.Features.Categories.Mappings;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Categories;
using MediatR;

namespace eCommerce.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryHandler(
        ICategoryRepository categories, 
        ICategoryQueries queries, 
        IUnitOfWork unitOfWork) 
        : IRequestHandler<CreateCategoryCommand, CategoryResponse>
    {
        private readonly ICategoryRepository _categories = categories;
        private readonly ICategoryQueries _queries = queries;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<CategoryResponse> Handle(CreateCategoryCommand request, CancellationToken ct)
        {
            if (await _queries.NameIsDuplicateAsync(request.Name))
                throw new InvalidOperationException(
                    "A category with this name already exists");

            var category = new Category(request.Name);

            await _categories.AddAsync(category, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return CategoryProjection.MapToResponse(category);
        }
    }
}
