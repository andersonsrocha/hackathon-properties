using AutoMapper;
using HackathonProperties.Application.Properties.Commands;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Interfaces;
using HackathonProperties.Domain.Models;
using HackathonProperties.Users.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using OperationResult;

namespace HackathonProperties.Application.Properties.Handlers;

public class CreatePropertyHandler(IPropertyRepository repository, IUserService userService, IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreatePropertyHandler> logger) : IRequestHandler<CreatePropertyRequest, Result<PropertyDto>>
{
    public async Task<Result<PropertyDto>> Handle(CreatePropertyRequest request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating a new property with name: {Name}", request.Name);
        
        logger.LogInformation("Checking if user with id {OwnerId} exists", request.OwnerId);
        var user = await userService.FindAsync(request.OwnerId, cancellationToken);
        if (user is null)
            return Result.Error<PropertyDto>(new Exception("User not found"));

        var property = (Property)request;
        repository.Add(property);
        await unitOfWork.CommitAsync(cancellationToken);
        
        logger.LogInformation("Property created successfully.");
        return Result.Success(mapper.Map<PropertyDto>(property));
    }
}