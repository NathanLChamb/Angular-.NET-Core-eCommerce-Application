using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Carts.Commands.MergeAnonymousCart;
using eCommerce.Application.Features.Carts.DTOs;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Carts.ValueObjects;
using ShoppingCart = eCommerce.Domain.Carts.Cart;
using FakeItEasy;
using eCommerce.Domain.Products.ProductVariants.ValueObjects;

namespace eCommerce.Tests.Application.Cart
{
    public class MergeAnonymousCartCommandTests
    {
        private readonly ICartRepository _carts;
        private readonly ICartQueries _queries;
        private readonly ICurrentUser _currentUser;
        private readonly IAnonymousCartSession _anonymousSession;
        private readonly IUnitOfWork _unitOfWork;
        private readonly MergeAnonymousCartHandler _handler;

        public MergeAnonymousCartCommandTests()
        {
            _carts = A.Fake<ICartRepository>();
            _queries = A.Fake<ICartQueries>();
            _currentUser = A.Fake<ICurrentUser>();
            _anonymousSession = A.Fake<IAnonymousCartSession>();
            _unitOfWork = A.Fake<IUnitOfWork>();

            _handler = new MergeAnonymousCartHandler(
                _carts,
                _queries,
                _currentUser,
                _anonymousSession,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WhenUserIsNotAuthenticated_ThrowsBusinessRuleException()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _currentUser.UserId)
                .Returns((string?)null);

            var command = new MergeAnonymousCartCommand();

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _handler.Handle(command, ct));

            A.CallTo(() => _anonymousSession.GetAnonymousId())
                .MustNotHaveHappened();

