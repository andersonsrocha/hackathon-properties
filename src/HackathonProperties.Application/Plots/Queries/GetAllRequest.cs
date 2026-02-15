using HackathonProperties.Domain.Dto;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Plots.Queries;

public sealed class GetAllRequest : IRequest<Result<IEnumerable<PropertyDto>>>;