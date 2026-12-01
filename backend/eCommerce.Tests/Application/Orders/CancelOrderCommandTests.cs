using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Orders.Commands.CancelOrder;
using eCommerce.Application.Features.Orders.DTOs;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Carts.ValueObjects;
using eCommerce.Domain.Order;
using eCommerce.Domain.Order.ValueObjects;
using eCommerce.Domain.Products;
using eCommerce.Domain.Products.ProductValueObjects;
using eCommerce.Domain.Products.ProductVariants;
using eCommerce.Domain.Products.ProductVariants.ValueObjects;
using FakeItEasy;

namespace eCommerce.Tests.Application.Orders
{
    public class CancelOrderCommandTests
    {
        private readonly IOrderRepository _orders;
        private readonly IOrderQueries _queries;
        private readonly IProductRepository _products;
        private readonly ICurrentUser _user;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITransactionManager _transaction;
        private readonly CancelOrderHandler _handler;

        public CancelOrderCommandTests()
        {
            _orders = A.Fake<IOrderRepository>();
            _queries = A.Fake<IOrderQueries>();
            _products = A.Fake<IProductRepository>();
            _user = A.Fake<ICurrentUser>();
            _unitOfWork = A.Fake<IUnitOfWork>();
            _transaction = A.Fake<ITransactionManager>();

            _handler = new CancelOrderHandler(
                _orders,
                _queries,
                _products,
                _user,
                _unitOfWork,
                _transaction);
        }

        [Fact]
        public async Task Handle_WhenOrderExists_CancelsOrderAndRestoresStock()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            var order = CreateOrder();

            var product = CreateProductWithVariant(1, 10);

            A.CallTo(() => _orders.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(order);

            A.CallTo(() => _products.GetByVariantIdsAsync(
                A<IReadOnlyCollection<int>>._, ct))
                .Returns(new List<Product> { product });

            var expectedResponse = new OrderResponse
            {
                Id = 1
            };

            A.CallTo(() => _queries.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(expectedResponse);

            var result = await _handler.Handle(
                new CancelOrderCommand(1, "user-123"), ct);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(OrderStatus.Cancelled, order.Status);

            Assert.Equal(12, product.Variants.Single().StockQuantity.Value);

            A.CallTo(() => _transaction.BeginTransactionAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _transaction.CommitTransactionAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _transaction.RollbackTransactionAsync(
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
                    new CancelOrderCommand(1, "user-123"), ct));

            A.CallTo(() => _transaction.RollbackTransactionAsync(
                CancellationToken.None))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustNotHaveHappened();

            A.CallTo(() => _transaction.CommitTransactionAsync(ct))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WhenVariantDoesNotExist_ThrowsNotFoundException()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            var order = CreateOrder();

            A.CallTo(() => _orders.GetByIdAsync(
                1, "user-123", null, ct))
                .Returns(order);

            A.CallTo(() => _products.GetByVariantIdsAsync(
                A<IReadOnlyCollection<int>>._, ct))
                .Returns(new List<Product>());

            await Assert.ThrowsAsync<NotFoundException>(
                () => _handler.Handle(
                    new CancelOrderCommand(1, "user-123"), ct));

            A.CallTo(() => _transaction.RollbackTransactionAsync(
                CancellationToken.None))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustNotHaveHappened();

            A.CallTo(() => _transaction.CommitTransactionAsync(ct))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WhenNoCurrentUser_ThrowsBusinessRuleException()
        {
            A.CallTo(() => _user.UserId).Returns((string?)null);
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(
                    new CancelOrderCommand(1, "user-123"),
                    CancellationToken.None));

            A.CallTo(() => _transaction.BeginTransactionAsync(
                A<CancellationToken>._))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WhenBothUserAndAnonymousIdExist_ThrowsBusinessRuleException()
        {
            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns(Guid.NewGuid());

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(
                    new CancelOrderCommand(1, "user-123"),
                    CancellationToken.None));

            A.CallTo(() => _transaction.BeginTransactionAsync(
                A<CancellationToken>._))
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

        private static Product CreateProductWithVariant(
            int variantId,
            int stock)
        {
            var product = new Product(
                new Name("Shirt"));

            var variant = new ProductVariant(
                variantId,
                new Sku("RED-SHIRT"),
                new Price(19.99m),
                new StockQuantity(stock),
                []);

            product.AddVariants([variant]);

            return product;
        }
    }
}
