using AutoMapper;
using HackathonProperties.Application.Plots.Queries;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Interfaces;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Plots.Handlers;

public class GetByIdHandler(IPlotRepository repository, IMapper mapper) : IRequestHandler<GetByIdRequest, Result<PlotDto>>
{
    public async Task<Result<PlotDto>> Handle(GetByIdRequest request, CancellationToken cancellationToken)
        => Result.Success(mapper.Map<PlotDto>(await repository.FindAsync(request.Id, cancellationToken)));
}