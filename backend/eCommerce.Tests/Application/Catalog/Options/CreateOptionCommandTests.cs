using eCommerce.Application.Features.Options.Commands.CreateOption;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Options;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Options
{
    public class CreateOptionCommandTests
    {
        private readonly IOptionRepository _repository;
        private readonly IOptionQueries _queries;
        private readonly IUnitOfWork _unitOfWork;
        private readonly CreateOptionHandler _handler;

        public CreateOptionCommandTests()
        {
            _repository = A.Fake<IOptionRepository>();
            _queries = A.Fake<IOptionQueries>();
            _unitOfWork = A.Fake<IUnitOfWork>();
            _handler = new CreateOptionHandler(
                _repository,
                _queries,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WithValidCommand_CreatesOption()
        {
            var command = new CreateOptionCommand("Color", ["Red", "Green", "Blue"]);
            var ct = CancellationToken.None;

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal("Color", result.Name);

            Assert.Equal(["Red", "Green", "Blue"], result.OptionValues.Select(ov => ov.Value));

            A.CallTo(() => _repository.AddAsync(
                    A<Option>._,
                    ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();
        }
    }
}
