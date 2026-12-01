using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Orders.Commands.CreateOrder;
using eCommerce.Application.Features.Orders.DTOs;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Carts.ValueObjects;
using eCommerce.Domain.Order;
using ShoppingCart = eCommerce.Domain.Carts.Cart;
using FakeItEasy;
using eCommerce.Domain.Products;
using eCommerce.Domain.Products.ProductVariants;
using eCommerce.Domain.Products.ProductVariants.ValueObjects;
using eCommerce.Domain.Products.ProductValueObjects;

namespace eCommerce.Tests.Application.Orders
{
    public class CreateOrderCommandTests
    {
        private readonly IOrderRepository _orders;
        private readonly IOrderQueries _queries;
        private readonly ICartRepository _carts;
        private readonly IProductRepository _products;
        private readonly ICurrentUser _user;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITransactionManager _transaction;

        private readonly CreateOrderHandler _handler;

        public CreateOrderCommandTests()
        {
            _orders = A.Fake<IOrderRepository>();
            _queries = A.Fake<IOrderQueries>();
            _carts = A.Fake<ICartRepository>();
            _products = A.Fake<IProductRepository>();
            _user = A.Fake<ICurrentUser>();
            _unitOfWork = A.Fake<IUnitOfWork>();
            _transaction = A.Fake<ITransactionManager>();

            _handler = new CreateOrderHandler(
                _orders,
                _queries,
                _carts,
                _products,
                _user,
                _unitOfWork,
                _transaction);
        }

        private static Product CreateProduct(
            int variantId,
            int stockQuantity = 10)
        {
            var product = new Product(new Name("Shirt"));

            var variant = new ProductVariant(
                variantId,
                new Sku("SHIRT-RED"),
                new Price(19.99m),
                new StockQuantity(stockQuantity),
                []);

            product.AddVariant(variant);

            return product;
        }

