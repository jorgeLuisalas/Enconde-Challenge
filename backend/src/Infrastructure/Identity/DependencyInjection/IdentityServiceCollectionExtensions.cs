using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EncodeChallenge.Application.Contracts.Authentication;
using EncodeChallenge.Identity.Jwt;
using EncodeChallenge.Identity.Passwords;

namespace EncodeChallenge.Identity.DependencyInjection;

public static class IdentityServiceCollectionExtensions
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<ITokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
