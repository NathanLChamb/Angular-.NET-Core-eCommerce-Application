using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Orders.DTOs;
using eCommerce.Application.Features.Orders.Queries.GetOrderById;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using FakeItEasy;

namespace eCommerce.Tests.Application.Orders
{
    public class GetOrderByIdQueryTests
    {
        private readonly IOrderQueries _queries;
        private readonly ICurrentUser _user;
        private readonly GetOrderByIdHandler _handler;

        public GetOrderByIdQueryTests()
        {
            _queries = A.Fake<IOrderQueries>();
            _user = A.Fake<ICurrentUser>();

            _handler = new GetOrderByIdHandler(
                _queries,
                _user);
        }

        [Fact]
        public async Task Handle_WhenOrderExists_ReturnsOrder()
        {
            var ct = CancellationToken.None;

            const string userId = "user-1";

            var expected = new OrderResponse
            {
                Id = 1,
                OrderNumber = "ORD-TEST",
                ShippingAddress = "123 Test Street",
                Status = "Pending",
                TotalPrice = 39.98m
            };

            A.CallTo(() => _user.UserId).Returns(userId);
            A.CallTo(() => _user.AnonymousId).Returns(null);

            A.CallTo(() => _queries.GetByIdAsync(
                1,
                userId,
                null,
                ct))
                .Returns(expected);

            var query = new GetOrderByIdQuery(1, userId);

            var result = await _handler.Handle(query, ct);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("ORD-TEST", result.OrderNumber);
            Assert.Equal("123 Test Street", result.ShippingAddress);
            Assert.Equal("Pending", result.Status);
            Assert.Equal(39.98m, result.TotalPrice);

            A.CallTo(() => _queries.GetByIdAsync(
                1,
                userId,
                null,
                ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenOrderDoesNotExist_ReturnsNull()
        {
            var ct = CancellationToken.None;

            const string userId = "user-1";

            A.CallTo(() => _user.UserId).Returns(userId);
            A.CallTo(() => _user.AnonymousId).Returns(null);

            A.CallTo(() => _queries.GetByIdAsync(
                1,
                userId,
                null,
                ct))
                .Returns((OrderResponse?)null);

            var query = new GetOrderByIdQuery(1, userId);

            var result = await _handler.Handle(query, ct);

            Assert.Null(result);

            A.CallTo(() => _queries.GetByIdAsync(
                1,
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

            var query = new GetOrderByIdQuery(1, "user-1");

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(query, ct));

            A.CallTo(() => _queries.GetByIdAsync(
                A<int>._,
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

            var query = new GetOrderByIdQuery(1, "user-1");

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(query, ct));

            A.CallTo(() => _queries.GetByIdAsync(
                A<int>._,
                A<string?>._,
                A<Guid?>._,
                A<CancellationToken>._))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WhenAnonymousUser_ReturnsAnonymousOrder()
        {
            var ct = CancellationToken.None;

            var anonymousId = Guid.NewGuid();

            var expected = new OrderResponse
            {
                Id = 2,
                OrderNumber = "ORD-ANON",
                ShippingAddress = "456 Anonymous Street",
                Status = "Pending",
                TotalPrice = 19.99m
            };

            A.CallTo(() => _user.UserId).Returns((string?)null);
            A.CallTo(() => _user.AnonymousId).Returns(anonymousId);

            A.CallTo(() => _queries.GetByIdAsync(
                2,
                null,
                anonymousId,
                ct))
                .Returns(expected);

            var query = new GetOrderByIdQuery(2, "unused-user-id");

            var result = await _handler.Handle(query, ct);

            Assert.NotNull(result);
            Assert.Equal("ORD-ANON", result.OrderNumber);

            A.CallTo(() => _queries.GetByIdAsync(
                2,
                null,
                anonymousId,
                ct))
                .MustHaveHappenedOnceExactly();
        }
    }
}
