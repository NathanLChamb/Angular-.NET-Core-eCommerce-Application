using eCommerce.Application.Exceptions;
using eCommerce.Application.Features.Products.DTOs;
using eCommerce.Application.Interfaces.Queries;
using MediatR;

namespace eCommerce.Application.Features.Products.Queries.GetProductById
{
    public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductResponse>
    {
        private readonly IProductQueries _queries;
        public GetProductByIdHandler(IProductQueries queries)
        {
            _queries = queries;
        }

        public async Task<ProductResponse> Handle(GetProductByIdQuery request, CancellationToken ct)
        {
            return await _queries.GetByIdAsync(request.Id, ct)
                ?? throw new NotFoundException(
                    "Product could not be found from provided ID");
        }
    }
}
