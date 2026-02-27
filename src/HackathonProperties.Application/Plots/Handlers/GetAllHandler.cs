using AutoMapper;
using HackathonProperties.Application.Plots.Queries;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Interfaces;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Plots.Handlers;

public class GetAllHandler(IPlotRepository repository, IMapper mapper) : IRequestHandler<GetAllRequest, Result<IEnumerable<PlotDto>>>
{
    public async Task<Result<IEnumerable<PlotDto>>> Handle(GetAllRequest request, CancellationToken cancellationToken)
        => Result.Success(mapper.Map<IEnumerable<PlotDto>>(await repository.FindAsync(cancellationToken)));
}