using AutoMapper;
using HackathonProperties.Application.Properties.Queries;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Interfaces;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Properties.Handlers;

public class GetAllHandler(IPropertyRepository repository, IMapper mapper) : IRequestHandler<GetAllRequest, Result<IEnumerable<PropertyDto>>>
{
    public async Task<Result<IEnumerable<PropertyDto>>> Handle(GetAllRequest request, CancellationToken cancellationToken)
        => Result.Success(mapper.Map<IEnumerable<PropertyDto>>(await repository.FindAsync(cancellationToken)));
}