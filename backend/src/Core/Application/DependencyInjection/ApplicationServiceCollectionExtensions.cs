using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using EncodeChallenge.Application.Behaviors;
using EncodeChallenge.Application.Contracts.Services;
using EncodeChallenge.Application.Services;

namespace EncodeChallenge.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(AssemblyReference.Assembly);
        });

        services.AddValidatorsFromAssembly(AssemblyReference.Assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped<ITaskPolicyService, TaskPolicyService>();

        return services;
    }
}
