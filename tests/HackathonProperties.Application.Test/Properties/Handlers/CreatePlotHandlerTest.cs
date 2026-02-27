using AutoMapper;
using HackathonProperties.Application.Plots.Commands;
using HackathonProperties.Application.Plots.Handlers;
using HackathonProperties.Domain.Enums;
using HackathonProperties.Domain.Interfaces;
using HackathonProperties.Domain.Models;
using Microsoft.Extensions.Logging;
using Moq;

namespace HackathonProperties.Application.Test.Properties.Handlers;

public class CreatePlotHandlerTest
{
    private readonly Mock<IPlotRepository> _repository = new();
    private readonly Mock<IPropertyRepository> _propertyRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<ILogger<CreatePlotHandler>> _logger = new();
    private readonly CreatePlotHandler _handler;
    
    public CreatePlotHandlerTest()
        => _handler = new CreatePlotHandler(_repository.Object, _propertyRepository.Object, _unitOfWork.Object, _mapper.Object, _logger.Object);
    
    [Fact]
    public async Task Handle_WhenPropertyNotFound_ShouldReturnError()
    {
        // Arrange
        var request = new CreatePlotRequest { Name = "Test Plot", Crop = Crop.Barley, PropertyId = Guid.NewGuid() };
        _propertyRepository.Setup(x => x.FindAsync(request.PropertyId, CancellationToken.None)).Returns(Task.FromResult<Property?>(null));
        
        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Property not found", result.Exception.Message);
    }
    
    [Fact]
    public async Task Handle_WhenValid_ShouldReturnSuccess()
    {
        // Arrange
        var property = new Property("Test", 150, Guid.NewGuid(), new List<Plot>());
        var request = new CreatePlotRequest { Name = "Test Plot", Crop = Crop.Barley, PropertyId = Guid.NewGuid() };
        _propertyRepository.Setup(x => x.FindAsync(request.PropertyId, CancellationToken.None)).Returns(Task.FromResult<Property?>(property));
        
        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
    }
}