using eCommerce.Application.Features.Auth.Commands.Login;
using eCommerce.Application.Features.Auth.Models;
using eCommerce.Application.Interfaces;
using FakeItEasy;

namespace eCommerce.Tests.Application.Auth
{
    public class LoginCommandTests
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;
        private readonly IAnonymousCartMergeService _cartMergeService;
        private readonly IAnonymousCartSession _anonymousSession;
        private readonly LoginHandler _handler;

        public LoginCommandTests()
        {
            _identityService = A.Fake<IIdentityService>();
            _tokenService = A.Fake<ITokenService>();
            _cartMergeService = A.Fake<IAnonymousCartMergeService>();
            _anonymousSession = A.Fake<IAnonymousCartSession>();

            _handler = new LoginHandler(
                _identityService,
                _tokenService,
                _cartMergeService,
                _anonymousSession);
        }

        [Fact]
        public async Task Handle_WithValidCredentials_ReturnsAuthResponse()
        {
            var user = new TokenUser
            {
                Id = "user-123",
                Email = "test@example.com",
                DisplayName = "Test User"
            };

            var anonymousId = Guid.NewGuid();
            var token = "generated-jwt-token";
            var ct = CancellationToken.None;

            A.CallTo(() => _identityService.LoginAsync(
                "test@example.com",
                "Password123!"))
                .Returns(user);

            A.CallTo(() => _anonymousSession.GetAnonymousId())
                .Returns(anonymousId);

            A.CallTo(() => _tokenService.CreateToken(user))
                .Returns(token);

            var command = new LoginCommand(
                "test@example.com",
                "Password123!");

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal(token, result.Token);
            Assert.Equal("test@example.com", result.Email);
            Assert.Equal("Test User", result.DisplayName);

            A.CallTo(() => _identityService.LoginAsync(
                "test@example.com",
                "Password123!"))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _anonymousSession.GetAnonymousId())
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _tokenService.CreateToken(user))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _cartMergeService.MergeAsync(
                user.Id,
                anonymousId,
                ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _anonymousSession.Clear())
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WithoutAnonymousCart_ReturnsAuthResponse()
        {
            var user = new TokenUser
            {
                Id = "user-123",
                Email = "test@example.com",
                DisplayName = "Test User"
            };

            var token = "generated-jwt-token";
            var ct = CancellationToken.None;

            A.CallTo(() => _identityService.LoginAsync(
                "test@example.com",
                "Password123!"))
                .Returns(user);

            A.CallTo(() => _anonymousSession.GetAnonymousId())
                .Returns((Guid?)null);

            A.CallTo(() => _tokenService.CreateToken(user))
                .Returns(token);

            var command = new LoginCommand(
                "test@example.com",
                "Password123!");

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal(token, result.Token);
            Assert.Equal(user.Email, result.Email);
            Assert.Equal(user.DisplayName, result.DisplayName);

            A.CallTo(() => _cartMergeService.MergeAsync(
                user.Id,
                null,
                ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _anonymousSession.Clear())
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task Handle_WithInvalidCredentials_ThrowsException()
        {
            var ct = CancellationToken.None;

            A.CallTo(() => _identityService.LoginAsync(
                "test@example.com",
                "WrongPassword"))
                .Returns((TokenUser?)null);

            var command = new LoginCommand(
                "test@example.com",
                "WrongPassword");

            var exception = await Assert.ThrowsAsync<Exception>(
                () => _handler.Handle(command, ct));

            Assert.Equal("Invalid credentials", exception.Message);

            A.CallTo(() => _tokenService.CreateToken(
                A<TokenUser>._))
                .MustNotHaveHappened();

            A.CallTo(() => _cartMergeService.MergeAsync(
                A<string>._,
                A<Guid?>._,
                A<CancellationToken>._))
                .MustNotHaveHappened();

            A.CallTo(() => _anonymousSession.Clear())
                .MustNotHaveHappened();
        }
    }
}
