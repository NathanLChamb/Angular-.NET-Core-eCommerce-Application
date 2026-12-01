using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Categories.Commands.UpdateCategory;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Categories;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Categories
{
    public class UpdateCategoryCommandTests
    {
        private readonly ICategoryRepository _repository;
        private readonly ICategoryQueries _queries;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UpdateCategoryHandler _handler;

        public UpdateCategoryCommandTests()
        {
            _repository = A.Fake<ICategoryRepository>();
            _queries = A.Fake<ICategoryQueries>();

            _unitOfWork = A.Fake<IUnitOfWork>();
            _handler = new UpdateCategoryHandler(
                _repository,
                _queries,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WhenCategoryExists_UpdatesCategory()
        {
            var category = new Category("Electronics");

            var command = new UpdateCategoryCommand(
                1,
                "Home Electronics");

            var ct = CancellationToken.None;

            A.CallTo(() => _repository.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .Returns(category);

            await _handler.Handle(command, ct);

            Assert.Equal("Home Electronics", category.Name);

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _repository.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenCategoryDoesNotExist_ThrowsNotFoundException()
        {
            var command = new UpdateCategoryCommand(
                999,
                "Home Electronics");

            var ct = CancellationToken.None;

            A.CallTo(() => _repository.GetByIdAsync(
                    999,
                    A<CancellationToken>._))
                .Returns((Category?)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _handler.Handle(command, ct));

            A.CallTo(() => _unitOfWork.SaveChangesAsync(
                    A<CancellationToken>._))
                .MustNotHaveHappened();
        }
    }
}
