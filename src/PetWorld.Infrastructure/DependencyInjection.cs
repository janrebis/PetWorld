using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PetWorld.Application.Abstractions;
using PetWorld.Infrastructure.Ai;
using PetWorld.Infrastructure.Catalog;
using PetWorld.Infrastructure.Persistence;

namespace PetWorld.Infrastructure;

/// <summary>
/// Rejestracja usług warstwy Infrastructure: baza danych, repozytoria, katalog i agenci AI.
/// Tutaj "podpinamy" konkretne implementacje pod porty zdefiniowane w Application.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // --- Baza danych (MySQL przez Pomelo) ---
        string connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Brak connection stringa 'Default'.");

        // Stała wersja serwera (obraz mysql:8.0) - unika otwierania połączenia podczas konfiguracji DI.
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));

        services.AddDbContextFactory<PetWorldDbContext>(options =>
            options.UseMySql(connectionString, serverVersion));

        services.AddScoped<IChatInteractionRepository, ChatInteractionRepository>();

        // --- Katalog produktów ---
        services.AddSingleton<IProductCatalog, StaticProductCatalog>();

        // --- AI: konfiguracja + wspólny klient czatu + dwaj agenci ---
        services.Configure<AiOptions>(configuration.GetSection("AI"));

        services.AddSingleton<IChatClient>(sp =>
        {
            AiOptions options = sp.GetRequiredService<IOptions<AiOptions>>().Value;
            return ChatClientFactory.Create(options);
        });

        services.AddSingleton<IWriterAgent, WriterAgent>();
        services.AddSingleton<ICriticAgent, CriticAgent>();

        return services;
    }
}
