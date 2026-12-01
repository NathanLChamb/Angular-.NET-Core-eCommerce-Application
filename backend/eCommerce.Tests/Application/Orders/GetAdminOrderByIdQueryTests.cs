using eCommerce.Application.Features.Orders.DTOs;
using eCommerce.Application.Features.Orders.Queries.GetAdminOrderById;
using eCommerce.Application.Interfaces.Queries;
using FakeItEasy;

namespace eCommerce.Tests.Application.Orders
{
    public class GetAdminOrderByIdQueryTests
    {
        private readonly IOrderQueries _queries;
        private readonly GetAdminOrderByIdHandler _handler;

        public GetAdminOrderByIdQueryTests()
        {
            _queries = A.Fake<IOrderQueries>();
            _handler = new GetAdminOrderByIdHandler(_queries);
        }

        [Fact]
        public async Task Handle_WhenOrderExists_ReturnsOrder()
        {
            var ct = CancellationToken.None;

            var expected = A.Fake<AdminOrderResponse>();

            A.CallTo(() => _queries.AdminGetByIdAsync(
                1,
                ct))
                .Returns(expected);

            var query = new GetAdminOrderByIdQuery(1);

            var result = await _handler.Handle(query, ct);

            Assert.NotNull(result);
            Assert.Same(expected, result);

            A.CallTo(() => _queries.AdminGetByIdAsync(
                1,
                ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenOrderDoesNotExist_ReturnsNull()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _queries.AdminGetByIdAsync(
                1,
                ct))
                .Returns((AdminOrderResponse?)null);

            var query = new GetAdminOrderByIdQuery(1);

            var result = await _handler.Handle(query, ct);

            Assert.Null(result);

            A.CallTo(() => _queries.AdminGetByIdAsync(
                1,
                ct))
                .MustHaveHappenedOnceExactly();
        }
    }
}
