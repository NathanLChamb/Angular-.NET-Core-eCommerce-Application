using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Categories.DTOs;
using eCommerce.Application.Features.Categories.Queries.GetCategoryById;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Categories
{
    public class GetCategoryByIdQueryTests
    {
        private readonly ICategoryQueries _categories;
        private readonly GetCategoryByIdHandler _handler;
        public GetCategoryByIdQueryTests()
        {
            _categories = A.Fake<ICategoryQueries>();
            _handler = new GetCategoryByIdHandler(_categories);
        }

        [Fact]
        public async Task Handle_WhenCategoryExists_ReturnCategory()
        {
            var expected = new CategoryResponse
            {
                Id = 1,
                Name = "Electronics"
            };

            A.CallTo(() => _categories.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .Returns(expected);

            var query = new GetCategoryByIdQuery(1);

            var result = await _handler.Handle(
                query,
                CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(expected.Id, result.Id);
            Assert.Equal(expected.Name, result.Name);

            A.CallTo(() => _categories.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenCategoryDoesNotExist_ThrowsNotFoundException()
        {
            A.CallTo(() => _categories.GetByIdAsync(
                    999,
                    A<CancellationToken>._))
                .Returns((CategoryResponse?)null);

            var query = new GetCategoryByIdQuery(999);
            await Assert.ThrowsAsync<NotFoundException>(() =>
                _handler.Handle(query, CancellationToken.None));

            A.CallTo(() => _categories.GetByIdAsync(
                    999,
                    A<CancellationToken>._))
                .MustHaveHappenedOnceExactly();
        }
    }
}
