using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Models;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Properties.Commands;

public sealed class CreatePropertyRequest : IRequest<Result<PropertyDto>>
{
    public string Name { get; init; } = string.Empty;
    public double Size { get; init; } = 0.0;
    public Guid OwnerId { get; init; } = Guid.Empty;

    public static implicit operator Property(CreatePropertyRequest request)
        => new Property(request.Name, request.Size, request.OwnerId, new List<Plot>());
}