using eCommerce.Application.Features.Products.DTOs;
using eCommerce.Application.Features.Products.Filters;
using eCommerce.Application.Features.Products.Queries.GetAllProducts;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Shared;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Products
{
    public class GetAllProductsQueryTests
    {
        private readonly IProductQueries _queries;
        private readonly GetAllProductsHandler _handler;

        public GetAllProductsQueryTests()
        {
            _queries = A.Fake<IProductQueries>();
            _handler = new GetAllProductsHandler(_queries);
        }

        [Fact]
        public async Task Handle_WhenProductsExist_ReturnProducts()
        {
            var expected = new PagedResult<ProductResponse>
            {
                Items =
                [
                    new ProductResponse
                    {
                        Id = 1,
                        Name = "ProductOne",
                        Description = "Test Description"
                    },
                    new ProductResponse
                    {
                        Id = 2,
                        Name = "ProductTwo",
                        Description = "Test Description 2"
                    }
                ],
                TotalCount = 2,
                PageNumber = 1,
                PageSize = 10
            };

            var query = new GetAllProductsQuery(
                new ProductSearchFilter
                {
                    PageNumber = 1,
                    PageSize = 10
                });

            A.CallTo(() => _queries.GetPagedAsync(
                query.Filter,
                A<CancellationToken>._))
            .Returns(expected);

            var result = await _handler.Handle(
                query, 
                CancellationToken.None);

            Assert.NotNull(result);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count);
            Assert.Equal(1, result.PageNumber);
            Assert.Equal(10, result.PageSize);

            Assert.Equal("ProductOne", result.Items[0].Name);
            Assert.Equal("Test Description", result.Items[0].Description);

            Assert.Equal("ProductTwo", result.Items[1].Name);
            Assert.Equal("Test Description 2", result.Items[1].Description);

            A.CallTo(() => _queries.GetPagedAsync(
                query.Filter,
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        }
    }
}
