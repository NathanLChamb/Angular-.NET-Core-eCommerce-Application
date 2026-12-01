using eCommerce.Application.Exceptions;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Repositories;
using MediatR;

namespace eCommerce.Application.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryHandler(
        ICategoryRepository categories, 
        IUnitOfWork unitOfWork) 
        : IRequestHandler<DeleteCategoryCommand>
    {
        private readonly ICategoryRepository _categories = categories;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(DeleteCategoryCommand request, CancellationToken ct)
        {
            var category = await _categories.GetByIdAsync(request.Id, ct)
                ?? throw new NotFoundException(
                    "Category for deletion not found from provided ID");

            _categories.Remove(category);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
