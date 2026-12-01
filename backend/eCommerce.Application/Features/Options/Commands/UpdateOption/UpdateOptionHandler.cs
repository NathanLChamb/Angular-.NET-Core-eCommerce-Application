using eCommerce.Application.Exceptions;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using MediatR;

namespace eCommerce.Application.Features.Options.Commands.UpdateOption
{
    public class UpdateOptionHandler(
        IOptionRepository options,
        IOptionQueries queries,
        IUnitOfWork unitOfWork) 
        : IRequestHandler<UpdateOptionCommand>
    {
        private readonly IOptionRepository _options = options;
        private readonly IOptionQueries _queries = queries;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task Handle(UpdateOptionCommand request, CancellationToken ct)
        {
            var option = await _options.GetByIdAsync(request.Id, ct)
                ?? throw new NotFoundException(
                    "Option for update not found from provided ID");

            if (await _queries.NameIsDuplicateAsync(request.Name, request.Id))
                throw new InvalidOperationException(
                    "An option with this name already exists");

            option.UpdateValues(request.OptionValues.Select(v => (v.Id, v.Value)).ToList());

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
