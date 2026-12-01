using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Products.DTOs;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Products;
using eCommerce.Domain.Products.ProductValueObjects;
using eCommerce.Domain.Products.ProductVariants;
using eCommerce.Domain.Products.ProductVariants.ValueObjects;
using eCommerce.Domain.Products.Services;
using MediatR;

namespace eCommerce.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductHandler(
        IProductRepository products,
        ICategoryRepository categories, 
        IOptionRepository options,
        IProductQueries queries, 
        IUnitOfWork unitOfWork) 
        : IRequestHandler<CreateProductCommand, ProductResponse>
    {
        private readonly IProductRepository _products = products;
        private readonly ICategoryRepository _categories = categories;
        private readonly IOptionRepository _options = options;
        private readonly IProductQueries _queries = queries;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<ProductResponse> Handle(CreateProductCommand request, CancellationToken ct)
        {
            var options = await _options.GetByIdsAsync(
                request.OptionIds,
                ct);

            var categories = await _categories.GetByIdsAsync(
                request.CategoryIds,
                ct);

            if (options.Count != request.OptionIds.Distinct().Count())
                throw new InvalidOperationException("One or more options do not exist.");

            if (categories.Count != request.CategoryIds.Distinct().Count())
                throw new InvalidOperationException("One or more categories do not exist.");

            var product = new Product(new Name(request.Name));

            product.SetDescription(new Description(request.Description));

            product.AddCategories(request.CategoryIds);
            product.AddOptions(request.OptionIds);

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

            product.AddVariants(variants);

            await _products.AddAsync(product, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return await _queries.GetByIdAsync(product.Id, ct) ?? throw new NotFoundException(
                "Product could not be retrieved after saving");
        }
    }
}
