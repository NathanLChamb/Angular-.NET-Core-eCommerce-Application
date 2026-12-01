using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Orders.DTOs;
using eCommerce.Application.Features.Orders.Filters;
using eCommerce.Application.Features.Orders.Queries.GetAllOrders;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using FakeItEasy;

namespace eCommerce.Tests.Application.Orders
{
    public class GetAllOrdersQueryTests
    {
        private readonly IOrderQueries _queries;
        private readonly ICurrentUser _user;
        private readonly GetAllOrdersHandler _handler;

        public GetAllOrdersQueryTests()
        {
            _queries = A.Fake<IOrderQueries>();
            _user = A.Fake<ICurrentUser>();

            _handler = new GetAllOrdersHandler(
                _queries,
                _user);
        }

        [Fact]
        public async Task Handle_WhenOrdersExist_ReturnsOrders()
        {
            var ct = CancellationToken.None;

            const string userId = "user-1";

            IReadOnlyList<OrderResponse> expected =
            [
                new OrderResponse
                {
                    Id = 1,
                    OrderNumber = "ORD-001",
                    ShippingAddress = "123 Test Street",
                    Status = "Pending",
                    TotalPrice = 39.98m
                },
                new OrderResponse
                {
                    Id = 2,
                    OrderNumber = "ORD-002",
                    ShippingAddress = "456 Test Street",
                    Status = "Processing",
                    TotalPrice = 59.98m
                }
            ];

            A.CallTo(() => _user.UserId).Returns(userId);
            A.CallTo(() => _user.AnonymousId).Returns(null);

            A.CallTo(() => _queries.GetOrdersAsync(
                userId,
                null,
                ct))
                .Returns(expected);

            var query = new GetAllOrdersQuery(
                new OrderSearchFilter());

            var result = await _handler.Handle(query, ct);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);

            Assert.Equal("ORD-001", result[0].OrderNumber);
            Assert.Equal("Pending", result[0].Status);
            Assert.Equal(39.98m, result[0].TotalPrice);

            Assert.Equal("ORD-002", result[1].OrderNumber);
            Assert.Equal("Processing", result[1].Status);
            Assert.Equal(59.98m, result[1].TotalPrice);

            A.CallTo(() => _queries.GetOrdersAsync(
                userId,
                null,
                ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenNoOrdersExist_ReturnsEmptyCollection()
        {
            var ct = CancellationToken.None;

            const string userId = "user-1";

            A.CallTo(() => _user.UserId).Returns(userId);
            A.CallTo(() => _user.AnonymousId).Returns(null);

            A.CallTo(() => _queries.GetOrdersAsync(
                userId,
                null,
                ct))
                .Returns(Array.Empty<OrderResponse>());

            var query = new GetAllOrdersQuery(
                new OrderSearchFilter());

            var result = await _handler.Handle(query, ct);

            Assert.NotNull(result);
            Assert.Empty(result);

            A.CallTo(() => _queries.GetOrdersAsync(
                userId,
                null,
                ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenUserAndAnonymousIdAreMissing_ThrowsBusinessRuleException()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _user.UserId).Returns((string?)null);
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            var query = new GetAllOrdersQuery(
                new OrderSearchFilter());

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(query, ct));

            A.CallTo(() => _queries.GetOrdersAsync(
                A<string?>._,
                A<Guid?>._,
                A<CancellationToken>._))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WhenUserAndAnonymousIdAreBothPresent_ThrowsBusinessRuleException()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _user.UserId).Returns("user-1");
            A.CallTo(() => _user.AnonymousId).Returns(Guid.NewGuid());

            var query = new GetAllOrdersQuery(
                new OrderSearchFilter());

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(query, ct));

            A.CallTo(() => _queries.GetOrdersAsync(
                A<string?>._,
                A<Guid?>._,
                A<CancellationToken>._))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WhenAnonymousUser_ReturnsAnonymousOrders()
        {
            var ct = CancellationToken.None;

            var anonymousId = Guid.NewGuid();

            IReadOnlyList<OrderResponse> expected =
            [
                new OrderResponse
                {
                    Id = 3,
                    OrderNumber = "ORD-ANON",
                    ShippingAddress = "789 Test Street",
                    Status = "Pending",
                    TotalPrice = 29.99m
                }
            ];

            A.CallTo(() => _user.UserId).Returns((string?)null);
            A.CallTo(() => _user.AnonymousId).Returns(anonymousId);

            A.CallTo(() => _queries.GetOrdersAsync(
                null,
                anonymousId,
                ct))
                .Returns(expected);

            var query = new GetAllOrdersQuery(
                new OrderSearchFilter());

            var result = await _handler.Handle(query, ct);

            Assert.Single(result);
            Assert.Equal("ORD-ANON", result[0].OrderNumber);

            A.CallTo(() => _queries.GetOrdersAsync(
                null,
                anonymousId,
                ct))
                .MustHaveHappenedOnceExactly();
        }
    }
}
