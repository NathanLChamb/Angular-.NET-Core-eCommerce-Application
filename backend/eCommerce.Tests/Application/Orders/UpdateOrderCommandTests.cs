using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Orders.Commands.UpdateOrderStatus;
using eCommerce.Application.Features.Orders.DTOs;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Carts.ValueObjects;
using eCommerce.Domain.Order;
using eCommerce.Domain.Order.ValueObjects;
using eCommerce.Domain.Products.ProductVariants.ValueObjects;
using FakeItEasy;

namespace eCommerce.Tests.Application.Orders
{
    public class UpdateOrderCommandTests
    {
        private readonly IOrderRepository _orders;
        private readonly IOrderQueries _queries;
        private readonly ICurrentUser _user;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UpdateOrderStatusHandler _handler;

        public UpdateOrderCommandTests()
        {
            _orders = A.Fake<IOrderRepository>();
            _queries = A.Fake<IOrderQueries>();
            _user = A.Fake<ICurrentUser>();
            _unitOfWork = A.Fake<IUnitOfWork>();

            _handler = new UpdateOrderStatusHandler(
                _orders,
                _queries,
                _user,
                _unitOfWork);
        }

        [Theory]
        [InlineData(OrderStatus.Processing)]
        [InlineData(OrderStatus.Cancelled)]
        public async Task Handle_WhenOrderIsPending_UpdatesStatus(
            OrderStatus newStatus)
        {
            var ct = CancellationToken.None;
            var order = CreateOrder();

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _orders.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(order);

            var expectedResponse = new OrderResponse
            {
                Id = 1
            };

            A.CallTo(() => _queries.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(expectedResponse);

            var command = new UpdateOrderStatusCommand(1, newStatus);

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(newStatus, order.Status);

            Assert.NotNull(order.UpdatedAt);

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _queries.GetByIdAsync(
                1, "user-123", null, ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenOrderIsProcessing_CanShipOrder()
        {
            var ct = CancellationToken.None;
            var order = CreateOrder();
            order.Process();

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _orders.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(order);

            A.CallTo(() => _queries.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(new OrderResponse { Id = 1 });

            await _handler.Handle(
                new UpdateOrderStatusCommand(1, OrderStatus.Shipped),
                ct);

            Assert.Equal(OrderStatus.Shipped, order.Status);

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenOrderIsShipped_CanDeliverOrder()
        {
            var ct = CancellationToken.None;
            var order = CreateOrder();
            order.Process();
            order.Ship();

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _orders.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(order);

            A.CallTo(() => _queries.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(new OrderResponse { Id = 1 });

            await _handler.Handle(
                new UpdateOrderStatusCommand(1, OrderStatus.Delivered),
                ct);

            Assert.Equal(OrderStatus.Delivered, order.Status);

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenTransitionIsInvalid_ThrowsBusinessRuleException()
        {
            var ct = CancellationToken.None;
            var order = CreateOrder();

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _orders.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(order);

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(
                    new UpdateOrderStatusCommand(1, OrderStatus.Delivered),
                    ct));

            Assert.Equal(OrderStatus.Pending, order.Status);

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustNotHaveHappened();

            A.CallTo(() => _queries.GetByIdAsync(
                A<int>._,
                A<string?>._,
                A<Guid?>._,
                A<CancellationToken>._))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WhenOrderDoesNotExist_ThrowsNotFoundException()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _orders.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns((Order?)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _handler.Handle(
                    new UpdateOrderStatusCommand(1, OrderStatus.Processing),
                    ct));

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WhenStatusIsUnsupported_ThrowsBusinessRuleException()
        {
            var ct = CancellationToken.None;
            var order = CreateOrder();

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _orders.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(order);

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(
                    new UpdateOrderStatusCommand(1, (OrderStatus)999),
                    ct));

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustNotHaveHappened();
        }

        private static Order CreateOrder()
        {
            return Order.Create(
                "user-123",
                null,
                new OrderNumber("ORD-TEST-001"),
                new ShippingAddress("123 Test Street"),
                [
                    new OrderItemData(
                        1,
                        new ProductSnapshot("Shirt", "RED-SHIRT"),
                        new Price(19.99m),
                        2)
                ]);
        }
    }
}
