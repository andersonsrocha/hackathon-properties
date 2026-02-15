using HackathonProperties.Users.Interfaces;
using HackathonProperties.Users.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HackathonProperties.Users;

public static class UserServiceExtensions
{
    public static void AddUserService(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CredentialsOptions>(configuration.GetSection("Credentials"));
        services
            .AddOptions<UserServiceOptions>()
            .Bind(configuration.GetSection("Services:UserService"))
            .Validate(o => Uri.IsWellFormedUriString(o.BaseUrl, UriKind.Absolute), "UserService BaseUrl inválida")
            .ValidateOnStart();
        services.AddTransient<AuthenticatedHttpClientHandler>();
        services.AddHttpClient<IUserService, UserService>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<UserServiceOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.EndsWith($"/") ? options.BaseUrl : options.BaseUrl + "/");
        }).AddHttpMessageHandler<AuthenticatedHttpClientHandler>();
    }
}