using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Products.Commands.DeleteProduct;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Domain.Catalog.Products;
using eCommerce.Domain.Catalog.Products.ProductValueObjects;
using FakeItEasy;

namespace eCommerce.Tests.Application.Catalog.Products
{
    public class DeleteProductCommandTests
    {
        private readonly IProductRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly DeleteProductHandler _handler;

        public DeleteProductCommandTests()
        {
            _repository = A.Fake<IProductRepository>();
            _unitOfWork = A.Fake<IUnitOfWork>();
            _handler = new DeleteProductHandler(
                _repository,
                _unitOfWork);
        }

        [Fact]
        public async Task Handle_WhenProductExists_DeletesProduct()
        {
            var product = new Product(new Name("ProductName"));
            var command = new DeleteProductCommand(1);
            var ct = CancellationToken.None;

            A.CallTo(() => _repository.GetByIdAsync(
                1,
                A<CancellationToken>._))
            .Returns(product);

            await _handler.Handle(command, ct);

            A.CallTo(() => _repository.Remove(product))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(ct))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Handle_WhenProductDoesNotExist_ThrowsNotFoundException()
        {
            var command = new DeleteProductCommand(1);
            var ct = CancellationToken.None;

            A.CallTo(() => _repository.GetByIdAsync(
                1,
                A<CancellationToken>._))
                .Returns((Product?)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _handler.Handle(command, ct));

            A.CallTo(() => _repository.Remove(A<Product>._))
                .MustNotHaveHappened();

            A.CallTo(() => _unitOfWork.SaveChangesAsync(A<CancellationToken>._))
                .MustNotHaveHappened();
        }
    }
}
