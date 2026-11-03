using eCommerce.Application.Features.Options.DTOs;
using eCommerce.Application.Features.Options.Queries.GetOptionById;
using eCommerce.Application.Interfaces.Queries;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Options
{
    public class GetOptionByIdQueryTests
    {
        private readonly IOptionQueries _queries;
        private readonly GetOptionByIdHandler _handler;

        public GetOptionByIdQueryTests()
        {
            _queries = A.Fake<IOptionQueries>();
            _handler = new GetOptionByIdHandler(_queries);
        }

        [Fact]
        public async Task Handle_WhenOptionExists_ReturnOption()
        {
            var expected = new OptionResponse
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
                    },
                ]
            };

            A.CallTo(() => _queries.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .Returns(expected);

            var query = new GetOptionByIdQuery(1);
            
            var result = await _handler.Handle(
                query,
                CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(expected.Id, result.Id);
            Assert.Equal(expected.Name, result.Name);
            Assert.Equal(expected.OptionValues, result.OptionValues);

            A.CallTo(() => _queries.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        }
    }
}
