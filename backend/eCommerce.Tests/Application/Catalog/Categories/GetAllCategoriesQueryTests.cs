using eCommerce.Application.Features.Categories.DTOs;
using eCommerce.Application.Features.Categories.Queries.GetAllCategories;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Shared;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Categories
{
    public class GetAllCategoriesQueryTests
    {
        private readonly ICategoryQueries _categories;
        private readonly GetAllCategoriesHandler _handler;

        public GetAllCategoriesQueryTests()
        {
            _categories = A.Fake<ICategoryQueries>();
            _handler = new GetAllCategoriesHandler(_categories);
        }

        [Fact]
        public async Task Handle_ValidCategoryList_ReturnsCategories()
        {
            var expected = new PagedResult<CategoryResponse>
            {
                Items =
                [
                    new CategoryResponse
                    {
                        Id = 1,
                        Name = "Electronics"
                    },
                    new CategoryResponse
                    {
                        Id = 2,
                        Name = "Books"
                    }
                ],
                TotalCount = 2,
                PageNumber = 1,
                PageSize = 10
            };

            var query = new GetAllCategoriesQuery(
                new PaginationParams
                {
                    PageNumber = 1,
                    PageSize = 10
                });

            A.CallTo(() => _categories.GetPagedAsync(
                query.pageParams,
                A<CancellationToken>._))
            .Returns(expected);

            var result = await _handler.Handle(
                query,
                CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count);
            Assert.Equal("Electronics", result.Items[0].Name);
            Assert.Equal("Books", result.Items[1].Name);

            A.CallTo(() => _categories.GetPagedAsync(
                    query.pageParams,
                    A<CancellationToken>._))
                .MustHaveHappenedOnceExactly();
        }
    }
}
