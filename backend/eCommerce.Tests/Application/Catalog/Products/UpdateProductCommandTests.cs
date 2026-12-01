using eCommerce.Application.Features.Products.Commands.UpdateProduct;
using eCommerce.Application.Features.Products.DTOs;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Categories;
using eCommerce.Domain.Options;
using eCommerce.Domain.Products;
using eCommerce.Domain.Products.ProductValueObjects;
using eCommerce.Domain.Products.ProductVariants;
using eCommerce.Domain.Products.ProductVariants.ValueObjects;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Products
{
    public class UpdateProductCommandTests
    {
        private readonly IProductRepository _repository;
        private readonly ICategoryRepository _categories;
        private readonly IOptionRepository _options;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UpdateProductHandler _handler;

        public UpdateProductCommandTests()
        {
            _repository = A.Fake<IProductRepository>();
            _categories = A.Fake<ICategoryRepository>();
            _options = A.Fake<IOptionRepository>();
            _unitOfWork = A.Fake<IUnitOfWork>();

            _handler = new UpdateProductHandler(
                _repository,
                _options,
                _unitOfWork);
        }

        //[Fact]
        //public async Task Handle_WhenProductExists_UpdatesProduct()
        //{
        //    var product = new Product(1, new Name("ProductTest"));
        //    product.SetDescription(new Description("Test Description"));

        //    var category = new Category(1, "Apparel");
        //    var category2 = new Category(2, "Men's");

        //    var option = new Option(1, "Color");

        //    var red = new OptionValue(1, "Red");
        //    var green = new OptionValue(2, "Green");
        //    var blue = new OptionValue(3, "Blue");

        //    option.AddValue(red);
        //    option.AddValue(green);
        //    option.AddValue(blue);

        //    product.AddCategories([category]);
        //    product.AddOptions([option]);

        //    var existingVariants = new List<ProductVariant>
        //    {
        //        new(
        //            1,
        //            new Sku("OLD-RED"),
        //            new Price(9.99m),
        //            new StockQuantity(5),
        //            [red]),

        //        new(
        //            2,
        //            new Sku("OLD-GREEN"),
        //            new Price(9.99m),
        //            new StockQuantity(5),
        //            [green])
        //    };

        //    product.AddVariants(existingVariants);

        //    A.CallTo(() => _categories.GetByIdsAsync(
        //        A<List<int>>._,
        //        A<CancellationToken>._))
        //    .Returns(new List<Category> { category, category2 });

        //    A.CallTo(() => _options.GetByIdsAsync(
        //        A<List<int>>._,
        //        A<CancellationToken>._))
        //    .Returns(new List<Option> { option });

        //    A.CallTo(() => _repository.GetByIdAsync(
        //        1,
        //        A<CancellationToken>._))
        //    .Returns(product);

        //    var command = new UpdateProductCommand(
        //        1,
        //        "ProductNameChanged",
        //        "New Description",
        //        [1, 2],
        //        [1],
        //        [
        //            new UpdateProductVariantRequest
        //            {
        //                Id = 1,
        //                Sku = "Red-Product",
        //                Price = 19.99m,
        //                StockQuantity = 10,
        //                OptionValueIds = [1],
        //                Pictures = []
        //            },
        //            new UpdateProductVariantRequest
        //            {
        //                Id = 2,
        //                Sku = "Green-Product",
        //                Price = 24.99m,
        //                StockQuantity = 15,
        //                OptionValueIds = [2],
        //                Pictures = []
        //            },
        //            new UpdateProductVariantRequest
        //            {
        //                Sku = "Blue-Product",
        //                Price = 29.99m,
        //                StockQuantity = 20,
        //                OptionValueIds = [3],
        //                Pictures = []
        //            }
        //        ]);

        //    var ct = CancellationToken.None;

        //    await _handler.Handle(command, ct);

        //    Assert.Equal("ProductNameChanged", product.Name.Value);
        //    Assert.Equal("New Description", product.Description.Value);

        //    Assert.Equal(2, product.Categories.Count);
        //    Assert.Contains(product.Categories,
        //        c => c.Name == "Apparel");
        //    Assert.Contains(product.Categories,
        //        c => c.Name == "Men's");

        //    Assert.Single(product.Options);
        //    Assert.Equal("Color", product.Options.Single().Name);

        //    Assert.Equal(3, product.Variants.Count);

        //    var redVariant = product.Variants.Single(
        //        v => v.Sku.Value == "RED-PRODUCT");

        //    Assert.Equal(19.99m, redVariant.Price.Amount);
        //    Assert.Equal(10, redVariant.StockQuantity.Value);
        //    Assert.Equal("Red", redVariant.OptionValues.Single().Value);

        //    var greenVariant = product.Variants.Single(
        //        v => v.Sku.Value == "GREEN-PRODUCT");

        //    Assert.Equal(24.99m, greenVariant.Price.Amount);
        //    Assert.Equal(15, greenVariant.StockQuantity.Value);
        //    Assert.Equal("Green", greenVariant.OptionValues.Single().Value);

        //    var blueVariant = product.Variants.Single(
        //        v => v.Sku.Value == "BLUE-PRODUCT");

        //    Assert.Equal(29.99m, blueVariant.Price.Amount);
        //    Assert.Equal(20, blueVariant.StockQuantity.Value);
        //    Assert.Equal("Blue", blueVariant.OptionValues.Single().Value);

        //    A.CallTo(() => _repository.GetByIdAsync(1, ct))
        //        .MustHaveHappenedOnceExactly();

        //    A.CallTo(() => _categories.GetByIdsAsync(
        //        A<List<int>>._,
        //        ct))
        //        .MustHaveHappenedOnceExactly();

        //    A.CallTo(() => _options.GetByIdsAsync(
        //        A<List<int>>._,
        //        ct))
        //        .MustHaveHappenedOnceExactly();

        //    A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
        //        .MustHaveHappenedOnceExactly();
        //}
    }
}
