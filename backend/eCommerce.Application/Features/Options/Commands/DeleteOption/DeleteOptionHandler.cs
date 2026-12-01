using eCommerce.Application.Exceptions;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Repositories;
using MediatR;

namespace eCommerce.Application.Features.Options.Commands.DeleteOption
{
    public class DeleteOptionHandler(
        IOptionRepository options, 
        IUnitOfWork unitOfWork) 
        : IRequestHandler<DeleteOptionCommand>
    {
        private readonly IOptionRepository _options = options;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(DeleteOptionCommand request, CancellationToken ct)
        {
            var option = await _options.GetByIdAsync(request.Id, ct)
                ?? throw new NotFoundException(
                    "Option for deletion not found from provided ID");

            _options.Remove(option);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
