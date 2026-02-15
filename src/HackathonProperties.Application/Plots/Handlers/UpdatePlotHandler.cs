using AutoMapper;
using HackathonProperties.Application.Plots.Commands;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using OperationResult;

namespace HackathonProperties.Application.Plots.Handlers;

public class UpdatePlotHandler(IPlotRepository repository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdatePlotHandler> logger) : IRequestHandler<UpdatePlotRequest, Result<PlotDto>>
{
    public async Task<Result<PlotDto>> Handle(UpdatePlotRequest request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating a plot with id: {Id}", request.Id);
        
        logger.LogInformation("Checking if plot with id {Id} exists", request.Id);
        var plot = await repository.FindAsync(request.Id, cancellationToken);
        if (plot is null)
            return Result.Error<PlotDto>(new Exception("Plot not found"));

        plot.Update(request.Name, request.Crop);
        repository.Update(plot);
        await unitOfWork.CommitAsync(cancellationToken);
        
        logger.LogInformation("Plot updated successfully.");
        return Result.Success(mapper.Map<PlotDto>(plot));
    }
}