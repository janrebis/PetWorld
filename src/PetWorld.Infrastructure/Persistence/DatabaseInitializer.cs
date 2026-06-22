using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace PetWorld.Infrastructure.Persistence;

/// <summary>
/// Tworzy schemat bazy danych przy starcie aplikacji.
///
/// Świadomie używamy EnsureCreated() zamiast migracji - dla zadania rekrutacyjnego
/// z jedną tabelą to prostsze i gwarantuje, że "docker compose up" zawsze postawi schemat
/// bez dodatkowego narzędzia 'dotnet ef'.
///
/// Pętla z ponawianiem jest potrzebna, bo nawet z healthcheckiem w compose kontener MySQL
/// potrafi przyjmować połączenia chwilę później niż aplikacja startuje.
/// </summary>
public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, ILogger logger)
    {
        const int maxAttempts = 15;
        var delay = TimeSpan.FromSeconds(3);

        var factory = services.GetRequiredService<IDbContextFactory<PetWorldDbContext>>();

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await using PetWorldDbContext db = await factory.CreateDbContextAsync();
                await db.Database.EnsureCreatedAsync();
                logger.LogInformation("Baza danych gotowa (próba {Attempt}).", attempt);
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    "Baza niedostępna (próba {Attempt}/{Max}): {Message}. Ponawiam za {Delay}s...",
                    attempt, maxAttempts, ex.Message, delay.TotalSeconds);
                await Task.Delay(delay);
            }
        }

        throw new InvalidOperationException(
            "Nie udało się połączyć z bazą danych po wielu próbach. Sprawdź konfigurację MySQL.");
    }
}
