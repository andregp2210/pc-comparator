using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PCComparator.Application.Behaviors;
using PCComparator.Application.DTOs.Requests;
using PCComparator.Application.Interfaces;
using PCComparator.Application.Services;

namespace PCComparator.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = typeof(CreateEquipmentRequest).Assembly;

        // Register MediatR with ValidationBehavior
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

        // Register FluentValidation validators
        services.AddValidatorsFromAssembly(assembly);

        // Register Application Services
        services.AddScoped<IScoringService, ScoringService>();

        // Register Caching
        services.AddMemoryCache();
        services.AddSingleton<ICacheService, CacheService>();

        return services;
    }
}
