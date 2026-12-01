using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Carts.Commands.UpdateCartItemQuantity;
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
    public class UpdateCartItemCommandTests
    {
        private readonly ICartRepository _carts;
        private readonly ICartQueries _queries;
        private readonly ICurrentUser _user;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UpdateCartItemQuantityHandler _handler;

        public UpdateCartItemCommandTests()
        {
            _carts = A.Fake<ICartRepository>();
            _queries = A.Fake<ICartQueries>();
            _user = A.Fake<ICurrentUser>();
            _unitOfWork = A.Fake<IUnitOfWork>();

            _handler = new UpdateCartItemQuantityHandler(
                _carts,
                _queries,
                _user,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WhenCartExists_UpdatesItemQuantity()
        {
            var ct = CancellationToken.None;

            var cart = new ShoppingCart("user-123");

            cart.AddItem(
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
                        Quantity = 5,
                        UnitPrice = 19.99m,
                        LineTotal = 99.95m
                    }
                ],
                Subtotal = 99.95m
            };

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _carts.GetAsync("user-123", null, ct))
                .Returns(cart);

            A.CallTo(() => _queries.GetCartDetailsAsync("user-123", null, ct))
                .Returns(expectedResponse);

            var command = new UpdateCartItemQuantityCommand(1, 5);

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Single(result.Items);

            Assert.Equal(5, result.Items[0].Quantity);
            Assert.Equal(19.99m, result.Items[0].UnitPrice);
            Assert.Equal(99.95m, result.Items[0].LineTotal);
            Assert.Equal(99.95m, result.Subtotal);

            Assert.Single(cart.Items);
            Assert.Equal(5, cart.Items.Single().Quantity);

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _queries.GetCartDetailsAsync(
                "user-123",
                null,
                ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenCartDoesNotExist_ThrowsNotFoundException()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _carts.GetAsync("user-123", null, ct))
                .Returns((ShoppingCart?)null);

            var command = new UpdateCartItemQuantityCommand(1, 5);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _handler.Handle(command, ct));

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustNotHaveHappened();

            A.CallTo(() => _queries.GetCartDetailsAsync(
                A<string?>._,
                A<Guid?>._,
                ct))
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WithInvalidQuantity_ThrowsArgumentException()
        {
            var ct = CancellationToken.None;

            var cart = new ShoppingCart("user-123");

            cart.AddItem(
                1,
                new ProductSnapshot("Shirt", "RED-SHIRT"),
                2,
                new Price(19.99m));

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _carts.GetAsync("user-123", null, ct))
                .Returns(cart);

            var command = new UpdateCartItemQuantityCommand(1, 0);

            await Assert.ThrowsAsync<ArgumentException>(
                () => _handler.Handle(command, ct));

            Assert.Equal(2, cart.Items.Single().Quantity);

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustNotHaveHappened();

            A.CallTo(() => _queries.GetCartDetailsAsync(
                A<string?>._,
                A<Guid?>._,
                ct))
                .MustNotHaveHappened();
        }
    }
}
