using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Options.Commands.UpdateOption;
using eCommerce.Application.Features.Options.DTOs;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Options;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Options
{
    public class UpdateOptionCommandTests
    {
        private readonly IOptionRepository _repository;
        private readonly IOptionQueries _queries;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UpdateOptionHandler _handler;

        public UpdateOptionCommandTests()
        {
            _repository = A.Fake<IOptionRepository>();
            _queries = A.Fake<IOptionQueries>();
            _unitOfWork = A.Fake<IUnitOfWork>();
            _handler = new UpdateOptionHandler(
                _repository,
                _queries,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WhenOptionExists_UpdatesOption()
        {
            var option = new Option("Color");

            var red = new OptionValue(1, "Red");
            var green = new OptionValue(2, "Green");
            var blue = new OptionValue(3, "Blue");

            option.AddValue(red);
            option.AddValue(green);
            option.AddValue(blue);

            var command = new UpdateOptionCommand(
                1,
                "Product Color",
                [
                    new UpdateOptionValueRequest
                    {
                        Id = red.Id,
                        Value = "Crimson"
                    },
                    new UpdateOptionValueRequest
                    {
                        Id = green.Id,
                        Value = "Green"
                    },
                    new UpdateOptionValueRequest
                    {
                        Value = "Yellow"
                    }
                ]);

            var ct = CancellationToken.None;

            A.CallTo(() => _repository.GetByIdAsync(
                    1,
                    A<CancellationToken>._))
                .Returns(option);

            await _handler.Handle(command, ct);

            Assert.Equal("Product Color", option.Name);

            Assert.Equal(3, option.Values.Count);

            Assert.Contains(option.Values, v => v.Value == "Crimson");
            Assert.Contains(option.Values, v => v.Value == "Green");
            Assert.Contains(option.Values, v => v.Value == "Yellow");

            Assert.DoesNotContain(option.Values, v => v.Value == "Red");
            Assert.DoesNotContain(option.Values, v => v.Value == "Blue");

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenOptionDoesNotExist_ThrowsNotFoundException()
        {
            var command = new UpdateOptionCommand(
                1,
                "Color",
                []);

            var ct = CancellationToken.None;

            A.CallTo(() => _repository.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .Returns((Option?)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _handler.Handle(command, ct));

            A.CallTo(() => _unitOfWork.SaveChangesAsync(
                A<CancellationToken>._))
            .MustNotHaveHappened();
        }
    }
}