            A.CallTo(() => _carts.GetAsync(
                A<string?>._,
                A<Guid?>._,
                ct))
                .MustNotHaveHappened();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WithoutAnonymousId_CreatesUserCart()
        {
            var ct = CancellationToken.None;

            var expectedResponse = new CartResponse
            {
                Id = 1,
                Items = [],
                Subtotal = 0
            };

            A.CallTo(() => _currentUser.UserId)
                .Returns("user-123");

            A.CallTo(() => _anonymousSession.GetAnonymousId())
                .Returns((Guid?)null);

            A.CallTo(() => _carts.GetAsync("user-123", null, ct))
                .Returns((ShoppingCart?)null);

            A.CallTo(() => _queries.GetCartDetailsAsync("user-123", null, ct))
                .Returns(expectedResponse);

            ShoppingCart? capturedCart = null;

            A.CallTo(() => _carts.AddAsync(A<ShoppingCart>._, ct))
                .Invokes((ShoppingCart cart, CancellationToken _) =>
                {
                    capturedCart = cart;
                });

            var command = new MergeAnonymousCartCommand();

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Empty(result.Items);

            Assert.NotNull(capturedCart);
            Assert.Equal("user-123", capturedCart.UserId);
            Assert.Null(capturedCart.AnonymousId);

            A.CallTo(() => _carts.AddAsync(
                A<ShoppingCart>._,
                ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _anonymousSession.Clear())
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WhenAnonymousCartExistsAndUserCartDoesNot_AssignsCartToUser()
        {
            var ct = CancellationToken.None;
            var anonymousId = Guid.NewGuid();

            var anonymousCart = new ShoppingCart(null, anonymousId);

            anonymousCart.AddItem(
                1,
                new ProductSnapshot("Shirt", "RED-SHIRT"),
                2,
                new Price(19.99m));

            var expectedResponse = new CartResponse
            {
                Id = 1,
                Items =
                [
                    new CartItemResponse
                    {
                        ProductVariantId = 1,
                        ProductName = "Shirt",
                        Sku = "RED-SHIRT",
                        Quantity = 2,
                        UnitPrice = 19.99m,
                        LineTotal = 39.98m
                    }
                ],
                Subtotal = 39.98m
            };

            A.CallTo(() => _currentUser.UserId)
                .Returns("user-123");

            A.CallTo(() => _anonymousSession.GetAnonymousId())
                .Returns(anonymousId);

            A.CallTo(() => _carts.GetAsync("user-123", null, ct))
                .Returns((ShoppingCart?)null);

            A.CallTo(() => _carts.GetAsync(null, anonymousId, ct))
                .Returns(anonymousCart);

            A.CallTo(() => _queries.GetCartDetailsAsync("user-123", null, ct))
                .Returns(expectedResponse);

            var command = new MergeAnonymousCartCommand();

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Single(result.Items);
            Assert.Equal("Shirt", result.Items[0].ProductName);
            Assert.Equal(2, result.Items[0].Quantity);

            Assert.Equal("user-123", anonymousCart.UserId);
            Assert.Null(anonymousCart.AnonymousId);

            Assert.Single(anonymousCart.Items);

            A.CallTo(() => _carts.Remove(A<ShoppingCart>._))
                .MustNotHaveHappened();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _anonymousSession.Clear())
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenBothCartsExist_MergesCartsAndRemovesAnonymousCart()
        {
            var ct = CancellationToken.None;
            var anonymousId = Guid.NewGuid();

            var userCart = new ShoppingCart("user-123");

            userCart.AddItem(
                1,
                new ProductSnapshot("Shirt", "RED-SHIRT"),
                2,
                new Price(19.99m));

            var anonymousCart = new ShoppingCart(null, anonymousId);

            anonymousCart.AddItem(
                1,
                new ProductSnapshot("Shirt", "RED-SHIRT"),
                3,
                new Price(19.99m));

            anonymousCart.AddItem(
                2,
                new ProductSnapshot("Shoes", "BLACK-SHOES"),
                1,
                new Price(49.99m));

            var expectedResponse = new CartResponse
            {
                Id = 1,
                Items =
                [
                    new CartItemResponse
                    {
                        ProductVariantId = 1,
                        ProductName = "Shirt",
                        Sku = "RED-SHIRT",
                        Quantity = 5,
                        UnitPrice = 19.99m,
                        LineTotal = 99.95m
                    },
                    new CartItemResponse
                    {
                        ProductVariantId = 2,
                        ProductName = "Shoes",
                        Sku = "BLACK-SHOES",
                        Quantity = 1,
                        UnitPrice = 49.99m,
                        LineTotal = 49.99m
                    }
                ],
                Subtotal = 149.94m
            };

            A.CallTo(() => _currentUser.UserId)
                .Returns("user-123");

            A.CallTo(() => _anonymousSession.GetAnonymousId())
                .Returns(anonymousId);

            A.CallTo(() => _carts.GetAsync("user-123", null, ct))
                .Returns(userCart);

            A.CallTo(() => _carts.GetAsync(null, anonymousId, ct))
                .Returns(anonymousCart);

            A.CallTo(() => _queries.GetCartDetailsAsync("user-123", null, ct))
                .Returns(expectedResponse);

            var command = new MergeAnonymousCartCommand();

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal(2, result.Items.Count);
            Assert.Equal(149.94m, result.Subtotal);

            var shirt = userCart.Items.Single(
                i => i.ProductVariantId == 1);

            Assert.Equal(5, shirt.Quantity);

            var shoes = userCart.Items.Single(
                i => i.ProductVariantId == 2);

            Assert.Equal(1, shoes.Quantity);

            A.CallTo(() => _carts.Remove(anonymousCart))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _anonymousSession.Clear())
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenAnonymousCartDoesNotExist_CreatesUserCart()
        {
            var ct = CancellationToken.None;
            var anonymousId = Guid.NewGuid();

            var expectedResponse = new CartResponse
            {
                Id = 1,
                Items = [],
                Subtotal = 0
            };

            A.CallTo(() => _currentUser.UserId)
                .Returns("user-123");

            A.CallTo(() => _anonymousSession.GetAnonymousId())
                .Returns(anonymousId);

            A.CallTo(() => _carts.GetAsync("user-123", null, ct))
                .Returns((ShoppingCart?)null);

            A.CallTo(() => _carts.GetAsync(null, anonymousId, ct))
                .Returns((ShoppingCart?)null);

            A.CallTo(() => _queries.GetCartDetailsAsync("user-123", null, ct))
                .Returns(expectedResponse);

            ShoppingCart? capturedCart = null;

            A.CallTo(() => _carts.AddAsync(A<ShoppingCart>._, ct))
                .Invokes((ShoppingCart cart, CancellationToken _) =>
                {
                    capturedCart = cart;
                });

            var command = new MergeAnonymousCartCommand();

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);

            Assert.NotNull(capturedCart);
            Assert.Equal("user-123", capturedCart.UserId);
            Assert.Null(capturedCart.AnonymousId);

            A.CallTo(() => _carts.AddAsync(
                A<ShoppingCart>._,
                ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _anonymousSession.Clear())
                .MustNotHaveHappened();
        }
    }
}