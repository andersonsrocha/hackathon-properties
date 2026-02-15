using HackathonProperties.Domain.Dto;

namespace HackathonProperties.Users.Interfaces;

public interface IUserService
{
    Task<UserDto?> FindAsync(Guid id, CancellationToken cancellationToken);
}