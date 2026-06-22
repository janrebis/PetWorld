using Microsoft.Extensions.DependencyInjection;
using PetWorld.Application.Abstractions;
using PetWorld.Application.Services;

namespace PetWorld.Application;

/// <summary>
/// Rejestracja usług warstwy Application w kontenerze DI.
/// Application rejestruje tylko własną logikę - implementacje portów dokłada Infrastructure.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IChatAssistant, ChatAssistant>();
        return services;
    }
}
