using eCommerce.Application.Features.Carts.DTOs;
using eCommerce.Application.Features.Carts.Queries.GetCart;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using FakeItEasy;

namespace eCommerce.Tests.Application.Cart
{
    public class GetCartQueryTests
    {
        private readonly ICartQueries _queries;
        private readonly ICurrentUser _user;
        private readonly GetCartHandler _handler;

        public GetCartQueryTests()
        {
            _queries = A.Fake<ICartQueries>();
            _user = A.Fake<ICurrentUser>();

            _handler = new GetCartHandler(
                _queries,
                _user);
        }

        [Fact]
        public async Task Handle_WhenCartExists_ReturnsCart()
        {
            var anonymousId = Guid.NewGuid();
            var ct = CancellationToken.None;

            var expectedResponse = new CartResponse
            {
                Id = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Items =
                [
                    new CartItemResponse
                    {
                        Id = 1,
                        ProductVariantId = 10,
                        ProductName = "Shirt",
                        Sku = "RED-SHIRT",
                        Quantity = 2,
                        UnitPrice = 19.99m,
                        LineTotal = 39.98m,
                        ImageUrl = "https://example.com/shirt.jpg"
                    },
                    new CartItemResponse
                    {
                        Id = 2,
                        ProductVariantId = 20,
                        ProductName = "Shoes",
                        Sku = "BLACK-SHOES",
                        Quantity = 1,
                        UnitPrice = 49.99m,
                        LineTotal = 49.99m,
                        ImageUrl = null
                    }
                ],
                Subtotal = 89.97m
            };

            A.CallTo(() => _user.UserId)
                .Returns("user-123");

            A.CallTo(() => _user.AnonymousId)
                .Returns(anonymousId);

            A.CallTo(() => _queries.GetCartDetailsAsync(
                "user-123",
                anonymousId,
                ct))
                .Returns(expectedResponse);

            var query = new GetCartQuery();

            var result = await _handler.Handle(query, ct);

            Assert.NotNull(result);
            Assert.Equal(expectedResponse.Id, result.Id);
            Assert.Equal(expectedResponse.Subtotal, result.Subtotal);

            Assert.Equal(2, result.Items.Count);

            Assert.Equal("Shirt", result.Items[0].ProductName);
            Assert.Equal("RED-SHIRT", result.Items[0].Sku);
            Assert.Equal(2, result.Items[0].Quantity);
            Assert.Equal(39.98m, result.Items[0].LineTotal);

            Assert.Equal("Shoes", result.Items[1].ProductName);
            Assert.Equal("BLACK-SHOES", result.Items[1].Sku);
            Assert.Equal(1, result.Items[1].Quantity);
            Assert.Equal(49.99m, result.Items[1].LineTotal);

            A.CallTo(() => _queries.GetCartDetailsAsync(
                "user-123",
                anonymousId,
                ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenCartDoesNotExist_ReturnsEmptyCart()
        {
            var ct = CancellationToken.None;
            var anonymousId = Guid.NewGuid();

            A.CallTo(() => _user.UserId)
                .Returns((string?)null);

            A.CallTo(() => _user.AnonymousId)
                .Returns(anonymousId);

            A.CallTo(() => _queries.GetCartDetailsAsync(
                null,
                anonymousId,
                ct))
                .Returns((CartResponse?)null);

            var query = new GetCartQuery();

            var result = await _handler.Handle(query, ct);

            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Empty(result.Items);
            Assert.Equal(0m, result.Subtotal);
            Assert.Null(result.UpdatedAt);

            A.CallTo(() => _queries.GetCartDetailsAsync(
                null,
                anonymousId,
                ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenAuthenticatedUserHasNoCart_ReturnsEmptyCart()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _user.UserId)
                .Returns("user-123");

            A.CallTo(() => _user.AnonymousId)
                .Returns((Guid?)null);

            A.CallTo(() => _queries.GetCartDetailsAsync(
                "user-123",
                null,
                ct))
                .Returns((CartResponse?)null);

            var query = new GetCartQuery();

            var result = await _handler.Handle(query, ct);

            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Empty(result.Items);
            Assert.Equal(0m, result.Subtotal);
            Assert.Null(result.UpdatedAt);

            A.CallTo(() => _queries.GetCartDetailsAsync(
                "user-123", null, ct))
                .MustHaveHappenedOnceExactly();
        }
    }
}
