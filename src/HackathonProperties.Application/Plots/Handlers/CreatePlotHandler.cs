using AutoMapper;
using HackathonProperties.Application.Plots.Commands;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Interfaces;
using HackathonProperties.Domain.Models;
using MediatR;
using Microsoft.Extensions.Logging;
using OperationResult;

namespace HackathonProperties.Application.Plots.Handlers;

public class CreatePlotHandler(IPlotRepository repository, IPropertyRepository propertyRepository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreatePlotHandler> logger) : IRequestHandler<CreatePlotRequest, Result<PlotDto>>
{
    public async Task<Result<PlotDto>> Handle(CreatePlotRequest request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating a new plot with name: {Name}", request.Name);
        
        logger.LogInformation("Checking if property with id {PropertyId} exists", request.PropertyId);
        var property = await propertyRepository.FindAsync(request.PropertyId, cancellationToken);
        if (property is null)
            return Result.Error<PlotDto>(new Exception("Property not found"));

        var plot = (Plot)request;
        repository.Add(plot);
        await unitOfWork.CommitAsync(cancellationToken);
        
        logger.LogInformation("Plot created successfully.");
        return Result.Success(mapper.Map<PlotDto>(plot));
    }
}