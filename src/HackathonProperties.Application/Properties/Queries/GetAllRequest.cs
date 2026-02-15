using HackathonProperties.Domain.Dto;
using MediatR;
using OperationResult;

namespace HackathonProperties.Application.Properties.Queries;

public sealed class GetAllRequest : IRequest<Result<IEnumerable<PropertyDto>>>;