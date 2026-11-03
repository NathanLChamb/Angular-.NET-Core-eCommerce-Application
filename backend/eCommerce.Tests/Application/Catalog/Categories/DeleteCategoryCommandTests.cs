using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Categories.Commands.DeleteCategory;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Catalog.Categories;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Categories
{
    public class DeleteCategoryCommandTests
    {
        private readonly ICategoryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly DeleteCategoryHandler _handler;
        
        public DeleteCategoryCommandTests()
        {
            _repository = A.Fake<ICategoryRepository>();
            _unitOfWork = A.Fake<IUnitOfWork>();
            _handler = new DeleteCategoryHandler(
                _repository,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WhenCategoryExists_DeletesCategory()
        {
            var category = new Category("Electronics");
            var command = new DeleteCategoryCommand(1);
            var ct = CancellationToken.None;

            A.CallTo(() => _repository.GetByIdAsync(
                    1,
                    A<CancellationToken>._))
                .Returns(category);

            await _handler.Handle(command, ct);

            A.CallTo(() => _repository.Remove(category))
            .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenCategoryDoesNotExist_ThrowsNotFoundException()
        {
            var command = new DeleteCategoryCommand(999);
            var ct = CancellationToken.None;

            A.CallTo(() => _repository.GetByIdAsync(
                    999,
                    A<CancellationToken>._))
                .Returns((Category?)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _handler.Handle(command, ct));

            A.CallTo(() => _repository.Remove(A<Category>._))
                .MustNotHaveHappened();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(
                    A<CancellationToken>._))
                .MustNotHaveHappened();
        }
    }
}
