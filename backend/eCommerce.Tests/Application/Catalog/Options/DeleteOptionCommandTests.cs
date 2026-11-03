using eCommerce.Application.Features.Options.Commands.DeleteOption;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Catalog.Categories;
using eCommerce.Domain.Catalog.Options;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Options
{
    public class DeleteOptionCommandTests
    {
        private readonly IOptionRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly DeleteOptionHandler _handler;

        public DeleteOptionCommandTests()
        {
            _repository = A.Fake<IOptionRepository>();
            _unitOfWork = A.Fake<IUnitOfWork>();
            _handler = new DeleteOptionHandler(
                _repository,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WhenOptionExists_DeletesOption()
        {
            var option = new Option("Color");
            var command = new DeleteOptionCommand(1);
            var ct = CancellationToken.None;

            A.CallTo(() => _repository.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .Returns(option);

            await _handler.Handle(command, ct);

            A.CallTo(() => _repository.Remove(option))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();
        }
    }
}
