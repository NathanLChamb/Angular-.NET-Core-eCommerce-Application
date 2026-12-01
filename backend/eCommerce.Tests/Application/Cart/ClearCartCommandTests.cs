using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Carts.Commands.ClearCart;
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
    public class ClearCartCommandTests
    {
        private readonly ICartRepository _carts;
        private readonly ICartQueries _queries;
        private readonly ICurrentUser _user;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ClearCartHandler _handler;

        public ClearCartCommandTests()
        {
            _carts = A.Fake<ICartRepository>();
            _queries = A.Fake<ICartQueries>();
            _user = A.Fake<ICurrentUser>();
            _unitOfWork = A.Fake<IUnitOfWork>();

            _handler = new ClearCartHandler(
                _carts,
                _queries,
                _user,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WhenCartExists_ClearsCart()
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
                Items = [],
                Subtotal = 0
            };

            A.CallTo(() => _user.UserId).Returns("user-123");
            A.CallTo(() => _user.AnonymousId).Returns((Guid?)null);

            A.CallTo(() => _carts.GetAsync("user-123", null, ct))
                .Returns(cart);

            A.CallTo(() => _queries.GetCartDetailsAsync("user-123", null, ct))
                .Returns(expectedResponse);

            var command = new ClearCartCommand();

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Empty(result.Items);
            Assert.Equal(0, result.Subtotal);

            Assert.Empty(cart.Items);

            Assert.NotNull(cart.UpdatedAt);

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

            var command = new ClearCartCommand();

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
