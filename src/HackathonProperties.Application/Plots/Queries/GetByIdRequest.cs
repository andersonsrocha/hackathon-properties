using HackathonProperties.Domain.Dto;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Plots.Queries;

public sealed class GetByIdRequest(Guid id) : IRequest<Result<PropertyDto>>
{
    public Guid Id { get; init; } = id;
}