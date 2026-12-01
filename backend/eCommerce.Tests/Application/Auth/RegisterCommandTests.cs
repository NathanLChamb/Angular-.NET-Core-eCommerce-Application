using eCommerce.Application.Features.Auth.Commands.Register;
using eCommerce.Application.Features.Auth.Models;
using eCommerce.Application.Interfaces;
using FakeItEasy;

namespace eCommerce.Tests.Application.Auth
{
    public class RegisterCommandTests
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;
        private readonly RegisterHandler _handler;

        public RegisterCommandTests()
        {
            _identityService = A.Fake<IIdentityService>();
            _tokenService = A.Fake<ITokenService>();

            _handler = new RegisterHandler(
                _identityService,
                _tokenService);
        }

        [Fact]
        public async Task Handle_WithValidCommand_ReturnsAuthResponse()
        {
            var user = new TokenUser
            {
                Id = "user-123",
                Email = "test@example.com",
                DisplayName = "Test User",
                Roles = ["Customer"]
            };

            var token = "generated-jwt-token";

            var command = new RegisterCommand(
                "test@example.com",
                "Password123!",
                "Test User");

            var ct = CancellationToken.None;

            A.CallTo(() => _identityService.RegisterAsync(
                command.Email,
                command.Password,
                command.DisplayName))
                .Returns(user);

            A.CallTo(() => _tokenService.CreateToken(user))
                .Returns(token);

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal(token, result.Token);
            Assert.Equal("test@example.com", result.Email);
            Assert.Equal("Test User", result.DisplayName);

            A.CallTo(() => _identityService.RegisterAsync(
                command.Email,
                command.Password,
                command.DisplayName))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _tokenService.CreateToken(user))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenRegistrationFails_ThrowsException()
        {
            var command = new RegisterCommand(
                "existing@example.com",
                "Password123!",
                "Test User");

            var expectedException = new Exception(
                "Email is already registered.");

            var ct = CancellationToken.None;

            A.CallTo(() => _identityService.RegisterAsync(
                command.Email,
                command.Password,
                command.DisplayName))
                .Throws(expectedException);

            var exception = await Assert.ThrowsAsync<Exception>(
                () => _handler.Handle(command, ct));

            Assert.Equal(
                "Email is already registered.",
                exception.Message);

            A.CallTo(() => _identityService.RegisterAsync(
                command.Email,
                command.Password,
                command.DisplayName))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _tokenService.CreateToken(
                A<TokenUser>._))
                .MustNotHaveHappened();
        }
    }
}
