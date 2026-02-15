using HackathonProperties.Domain.Dto;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Properties.Commands;

public sealed class UpdatePropertyRequest : IRequest<Result<PropertyDto>>
{
    public Guid Id { get; init; } = Guid.Empty;
    public string Name { get; init; } = string.Empty;
    public double Size { get; init; } = 0.0;
}