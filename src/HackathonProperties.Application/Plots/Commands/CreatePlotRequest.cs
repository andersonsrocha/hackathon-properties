using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Enums;
using HackathonProperties.Domain.Models;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Plots.Commands;

public sealed class CreatePlotRequest : IRequest<Result<PlotDto>>
{
    public string Name { get; init; } = string.Empty;
    public Crop Crop { get; init; } = Crop.None;
    public Guid PropertyId { get; init; } = Guid.Empty;
    
    public static implicit operator Plot(CreatePlotRequest request)
        => new(request.Name, request.Crop, request.PropertyId);
}