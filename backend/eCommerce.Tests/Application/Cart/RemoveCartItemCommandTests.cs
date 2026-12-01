using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Carts.Commands.RemoveCartItem;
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
    public class RemoveCartItemCommandTests
    {
        private readonly ICartRepository _carts;
        private readonly ICurrentUser _user;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICartQueries _queries;
        private readonly RemoveCartItemHandler _handler;

        public RemoveCartItemCommandTests()
        {
            _carts = A.Fake<ICartRepository>();
            _user = A.Fake<ICurrentUser>();
            _unitOfWork = A.Fake<IUnitOfWork>();
            _queries = A.Fake<ICartQueries>();

            _handler = new RemoveCartItemHandler(
                _carts,
                _user,
                _unitOfWork,
                _queries);
        }

        [Fact]
        public async Task Handle_WhenCartExists_RemovesCartItem()
        {
            var ct = CancellationToken.None;

            var cart = new ShoppingCart("user-123");

            cart.AddItem(
                1,
                new ProductSnapshot("Shirt", "RED-SHIRT"),
                2,
                new Price(19.99m));

            cart.AddItem(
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
                        ProductVariantId = 2,
                        ProductName = "Shoes",
                        Sku = "BLACK-SHOES",
                        Quantity = 1,
                        UnitPrice = 49.99m,
                        LineTotal = 49.99m
                    }
                ],
                Subtotal = 49.99m
            };

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _carts.GetAsync("user-123", null, ct))
                .Returns(cart);

            A.CallTo(() => _queries.GetCartDetailsAsync("user-123", null, ct))
                .Returns(expectedResponse);

            var command = new RemoveCartItemCommand(1);

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Single(result.Items);
            Assert.Equal(2, result.Items[0].ProductVariantId);
            Assert.Equal(49.99m, result.Subtotal);

            Assert.Single(cart.Items);
            Assert.Equal(2, cart.Items.Single().ProductVariantId);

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

            var command = new RemoveCartItemCommand(1);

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
    }
}
