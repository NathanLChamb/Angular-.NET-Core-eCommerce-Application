using eCommerce.Application.Features.Categories.DTOs;
using eCommerce.Application.Features.Options.DTOs;
using eCommerce.Application.Features.Products.Commands.CreateProduct;
using eCommerce.Application.Features.Products.DTOs;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Categories;
using eCommerce.Domain.Options;
using eCommerce.Domain.Products;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Products
{
    public class CreateProductCommandTests
    {
        private readonly IProductRepository _repository;
        private readonly IProductQueries _queries;
        private readonly ICategoryRepository _categories;
        private readonly IOptionRepository _options;
        private readonly IUnitOfWork _unitOfWork;
        private readonly CreateProductHandler _handler;

        public CreateProductCommandTests()
        {
            _repository = A.Fake<IProductRepository>();
            _queries = A.Fake<IProductQueries>();
            _categories = A.Fake<ICategoryRepository>();
            _options = A.Fake<IOptionRepository>();
            _unitOfWork = A.Fake<IUnitOfWork>();

            _handler = new CreateProductHandler(
                _repository,
                _categories,
                _options,
                _queries,
                _unitOfWork);
        }

        //[Fact]
        //public async Task Handle_WithValidCommand_CreatesProduct()
        //{
        //    var category = new Category("Apparel");

        //    var option = new Option("Color");
        //    var red = new OptionValue(1, "Red");
        //    var blue = new OptionValue(2, "Blue");
        //    var green = new OptionValue(3, "Green");

        //    option.AddValue(red);
        //    option.AddValue(blue);
        //    option.AddValue(green);

        //    A.CallTo(() => _categories.GetByIdsAsync(
        //        A<List<int>>._,
        //        A<CancellationToken>._))
        //    .Returns(new List<Category> { category });

        //    A.CallTo(() => _options.GetByIdsAsync(
        //        A<List<int>>._,
        //        A<CancellationToken>._))
        //    .Returns(new List<Option> { option });

        //    var expectedResponse = new ProductResponse
        //    {
        //        Id = 1,
        //        Name = "Shirt",
        //        Description = "Simple Shirt",
        //        Categories =
        //        [
        //            new CategoryResponse
        //            {
        //                Id = 1,
        //                Name = "Apparel"
        //            }
        //        ],
        //        Options =
        //        [
        //            new OptionResponse
        //            {
        //                Id = 1,
        //                Name = "Color"
        //            }
        //        ],
        //        ProductVariants =
        //        [
        //            new ProductVariantResponse
        //            {
        //                Id = 1,
        //                Sku = "RED-SHIRT",
        //                Price = 0.99m,
        //                StockQuantity = 2,
        //                OptionValues =
        //                [
        //                    new OptionValueResponse
        //                    {
        //                        Id = 1,
        //                        Value = "Red"
        //                    }
        //                ],
        //                Pictures = []
        //            }
        //        ]
        //    };

        //    A.CallTo(() => _queries.GetByIdAsync(
        //        A<int>._,
        //        A<CancellationToken>._))
        //    .Returns(expectedResponse);

        //    Product? capturedProduct = null;

        //    A.CallTo(() => _repository.AddAsync(
        //        A<Product>._,
        //        A<CancellationToken>._))
        //        .Invokes((Product product, CancellationToken _) =>
        //        {
        //            capturedProduct = product;
        //        });

        //    var command = new CreateProductCommand(
        //        "Shirt",
        //        "Simple Shirt",
        //        [1],
        //        [1],
        //        [
        //            new CreateProductVariantRequest
        //            {
        //                Sku = "Red-Shirt",
        //                Price = 0.99m,
        //                StockQuantity = 2,
        //                OptionValueIds = [1],
        //                Pictures = []
        //            }
        //        ]);
        //    var ct = CancellationToken.None;

        //    var result = await _handler.Handle(command, ct);

        //    Assert.NotNull(result);
        //    Assert.Equal(expectedResponse.Id, result.Id);
        //    Assert.Equal("Shirt", result.Name);
        //    Assert.Equal("Simple Shirt", result.Description);

        //    Assert.Single(result.Categories);
        //    Assert.Equal("Apparel", result.Categories[0].Name);

        //    Assert.Single(result.Options);
        //    Assert.Equal("Color", result.Options[0].Name);

        //    Assert.Single(result.ProductVariants);

        //    var responseVariant = result.ProductVariants.Single();

        //    Assert.Equal("RED-SHIRT", responseVariant.Sku);
        //    Assert.Equal(0.99m, responseVariant.Price);
        //    Assert.Equal(2, responseVariant.StockQuantity);

        //    Assert.NotNull(capturedProduct);

        //    Assert.Equal("Shirt", capturedProduct.Name.Value);
        //    Assert.Equal("Simple Shirt", capturedProduct.Description.Value);

        //    Assert.Single(capturedProduct.Categories);
        //    Assert.Equal("Apparel", capturedProduct.Categories.Single().Name);

        //    Assert.Single(capturedProduct.Options);
        //    Assert.Equal("Color", capturedProduct.Options.Single().Name);

        //    Assert.Single(capturedProduct.Variants);

        //    var variant = capturedProduct.Variants.Single();

        //    Assert.Equal("RED-SHIRT", variant.Sku.Value);
        //    Assert.Equal(0.99m, variant.Price.Amount);
        //    Assert.Equal(2, variant.StockQuantity.Value);

        //    Assert.Single(variant.OptionValues);
        //    Assert.Equal("Red", variant.OptionValues.Single().Value);

        //    A.CallTo(() => _repository.AddAsync(
        //        A<Product>._,
        //        ct))
        //        .MustHaveHappenedOnceExactly();

        //    A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
        //        .MustHaveHappenedOnceExactly();

        //    A.CallTo(() => _queries.GetByIdAsync(
        //        A<int>._,
        //        ct))
        //        .MustHaveHappenedOnceExactly();
        //}
    }
}
