using AutoMapper;
using HackathonProperties.Application.Properties.Commands;
using HackathonProperties.Application.Properties.Handlers;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Domain.Interfaces;
using HackathonProperties.Users.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace HackathonProperties.Application.Test.Plots.Handlers;

public class CreatePropertyHandlerTest
{
    private readonly Mock<IPropertyRepository> _repository = new();
    private readonly Mock<IUserService> _userService = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<ILogger<CreatePropertyHandler>> _logger = new();
    private readonly CreatePropertyHandler _handler;
    
    public CreatePropertyHandlerTest()
        => _handler = new CreatePropertyHandler(_repository.Object, _userService.Object, _unitOfWork.Object, _mapper.Object, _logger.Object);
    
    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldReturnError()
    {
        // Arrange
        var request = new CreatePropertyRequest { Name = "Test Property", OwnerId = Guid.NewGuid(), Size = 150};
        _userService.Setup(x => x.FindAsync(request.OwnerId, CancellationToken.None)).Returns(Task.FromResult<UserDto?>(null));
        
        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("User not found", result.Exception.Message);
    }
    
    [Fact]
    public async Task Handle_WhenValid_ShouldReturnSuccess()
    {
        // Arrange
        var user = new UserDto(Guid.NewGuid(), "User", "test@email.com");
        var request = new CreatePropertyRequest { Name = "Test Property", OwnerId = Guid.NewGuid(), Size = 150 };
        _userService.Setup(x => x.FindAsync(request.OwnerId, CancellationToken.None)).Returns(Task.FromResult<UserDto?>(user));
        
        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
    }
}