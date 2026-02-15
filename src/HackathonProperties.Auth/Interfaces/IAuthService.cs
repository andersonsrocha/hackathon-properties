using HackathonProperties.Auth.Models;
using HackathonProperties.Domain.Dto;

namespace HackathonProperties.Auth.Interfaces;

public interface IAuthService
{
    Task<LoginDto?> Token(LoginServiceRequest request, CancellationToken cancellationToken);
}