using eCommerce.Application.Exceptions;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Products.ProductValueObjects;
using eCommerce.Domain.Products.ProductVariants;
using eCommerce.Domain.Products.ProductVariants.ValueObjects;
using eCommerce.Domain.Products.Services;
using MediatR;

namespace eCommerce.Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductHandler(
        IProductRepository products,
        IOptionRepository options,
        IUnitOfWork unitOfWork) 
        : IRequestHandler<UpdateProductCommand>
    {
        private readonly IProductRepository _products = products;
        private readonly IOptionRepository _options = options;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(
            UpdateProductCommand request, 
            CancellationToken ct)
        {
            var product = await _products.GetByIdAsync(request.Id, ct)
                ?? throw new NotFoundException(
                    "Product for update not found from provided ID");

            product.Rename(new Name(request.Name));
            product.SetDescription(new Description(request.Description));

            product.UpdateCategories(request.CategoryIds);

            var options = await _options.GetByIdsAsync(
                request.OptionIds,
                ct);

            var variants = request.ProductVariants.Select(v =>
                new ProductVariant(
                    new Sku(v.Sku),
                    new Price(v.Price),
                    new StockQuantity(v.StockQuantity),
                    v.OptionValueIds,
                    v.Pictures.Select(p =>
                        new Picture(p.Role, p.Location)).ToList()
                )).ToList();

            VariantOptionValidationService.ValidateAllVariantOptions(
                product,
                variants,
                options);

            product.UpdateOptions(request.OptionIds);
            product.UpdateVariants(variants);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
