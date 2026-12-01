using eCommerce.Application.Features.Options.DTOs;
using eCommerce.Application.Interfaces;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Interfaces.Repositories;
using eCommerce.Application.Mapping;
using eCommerce.Domain.Options;
using MediatR;

namespace eCommerce.Application.Features.Options.Commands.CreateOption
{
    public class CreateOptionHandler(
        IOptionRepository options, 
        IOptionQueries queries,
        IUnitOfWork unitOfWork) 
        : IRequestHandler<CreateOptionCommand, OptionResponse>
    {
        private readonly IOptionRepository _options = options;
        private readonly IOptionQueries _queries = queries;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<OptionResponse> Handle(CreateOptionCommand request, CancellationToken ct)
        {
            var option = new Option(request.Name);
            option.AddValues(request.OptionValues);

            if (await _queries.NameIsDuplicateAsync(request.Name))
                throw new InvalidOperationException(
                    "An option with this name already exists");

            await _options.AddAsync(option, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return OptionProjection.MapToResponse(option);
        }
    }
}