        [Fact]
        public async Task Handle_WithValidCart_CreatesOrder()
        {
            var ct = CancellationToken.None;

            const string userId = "user-1";

            var cart = new ShoppingCart(userId);

            cart.AddItem(
                1,
                new ProductSnapshot("Shirt", "SHIRT-RED"),
                2,
                new Price(19.99m));

            var product = CreateProduct(1, 10);

            A.CallTo(() => _user.UserId).Returns(userId);
            A.CallTo(() => _user.AnonymousId).Returns(null);

            A.CallTo(() => _carts.GetAsync(userId, null, ct))
                .Returns(cart);

            A.CallTo(() => _products.GetByVariantIdsAsync(
                A<IReadOnlyCollection<int>>._,
                ct))
                .Returns(new List<Product> { product });

            var expectedResponse = new OrderResponse
            {
                Id = 1,
                OrderNumber = "ORD-TEST",
                ShippingAddress = "123 Test Street",
                Status = "Pending",
                TotalPrice = 39.98m,
                Items =
                [
                    new OrderItemResponse()
                ]
            };

            A.CallTo(() => _queries.GetByIdAsync(
                A<int>._,
                userId,
                null,
                ct))
                .Returns(expectedResponse);

            Order? capturedOrder = null;

            A.CallTo(() => _orders.AddAsync(
                A<Order>._,
                ct))
                .Invokes((Order order, CancellationToken _) =>
                {
                    capturedOrder = order;
                });

            var command = new CreateOrderCommand(
                userId,
                "123 Test Street");

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal(expectedResponse.Id, result.Id);
            Assert.Equal("ORD-TEST", result.OrderNumber);
            Assert.Equal("123 Test Street", result.ShippingAddress);
            Assert.Equal("Pending", result.Status);
            Assert.Equal(39.98m, result.TotalPrice);

            Assert.NotNull(capturedOrder);

            Assert.Equal(userId, capturedOrder.UserId);
            Assert.Null(capturedOrder.AnonymousId);

            Assert.Equal(
                "123 TEST STREET",
                capturedOrder.ShippingAddress.Value.ToUpperInvariant());

            Assert.Equal(OrderStatus.Pending, capturedOrder.Status);

            Assert.Single(capturedOrder.Items);

            var orderItem = capturedOrder.Items.Single();

            Assert.Equal(1, orderItem.ProductVariantId);
            Assert.Equal("Shirt", orderItem.Product.ProductName);
            Assert.Equal("SHIRT-RED", orderItem.Product.Sku);
            Assert.Equal(19.99m, orderItem.UnitPrice.Amount);
            Assert.Equal(2, orderItem.Quantity);
            Assert.Equal(39.98m, orderItem.LineTotal);

            var variant = product.Variants.Single();

            Assert.Equal(8, variant.StockQuantity.Value);

            Assert.Empty(cart.Items);

            A.CallTo(() => _transaction.BeginTransactionAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _orders.AddAsync(
                A<Order>._,
                ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _transaction.CommitTransactionAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _transaction.RollbackTransactionAsync(
                A<CancellationToken>._))
                .MustNotHaveHappened();

            A.CallTo(() => _queries.GetByIdAsync(
                A<int>._,
                userId,
                null,
                ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenCartDoesNotExist_ThrowsNotFoundException()
        {
            var ct = CancellationToken.None;

            const string userId = "user-1";

            A.CallTo(() => _user.UserId).Returns(userId);
            A.CallTo(() => _user.AnonymousId).Returns(null);

            A.CallTo(() => _carts.GetAsync(userId, null, ct))
                .Returns((ShoppingCart?)null);

            var command = new CreateOrderCommand(
                userId,
                "123 Test Street");

            await Assert.ThrowsAsync<NotFoundException>(
                () => _handler.Handle(command, ct));

            A.CallTo(() => _orders.AddAsync(
                A<Order>._,
                ct))
                .MustNotHaveHappened();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustNotHaveHappened();

            A.CallTo(() => _transaction.RollbackTransactionAsync(
                CancellationToken.None))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenCartIsEmpty_ThrowsBusinessRuleException()
        {
            var ct = CancellationToken.None;

            const string userId = "user-1";

            var cart = new ShoppingCart(userId);

            A.CallTo(() => _user.UserId).Returns(userId);
            A.CallTo(() => _user.AnonymousId).Returns(null);

            A.CallTo(() => _carts.GetAsync(userId, null, ct))
                .Returns(cart);

            var command = new CreateOrderCommand(
                userId,
                "123 Test Street");

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(command, ct));

            A.CallTo(() => _products.GetByVariantIdsAsync(
                A<IReadOnlyCollection<int>>._,
                ct))
                .MustNotHaveHappened();

            A.CallTo(() => _orders.AddAsync(
                A<Order>._,
                ct))
                .MustNotHaveHappened();

            A.CallTo(() => _transaction.RollbackTransactionAsync(
                CancellationToken.None))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenProductVariantDoesNotExist_ThrowsNotFoundException()
        {
            var ct = CancellationToken.None;

            const string userId = "user-1";

            var cart = new ShoppingCart(userId);

            cart.AddItem(
                1,
                new ProductSnapshot("Shirt", "SHIRT-RED"),
                2,
                new Price(19.99m));

            A.CallTo(() => _user.UserId).Returns(userId);
            A.CallTo(() => _user.AnonymousId).Returns(null);

            A.CallTo(() => _carts.GetAsync(userId, null, ct))
                .Returns(cart);

            A.CallTo(() => _products.GetByVariantIdsAsync(
                A<IReadOnlyCollection<int>>._,
                ct))
                .Returns(new List<Product>());

            var command = new CreateOrderCommand(
                userId,
                "123 Test Street");

            await Assert.ThrowsAsync<NotFoundException>(
                () => _handler.Handle(command, ct));

            A.CallTo(() => _orders.AddAsync(
                A<Order>._,
                ct))
                .MustNotHaveHappened();

            A.CallTo(() => _transaction.RollbackTransactionAsync(
                CancellationToken.None))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenStockIsInsufficient_ThrowsBusinessRuleException()
        {
            var ct = CancellationToken.None;

            const string userId = "user-1";

            var cart = new ShoppingCart(userId);

            cart.AddItem(
                1,
                new ProductSnapshot("Shirt", "SHIRT-RED"),
                5,
                new Price(19.99m));

            var product = CreateProduct(1, 2);

            A.CallTo(() => _user.UserId).Returns(userId);
            A.CallTo(() => _user.AnonymousId).Returns(null);

            A.CallTo(() => _carts.GetAsync(userId, null, ct))
                .Returns(cart);

            A.CallTo(() => _products.GetByVariantIdsAsync(
                A<IReadOnlyCollection<int>>._,
                ct))
                .Returns(new List<Product> { product });

            var command = new CreateOrderCommand(
                userId,
                "123 Test Street");

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(command, ct));

            Assert.Equal(
                2,
                product.Variants.Single().StockQuantity.Value);

            Assert.Single(cart.Items);

            A.CallTo(() => _orders.AddAsync(
                A<Order>._,
                ct))
                .MustNotHaveHappened();

            A.CallTo(() => _transaction.RollbackTransactionAsync(
                CancellationToken.None))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenUserAndAnonymousIdAreMissing_ThrowsBusinessRuleException()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _user.UserId).Returns((string?)null);
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            var command = new CreateOrderCommand(
                "user-1",
                "123 Test Street");

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(command, ct));

            A.CallTo(() => _transaction.BeginTransactionAsync(
                A<CancellationToken>._))
                .MustNotHaveHappened();
        }
    }
}
