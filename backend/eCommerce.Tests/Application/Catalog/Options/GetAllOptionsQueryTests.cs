using eCommerce.Application.Features.Options.DTOs;
using eCommerce.Application.Features.Options.Queries.GetAllOptions;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Shared;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Options
{
    public class GetAllOptionsQueryTests
    {
        private readonly IOptionQueries _queries;
        private readonly GetAllOptionsHandler _handler;

        public GetAllOptionsQueryTests()
        {
            _queries = A.Fake<IOptionQueries>();
            _handler = new GetAllOptionsHandler(_queries);
        }

        [Fact]
        public async Task Handle_WhenOptionsExist_ReturnsOptions()
        {
            var expected = new PagedResult<OptionResponse>
            {
                Items =
                [
                    new OptionResponse
                    {
                        Id = 1,
                        Name = "Color",
                        OptionValues = 
                        [
                            new OptionValueResponse 
                            { 
                                Id = 1,
                                Value = "Red" 
                            },
                            new OptionValueResponse 
                            {
                                Id = 2,
                                Value = "Green" 
                            },
                            new OptionValueResponse 
                            {
                                Id = 3,
                                Value = "Blue" 
                            }
                        ]
                    },
                    new OptionResponse
                    {
                        Id = 2,
                        Name = "Size",
                        OptionValues = 
                        [
                            new OptionValueResponse 
                            {
                                Id = 4,
                                Value = "Small" 
                            },
                            new OptionValueResponse 
                            {
                                Id = 5,
                                Value = "Medium" 
                            },
                            new OptionValueResponse 
                            {
                                Id = 6,
                                Value = "Large" 
                            }
                        ]
                    }
                ],
                TotalCount = 2,
                PageNumber = 1,
                PageSize = 10
            };

            var query = new GetAllOptionsQuery(
                new PaginationParams
                {
                    PageNumber = 1,
                    PageSize = 10
                });

            A.CallTo(() => _queries.GetPagedAsync(
                query.pageParams,
                A<CancellationToken>._))
            .Returns(expected);

            var result = await _handler.Handle(
                query,
                CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count);

            Assert.Equal(1, result.Items[0].Id);
            Assert.Equal("Color", result.Items[0].Name);

            Assert.Equal(1, result.Items[0].OptionValues[0].Id);
            Assert.Equal("Red", result.Items[0].OptionValues[0].Value);

            Assert.Equal(2, result.Items[0].OptionValues[1].Id);
            Assert.Equal("Green", result.Items[0].OptionValues[1].Value);

            Assert.Equal(3, result.Items[0].OptionValues[2].Id);
            Assert.Equal("Blue", result.Items[0].OptionValues[2].Value);

            Assert.Equal(2, result.Items[1].Id);
            Assert.Equal("Size", result.Items[1].Name);

            Assert.Equal(4, result.Items[1].OptionValues[0].Id);
            Assert.Equal("Small", result.Items[1].OptionValues[0].Value);

            Assert.Equal(5, result.Items[1].OptionValues[1].Id);
            Assert.Equal("Medium", result.Items[1].OptionValues[1].Value);

            Assert.Equal(6, result.Items[1].OptionValues[2].Id);
            Assert.Equal("Large", result.Items[1].OptionValues[2].Value);

            A.CallTo(() => _queries.GetPagedAsync(
                query.pageParams,
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        }
    }
}
