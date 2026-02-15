using AutoMapper;
using HackathonProperties.Application.Properties.Queries;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Interfaces;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Properties.Handlers;

public class GetByIdHandler(IPropertyRepository repository, IMapper mapper) : IRequestHandler<GetByIdRequest, Result<PropertyDto>>
{
    public async Task<Result<PropertyDto>> Handle(GetByIdRequest request, CancellationToken cancellationToken)
        => Result.Success(mapper.Map<PropertyDto>(await repository.FindAsync(request.Id, cancellationToken)));
}