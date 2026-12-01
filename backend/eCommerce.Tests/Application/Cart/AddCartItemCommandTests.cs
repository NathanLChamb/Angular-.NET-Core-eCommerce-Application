using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Carts.Commands.AddCartItem;
using eCommerce.Application.Features.Carts.DTOs;
using eCommerce.Application.Features.Products.DTOs;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using ShoppingCart = eCommerce.Domain.Carts.Cart;
using FakeItEasy;

namespace eCommerce.Tests.Application.Cart
{
    public class AddCartItemCommandTests
    {
        private readonly ICartRepository _carts;
        private readonly ICartQueries _queries;
        private readonly IProductQueries _productQueries;
        private readonly ICurrentUser _user;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AddCartItemHandler _handler;

        public AddCartItemCommandTests()
        {
            _carts = A.Fake<ICartRepository>();
            _queries = A.Fake<ICartQueries>();
            _productQueries = A.Fake<IProductQueries>();
            _user = A.Fake<ICurrentUser>();
            _unitOfWork = A.Fake<IUnitOfWork>();

            _handler = new AddCartItemHandler(
                _carts,
                _queries,
                _productQueries,
                _user,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WhenCartExists_AddsItemToCart()
        {
            var ct = CancellationToken.None;

            var cart = new ShoppingCart("user-123");

            var product = new VariantDetailsResponse
            {
                ProductVariantId = 1,
                ProductName = "Shirt",
                Sku = "RED-SHIRT",
                ImageUrl = "https://example.com/shirt.jpg",
                UnitPrice = 19.99m
            };

            var expectedResponse = new CartResponse
            {
                Id = 1,
                Items =
                [
                    new CartItemResponse
                    {
                        Id = 1,
                        ProductVariantId = 1,
                        ProductName = "Shirt",
                        Sku = "RED-SHIRT",
                        Quantity = 2,
                        UnitPrice = 19.99m,
                        LineTotal = 39.98m,
                        ImageUrl = "https://example.com/shirt.jpg"
                    }
                ],
                Subtotal = 39.98m
            };

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _productQueries.GetVariantDetailsAsync(1, ct))
                .Returns(product);

            A.CallTo(() => _carts.GetAsync("user-123", null, ct))
                .Returns(cart);

            A.CallTo(() => _queries.GetCartDetailsAsync("user-123", null, ct))
                .Returns(expectedResponse);

            var command = new AddCartItemCommand(1, 2);

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal(1, result.Items.Count);
            Assert.Equal("Shirt", result.Items[0].ProductName);
            Assert.Equal(2, result.Items[0].Quantity);
            Assert.Equal(19.99m, result.Items[0].UnitPrice);
            Assert.Equal(39.98m, result.Subtotal);

            Assert.Single(cart.Items);
            Assert.Equal(1, cart.Items[0].ProductVariantId);
            Assert.Equal(2, cart.Items[0].Quantity);
            Assert.Equal(19.99m, cart.Items[0].UnitPrice.Amount);

            A.CallTo(() => _carts.AddAsync(
                A<ShoppingCart>._,
                ct))
                .MustNotHaveHappened();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenCartDoesNotExist_CreatesCartAndAddsItem()
        {
            var ct = CancellationToken.None;
            var anonymousId = Guid.NewGuid();

            var product = new VariantDetailsResponse
            {
                ProductVariantId = 1,
                ProductName = "Shirt",
                Sku = "RED-SHIRT",
                ImageUrl = null,
                UnitPrice = 19.99m
            };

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
                        Quantity = 1,
                        UnitPrice = 19.99m,
                        LineTotal = 19.99m
                    }
                ],
                Subtotal = 19.99m
            };

            A.CallTo(() => _user.UserId).Returns((string?)null);
            A.CallTo(() => _user.AnonymousId).Returns(anonymousId);

            A.CallTo(() => _productQueries.GetVariantDetailsAsync(1, ct))
                .Returns(product);

            A.CallTo(() => _carts.GetAsync(null, anonymousId, ct))
                .Returns((ShoppingCart?)null);

            A.CallTo(() => _queries.GetCartDetailsAsync(null, anonymousId, ct))
                .Returns(expectedResponse);

            ShoppingCart? capturedCart = null;

            A.CallTo(() => _carts.AddAsync(A<ShoppingCart>._, ct))
                .Invokes((ShoppingCart cart, CancellationToken _) =>
                {
                    capturedCart = cart;
                });

            var command = new AddCartItemCommand(1, 1);

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal(1, result.Items.Count);

            Assert.NotNull(capturedCart);
            Assert.Null(capturedCart.UserId);
            Assert.Equal(anonymousId, capturedCart.AnonymousId);

            Assert.Single(capturedCart.Items);
            Assert.Equal(1, capturedCart.Items[0].ProductVariantId);
            Assert.Equal(1, capturedCart.Items[0].Quantity);

            A.CallTo(() => _carts.AddAsync(
                A<ShoppingCart>._,
                ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenProductVariantDoesNotExist_ThrowsNotFoundException()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _productQueries.GetVariantDetailsAsync(1, ct))
                .Returns((VariantDetailsResponse?)null);

            var command = new AddCartItemCommand(1, 2);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _handler.Handle(command, ct));

            A.CallTo(() => _carts.GetAsync(
                A<string?>._,
                A<Guid?>._,
                ct))
                .MustNotHaveHappened();

            A.CallTo(() => _carts.AddAsync(
                A<ShoppingCart>._,
                ct))
                .MustNotHaveHappened();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustNotHaveHappened();
        }
    }
}
