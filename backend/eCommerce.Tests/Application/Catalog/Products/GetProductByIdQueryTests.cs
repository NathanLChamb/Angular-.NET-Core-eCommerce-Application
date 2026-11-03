using eCommerce.Application.Features.Products.DTOs;
using eCommerce.Application.Features.Products.Queries.GetProductById;
using eCommerce.Application.Interfaces.Queries;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Products
{
    public class GetProductByIdQueryTests
    {
        private readonly IProductQueries _queries;
        private readonly GetProductByIdHandler _handler;

        public GetProductByIdQueryTests()
        {
            _queries = A.Fake<IProductQueries>();
            _handler = new GetProductByIdHandler(_queries);
        }

        [Fact]
        public async Task Handle_WhenProductExists_ReturnsProduct()
        {
            var expected = new ProductResponse
            {
                Id = 1,
                Name = "ProductName",
                Description = "Description"
            };

            A.CallTo(() => _queries.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .Returns(expected);

            var query = new GetProductByIdQuery(1);

            var result = await _handler.Handle(
                query,
                CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("ProductName", result.Name);
            Assert.Equal("Description", result.Description);

            A.CallTo(() => _queries.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        }
    }
}
