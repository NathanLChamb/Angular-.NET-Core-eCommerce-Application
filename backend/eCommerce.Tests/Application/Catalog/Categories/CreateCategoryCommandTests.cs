using eCommerce.Application.Features.Categories.Commands.CreateCategory;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Categories;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Categories
{
    public class CreateCategoryCommandTests
    {
        private readonly ICategoryRepository _repository;
        private readonly ICategoryQueries _queries;
        private readonly IUnitOfWork _unitOfWork;
        private readonly CreateCategoryHandler _handler;

        public CreateCategoryCommandTests()
        {
            _repository = A.Fake<ICategoryRepository>();
            _queries = A.Fake<ICategoryQueries>();
            _unitOfWork = A.Fake<IUnitOfWork>();

            _handler = new CreateCategoryHandler(
                _repository,
                _queries,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WithValidCommand_CreatesCategory()
        {
            var command = new CreateCategoryCommand("Electronics");
            var ct = CancellationToken.None;

            var result = await _handler.Handle(command, ct);

            Assert.NotNull(result);
            Assert.Equal("Electronics", result.Name);

            A.CallTo(() => _repository.AddAsync(
                    A<Category>._,
                    ct))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();
        }
    }
}
