using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Enums;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Plots.Commands;

public sealed class UpdatePlotRequest : IRequest<Result<PlotDto>>
{
    public Guid Id { get; init; } = Guid.Empty;
    public string Name { get; init; } = string.Empty;
    public Crop Crop { get; init; } = Crop.None;
}