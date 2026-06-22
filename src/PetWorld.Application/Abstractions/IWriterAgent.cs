namespace PetWorld.Application.Abstractions;

/// <summary>
/// Port agenta "Writer". Jego zadaniem jest wygenerowanie odpowiedzi dla klienta
/// i rekomendacja produktów z katalogu.
///
/// Uwaga architektoniczna: Application definiuje TYLKO ten interfejs. Konkretny agent
/// (oparty o Microsoft Agent Framework + model OpenAI) żyje w warstwie Infrastructure.
/// Dzięki temu logika orkiestracji Writer-Critic nie zależy od żadnego frameworka AI.
/// </summary>
public interface IWriterAgent
{
    /// <param name="question">Pytanie klienta.</param>
    /// <param name="criticFeedback">
    /// Uwagi od agenta Critic z poprzedniej iteracji. Null przy pierwszym podejściu.
    /// </param>
    Task<string> WriteAsync(string question, string? criticFeedback, CancellationToken cancellationToken = default);
}
