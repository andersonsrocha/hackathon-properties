using System.Net.Http.Json;
using HackathonProperties.Domain.Dto;
using HackathonProperties.Users.Interfaces;
using Microsoft.Extensions.Logging;

namespace HackathonProperties.Users.Services;

public class UserService(HttpClient httpClient, ILogger<UserService> logger) : IUserService
{
    public async Task<UserDto?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting user with id {Guid}", id);
        
        var response = await httpClient.GetAsync(id.ToString(), cancellationToken: cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("User with id {Guid} was not found", id);
            return null;
        }
        
        logger.LogInformation("User has been retrieved");
        var userDto = await response.Content.ReadFromJsonAsync<UserDto>(cancellationToken: cancellationToken);
        return userDto;
    }
}