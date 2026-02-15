using AutoMapper;
using HackathonProperties.Application.Properties.Commands;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using OperationResult;

namespace HackathonProperties.Application.Properties.Handlers;

public class UpdatePropertyHandler(IPropertyRepository repository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdatePropertyHandler> logger) : IRequestHandler<UpdatePropertyRequest, Result<PropertyDto>>
{
    public async Task<Result<PropertyDto>> Handle(UpdatePropertyRequest request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating a property with id: {Id}", request.Id);
        
        logger.LogInformation("Checking if property with id {Id} exists", request.Id);
        var property = await repository.FindAsync(request.Id, cancellationToken);
        if (property is null)
            return Result.Error<PropertyDto>(new Exception("Property not found"));
        
        property.Update(request.Name, request.Size);
        repository.Update(property);
        await unitOfWork.CommitAsync(cancellationToken);
        
        logger.LogInformation("Property updated successfully.");
        return Result.Success(mapper.Map<PropertyDto>(property));
    }
}