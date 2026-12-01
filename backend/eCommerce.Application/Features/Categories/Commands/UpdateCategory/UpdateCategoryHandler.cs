using eCommerce.Application.Exceptions;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using MediatR;

namespace eCommerce.Application.Features.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryHandler(
        ICategoryRepository categories, 
        ICategoryQueries queries,
        IUnitOfWork unitOfWork) 
        : IRequestHandler<UpdateCategoryCommand>
    {
        private readonly ICategoryRepository _categories = categories;
        private readonly ICategoryQueries _queries = queries;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(UpdateCategoryCommand request, CancellationToken ct)
        {
            var category = await _categories.GetByIdAsync(request.Id, ct)
                ?? throw new NotFoundException(
                    "Category for update not found from provided ID");

            if (await _queries.NameIsDuplicateAsync(request.Name, request.Id))
                throw new InvalidOperationException(
                    "A category with this name already exists.");

            category.Rename(request.Name);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
